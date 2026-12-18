using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Moderations;
using Syncfusion.Blazor.AI;
using System;
using System.ClientModel.Primitives;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace BlazorDemos.Service
{
    public class AzureAIService
    {
        private readonly UserTokenService _userTokenService;
        private ChatParameters chatParameters_history = new ChatParameters();
        private IChatClient _chatClient;
        private readonly ModerationClient _moderationClient;

        public AzureAIService(UserTokenService userTokenService, IChatClient client, OpenAIClient openAIClient = null)
        {
            _userTokenService = userTokenService;
            this._chatClient = client ?? throw new ArgumentNullException(nameof(client));
            // Null in STAGING builds (Azure OpenAI), so moderation is skipped there.
            _moderationClient = openAIClient?.GetModerationClient("omni-moderation-latest");
        }


        /// <summary>
        /// Gets a text completion from the Azure OpenAI service.
        /// </summary>
        /// <param name="prompt">The user prompt to send to the AI service.</param>
        /// <param name="returnAsJson">Indicates whether the response should be returned in JSON format. Defaults to <c>true</c></param>
        /// <param name="appendPreviousResponse">Indicates whether to append previous responses to the conversation history. Defaults to <c>false</c></param>
        /// <param name="systemRole">Specifies the systemRole that is sent to AI Clients. Defaults to <c>null</c></param>
        /// <returns>The AI-generated completion as a string.</returns>
        public async Task<string> GetCompletionAsync(string prompt, bool returnAsJson = true, bool appendPreviousResponse = false, string systemRole = null, int outputTokens = 2000)
        {
            string systemMessage = returnAsJson ? "You are a helpful assistant that only returns and replies with valid, iterable RFC8259 compliant JSON in your responses unless I ask for any other format. Do not provide introductory words such as 'Here is your result' or '```json', etc. in the response" : !string.IsNullOrEmpty(systemRole) ? systemRole : "You are a helpful assistant";
            try
            {
                ChatParameters chatParameters = appendPreviousResponse ? chatParameters_history : new ChatParameters();
                if (appendPreviousResponse)
                {
                    if (chatParameters.Messages == null)
                    {
                        chatParameters.Messages = new List<ChatMessage>() {
                            new ChatMessage(ChatRole.System,systemMessage),
                        };
                    }
                    chatParameters.Messages.Add(new ChatMessage(ChatRole.User, prompt));
                }
                else
                {
                    chatParameters.Messages = new List<ChatMessage>(2) {
                        new ChatMessage (ChatRole.System, systemMessage),
                        new ChatMessage(ChatRole.User,prompt),
                    };
                }
                chatParameters.MaxTokens = outputTokens;
                var completion = await GetChatResponseAsync(chatParameters);
                if (appendPreviousResponse)
                {
                    chatParameters_history?.Messages?.Add(new ChatMessage(ChatRole.Assistant, completion));
                }
                return completion;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An exception has occurred: {ex.Message}");
                return "";
            }
        }

        public async Task<string> GetChatResponseAsync(ChatParameters options)
        {
            string userCode = await _userTokenService.GetUserFingerprintAsync();
            int remainingTokens = await _userTokenService.GetRemainingTokensAsync(userCode);
            int inputTokens = options.Messages.Sum(message => message.Text.Length/4);

            if (remainingTokens <= inputTokens)
            {
                await _userTokenService.ShowAlert(userCode);
                return null;
            }
            // Create a completion request with the provided parameters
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
                // Content moderation through Cloudflare AI Gateway (uses the BYOK key)
                if (_moderationClient != null)
                {
                    try
                    {
                        string lastText = options.Messages.LastOrDefault()?.Text;
                        if (!string.IsNullOrWhiteSpace(lastText))
                        {
                            ModerationResult moderation = await _moderationClient.ClassifyTextAsync(lastText);
                            if (moderation.Flagged)
                            {
                                return "The submitted input could not be processed because it violates our content guidelines. As a result, the response has been moderated. Please revise your input and try again.";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Fail open: if moderation is unavailable, log it and continue with the chat request.
                        Console.Error.WriteLine($"[AzureAIService] Moderation check failed: {ex.Message}");
                    }
                }
                ChatResponse completion = await _chatClient.GetResponseAsync(options.Messages, completionRequest);
                await _userTokenService.UpdateTokensAsync(userCode, (int)(remainingTokens - completion.Usage.TotalTokenCount));
                return completion.Text.ToString();
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

    /// <summary>
    /// Pipeline policy for the OpenAI SDK that makes requests compatible with Cloudflare AI Gateway + BYOK.
    /// It mirrors the headers used by CloudflareAIService:
    ///   cf-aig-authorization: Bearer {gateway token}
    ///   cf-aig-byok-alias: {alias}
    /// and removes the SDK's Authorization header so Cloudflare injects the stored OpenAI key.
    /// </summary>
    public sealed class CloudflareGatewayPolicy : PipelinePolicy
    {
        private readonly string _gatewayToken;
        private readonly string _byokAlias;

        public CloudflareGatewayPolicy(string gatewayToken, string byokAlias)
        {
            _gatewayToken = gatewayToken;
            _byokAlias = byokAlias;
        }

        public override void Process(PipelineMessage message, IReadOnlyList<PipelinePolicy> pipeline, int currentIndex)
        {
            Apply(message);
            ProcessNext(message, pipeline, currentIndex);
            LogIfError(message);
        }

        public override async ValueTask ProcessAsync(PipelineMessage message, IReadOnlyList<PipelinePolicy> pipeline, int currentIndex)
        {
            Apply(message);
            await ProcessNextAsync(message, pipeline, currentIndex).ConfigureAwait(false);
            LogIfError(message);
        }

        private void Apply(PipelineMessage message)
        {
            message.BufferResponse = true; // lets us read the body for logging
            message.Request.Headers.Remove("Authorization");

            if (!string.IsNullOrWhiteSpace(_gatewayToken))
                message.Request.Headers.Set("cf-aig-authorization", $"Bearer {_gatewayToken}");
            if (!string.IsNullOrWhiteSpace(_byokAlias))
                message.Request.Headers.Set("cf-aig-byok-alias", _byokAlias);
        }

        private static void LogIfError(PipelineMessage message)
        {
            var response = message.Response;
            if (response is { IsError: true })
            {
                Console.Error.WriteLine(
                    $"[Cloudflare AI Gateway] {message.Request.Method} {message.Request.Uri}\n" +
                    $"Status : {response.Status}\n" +
                    $"Body   : {response.Content}");
            }
        }
    }

}
