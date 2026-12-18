using Microsoft.Extensions.AI;
using Syncfusion.Blazor.AI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BlazorDemos.Service
{
    /// <summary>
    /// Blazor-side counterpart to the TypeScript <c>getOpenAIModelAssistview</c> helper.
    /// Mirrors <see cref="AzureAIService"/>: talks to the configured <see cref="IChatClient"/>
    /// directly, throttles via <see cref="UserTokenService"/>, and returns the response text
    /// together with telemetry — model id and raw <see cref="UsageDetails"/> from the chat client.
    /// </summary>
    public class AIAssistService
    {
        private readonly UserTokenService _userTokenService;
        private ChatParameters _chatParameters_history = new ChatParameters();
        private readonly IChatClient _chatClient;

        public AIAssistService(UserTokenService userTokenService, IChatClient client)
        {
            _userTokenService = userTokenService;
            _chatClient = client ?? throw new ArgumentNullException(nameof(client));
        }

        /// <summary>
        /// Gets a text completion from the chat client and returns the response text,
        /// model id and token usage. Mirrors the <c>{ response, model, usage }</c> shape
        /// returned by the TypeScript helper. Returns <c>null</c> when the caller has no
        /// remaining tokens (matching <see cref="AzureAIService"/>); cancellation surfaces
        /// as <see cref="OperationCanceledException"/>.
        /// </summary>
        public async Task<(string Response, string Model, UsageDetails Usage, long ReasoningTokens, long CachedInputTokens)?> GetAssistCompletionAsync(
            string prompt,
            bool returnAsJson = false,
            bool appendPreviousResponse = false,
            string systemRole = null,
            int outputTokens = 2000,
            CancellationToken cancellationToken = default)
        {
            var systemMessage = returnAsJson
                ? "You are a helpful assistant that only returns and replies with valid, iterable RFC8259 compliant JSON in your responses unless I ask for any other format. Do not provide introductory words such as 'Here is your result' or '```json', etc. in the response"
                : !string.IsNullOrEmpty(systemRole)
                    ? systemRole
                    : "You are a helpful assistant";

            try
            {
                var chatParameters = appendPreviousResponse ? _chatParameters_history : new ChatParameters();
                if (appendPreviousResponse)
                {
                    chatParameters.Messages ??= new List<ChatMessage>
                    {
                        new ChatMessage(ChatRole.System, systemMessage),
                    };
                    chatParameters.Messages.Add(new ChatMessage(ChatRole.User, prompt));
                }
                else
                {
                    chatParameters.Messages = new List<ChatMessage>(2)
                    {
                        new ChatMessage(ChatRole.System, systemMessage),
                        new ChatMessage(ChatRole.User, prompt),
                    };
                }
                chatParameters.MaxTokens = outputTokens;

                var result = await GetChatResponseAsync(chatParameters, cancellationToken).ConfigureAwait(false);
                if (result is null) return null;

                if (appendPreviousResponse && !string.IsNullOrEmpty(result.Value.Response))
                {
                    _chatParameters_history?.Messages?.Add(new ChatMessage(ChatRole.Assistant, result.Value.Response));
                }
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An exception has occurred: {ex.Message}");
                return null;
            }
        }

        private async Task<(string Response, string Model, UsageDetails Usage, long ReasoningTokens, long CachedInputTokens)?> GetChatResponseAsync(
            ChatParameters options,
            CancellationToken cancellationToken = default)
        {
            var userCode = await _userTokenService.GetUserFingerprintAsync().ConfigureAwait(false);
            var remainingTokens = await _userTokenService.GetRemainingTokensAsync(userCode).ConfigureAwait(false);
            var inputTokens = options.Messages.Sum(message => message.Text.Length / 4);

            if (remainingTokens <= inputTokens)
            {
                await _userTokenService.ShowAlert(userCode).ConfigureAwait(false);
                return null;
            }

            var completionRequest = new ChatOptions
            {
                Temperature = options.Temperature ?? 0.5f,
                TopP = options.TopP ?? 1.0f,
                MaxOutputTokens = options.MaxTokens ?? 2000,
                FrequencyPenalty = options.FrequencyPenalty ?? 0.0f,
                PresencePenalty = options.PresencePenalty ?? 0.0f,
                StopSequences = options.StopSequences
            };
            try
            {
                var completion = await _chatClient.GetResponseAsync(options.Messages, completionRequest, cancellationToken).ConfigureAwait(false);

                await _userTokenService.UpdateTokensAsync(
                    userCode,
                    (int)(remainingTokens - completion.Usage.TotalTokenCount)).ConfigureAwait(false);

                var reasoningTokens = ReadUsageLong(completion.Usage, "ReasoningTokenCount", "reasoning_tokens");
                var cachedInputTokens = ReadUsageLong(completion.Usage, "CachedInputTokenCount", "cached_tokens");

                return (completion.Text ?? string.Empty, completion.ModelId, completion.Usage, reasoningTokens, cachedInputTokens);
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// Looks up a token count on the supplied <see cref="UsageDetails"/> instance via reflection.
        /// Tries, in order:
        ///   1. a typed property named <paramref name="propertyName"/> (e.g. <c>ReasoningTokenCount</c>);
        ///   2. an entry in the provider's <c>AdditionalProperties</c> bag keyed by <paramref name="bagKey"/>
        ///      (e.g. <c>reasoning_tokens</c>).
        /// Returns <c>0</c> when neither path exposes a value — handles differences between
        /// Microsoft.Extensions.AI versions where neither <c>OpenAIUsage</c> nor
        /// <c>AdditionalProperties</c> are guaranteed to exist as public types.
        /// </summary>
        private static long ReadUsageLong(object? usage, string propertyName, string bagKey)
        {
            if (usage is null) return 0L;

            var type = usage.GetType();

            // 1) Try a typed property (could be int?, long?, or Nullable<...>).
            var prop = type.GetProperty(propertyName);
            if (prop != null)
            {
                var raw = prop.GetValue(usage);
                if (raw is not null)
                {
                    try { return Convert.ToInt64(raw); }
                    catch { /* fall through to bag lookup */ }
                }
            }

            // 2) Try an AdditionalProperties bag whose item type we discover at runtime.
            var bagProp = type.GetProperty("AdditionalProperties");
            if (bagProp != null)
            {
                var bag = bagProp.GetValue(usage) as System.Collections.IEnumerable;
                if (bag != null)
                {
                    foreach (var entry in bag)
                    {
                        if (entry is null) continue;
                        var et = entry.GetType();
                        var keyProp = et.GetProperty("Key");
                        var valueProp = et.GetProperty("Value");
                        if (keyProp == null || valueProp == null) continue;

                        if (keyProp.GetValue(entry) is string key &&
                            string.Equals(key, bagKey, StringComparison.OrdinalIgnoreCase))
                        {
                            var raw = valueProp.GetValue(entry);
                            if (raw is not null)
                            {
                                try { return Convert.ToInt64(raw); }
                                catch { return 0L; }
                            }
                        }
                    }
                }
            }
            return 0L;
        }
    }
}
