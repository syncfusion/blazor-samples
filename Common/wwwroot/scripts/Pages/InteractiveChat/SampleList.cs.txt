using System.Collections.Generic;
namespace BlazorDemos
{
    internal partial class SampleConfig
    {
        public List<Sample> AIAssistView { get; set; } = new List<Sample>{
            new Sample
            {
                Name = "Default Functionalities",
                Category = "AI AssistView",
                Directory = "InteractiveChat/AIAssistView",
                Url = "ai-assistview/default-functionalities",
                MetaTitle = "Blazor AI AssistView - Default | InteractiveChat Demos | Syncfusion",
                HeaderText = "Blazor AI AssistView Example - Default Functionalities",
                MetaDescription = "See how the Syncfusion Blazor AI AssistView delivers conversational UI with markdown rendering and code highlighting to build rich AI chat experiences.",
                FileName = "DefaultFunctionalities.razor",
                CustomCanonicalUrl = "https://www.syncfusion.com/blazor-components/blazor-ai-assistview",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "DefaultFunctionalities.razor",
                        Id="DefaultFunctionalities",
                    },
                    new SourceCollection
                    {
                        FileName = "PromptResponseData.cs",
                        Id="PromptResponseData",
                    }
                }
            },
            new Sample
            {
                Name = "Custom Views",
                Category = "AI AssistView",
                Directory = "InteractiveChat/AIAssistView",
                Url = "ai-assistview/custom-views",
                FileName = "Views.razor",
                MetaTitle = "Blazor AIAssistView Demo - Custom Views Examples | Syncfusion",
                HeaderText = "Blazor AI AssistView Example - Custom Views",
                MetaDescription = "See how the Syncfusion Blazor AI AssistView supports custom views with flexible templates to build tailored layouts and interactive AI conversation interfaces.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "Views.razor",
                        Id="Views",
                    },
                    new SourceCollection
                    {
                        FileName = "PromptResponseData.cs",
                        Id="PromptResponseData",
                    }
                }
            },
            new Sample
            {
                Name = "Streaming Response",
                Category = "AI AssistView",
                Directory = "InteractiveChat/AIAssistView",
                Url = "ai-assistview/assist-streaming",
                FileName = "StreamingResponse.razor",
                MetaTitle = "Blazor AIAssistView Demos - Streaming Response Examples | Syncfusion",
                HeaderText = "Blazor AI AssistView Example - Streaming Response",
                MetaDescription = "See how the Syncfusion Blazor AI AssistView displays streaming responses in real time with progressive rendering to create smooth and dynamic interactions.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "StreamingResponse.razor",
                        Id="StreamingResponse",
                    },
                    new SourceCollection
                    {
                        FileName = "PromptResponseData.cs",
                        Id="PromptResponseData",
                    }
                }
            },
            new Sample
            {
                Name = "File Attachments",
                Category = "AI AssistView",
                Directory = "InteractiveChat/AIAssistView",
                Url = "ai-assistview/attachments",
                MetaTitle = "Blazor AIAssistView Demos - File Attachments Examples | Syncfusion",
                HeaderText = "Blazor AI AssistView Example - File Attachment Support",
                MetaDescription = "See how the Syncfusion Blazor AI AssistView supports file attachments with uploads and previews to add context and improve conversational workflows easily.",
                FileName = "Attachments.razor",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "Attachments.razor",
                        Id="Attachments",
                    },
                    new SourceCollection
                    {
                        FileName = "PromptResponseData.cs",
                        Id="PromptResponseData",
                    }
                }
            },
    #if SERVER
            new Sample
            {
                Name = "Generative UI",
                Category = "AI AssistView",
                Directory = "AISamples/AIAssistView",
                Url = "ai-assistview/ai-generative-ui",
                MetaTitle = "Blazor AI Examples - Generative UI | AI Demos | Syncfusion",
                HeaderText = "Smart Blazor AI AssistView Generative UI Example",
                NotificationDescription = [@"Experience Generative UI in AI AssistView, where AI can render rich interactive elements like weather cards, data grids, and charts directly in responses."],
                MetaDescription = "Syncfusion Blazor Generative UI demo uses AI to render rich tool blocks inside AIAssistView, including weather cards, data grids, and interactive charts.",
                FileName = "GenerativeUI.razor",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "GenerativeUI.razor",
                        Id="GenerativeUI",
                    },
                    new SourceCollection
                    {
                        FileName = "AssistviewData.cs",
                        Id="AssistviewData",
                    }
                }
            },
    #endif
            new Sample
            {
                Name = "Chain of Thoughts",
                Category = "AI AssistView",
                Directory = "InteractiveChat/AIAssistView",
                Url = "ai-assistview/thinking",
                MetaTitle = "Blazor AIAssistView Demos - Thinking response Examples | Syncfusion",
                HeaderText = "Blazor AI AssistView Example - Thinking Support",
                NotificationDescription = [@"AI AssistView now supports ThinkingBlock and ThinkingStage features, enabling visualization of AI reasoning progress, processing stages, and response generation workflows."],
                MetaDescription = "Explore the Syncfusion Blazor AI AssistView thinking capabilities to display AI reasoning progress, processing stages, and response generation workflows.",
                FileName = "Thinking.razor",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "Thinking.razor",
                        Id="Thinking",
                    },
                    new SourceCollection
                    {
                        FileName = "PromptResponseData.cs",
                        Id="PromptResponseData",
                    }
                }
            },
            new Sample
            {
                Name = "Loading Indicator",
                Category = "AI AssistView",
                Directory = "InteractiveChat/AIAssistView",
                Url = "ai-assistview/ai-loading-indicator",
                FileName = "AILoadingIndicator.razor",
                MetaTitle = "Blazor AI AssistView - Loading Indicator | AI Demos | Syncfusion",
                HeaderText = "Blazor AI AssistView Loading Indicator Example",
                NotificationDescription = [@"AI AssistView now includes customizable loading indicator templates such as dots, spinners, text status messages, and animated text indicators during response generation."],
                MetaDescription = "This example demonstrates various loading indicator styles displayed in the Blazor AI AssistView component while AI-generated responses are being processed.",
                CustomCanonicalUrl = "https://www.syncfusion.com/blazor-components",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "AILoadingIndicator.razor",
                        Id = "AILoadingIndicator"
                    },
                    new SourceCollection
                    {
                        FileName = "PromptResponseData.cs",
                        Id="PromptResponseData",
                    }
                }
            },
    #if SERVER
            new Sample
            {
                Name = "Telemetry",
                Category = "AI AssistView",
                Directory = "AISamples/AIAssistView",
                Url = "ai-assistview/ai-telemetry",
                MetaTitle = "Blazor AI Examples - Telemetry | AI Demos | Syncfusion",
                HeaderText = "Smart Blazor AI AssistView Telemetry Example",
                NotificationDescription = [@"Experience telemetry in AI AssistView, where every turn reports per-response metrics such as model identifier, input/output/reasoning/cached token counts, and finish details directly in the conversation."],
                MetaDescription = "See how the Syncfusion Blazor Telemetry demo surfaces per-turn AI usage metrics, including model details and token counts, inside AI AssistView responses.",
                FileName = "Telemetry.razor",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "Telemetry.razor",
                        Id="Telemetry",
                    },
                    new SourceCollection
                    {
                        FileName = "PromptResponseData.cs",
                        Id="PromptResponseData",
                    }
                }
            },
            new Sample
            {
                Name = "Mentions",
                Category = "AI AssistView",
                Directory = "AISamples/AIAssistView",
                Url = "ai-assistview/ai-mentions",
                FileName = "Mentions.razor",
                MetaTitle = "Blazor AI Examples - Mention with AI | AI Demos | Syncfusion",
                HeaderText = "Smart Blazor AI AssistView Mention with AI Example",
                MetaDescription = "See how the Syncfusion Blazor Mention with AI demo enables rapid contextual prompting through mentions and delivers AI responses for seamless interactions.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "Mentions.razor",
                        Id="Mentions",
                    },
                    new SourceCollection
                    {
                        FileName = "AssistviewData.cs",
                        Id="AssistviewData",
                    }
                }
            },
            new Sample
            {
                Name = "Citations",
                Category = "AI AssistView",
                Type = SampleType.New,
                Directory = "AISamples/AIAssistView",
                Url = "ai-assistview/ai-citations",
                FileName = "Citations.razor",
                MetaTitle = "Blazor AI Examples - Citations | AI Demos | Syncfusion",
                HeaderText = "Smart Blazor AI AssistView Citations Example",
                MetaDescription = "See how the Syncfusion Blazor Citations demo shows numbered citation chips in AI AssistView answers that link to a Sources list of references and cited sites.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "Citations.razor",
                        Id="Citations",
                    },
                    new SourceCollection
                    {
                        FileName = "AssistviewData.cs",
                        Id="AssistviewData",
                    }
                }
            },
            new Sample
            {
                Name = "Quote Reply",
                Category = "AI AssistView",
                Type = SampleType.New,
                Directory = "AISamples/AIAssistView",
                Url = "ai-assistview/ai-quote",
                FileName = "QuoteReply.razor",
                MetaTitle = "Blazor AI Examples - Quote Reply | AI Demos | Syncfusion",
                HeaderText = "Smart Blazor AI AssistView Quote Reply Example",
                MetaDescription = "See how the Syncfusion Blazor Quote Reply demo lets users quote part of an AI answer in the next prompt using Quote in reply, Alt+Q or the selection toolbar.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "QuoteReply.razor",
                        Id="QuoteReply",
                    },
                    new SourceCollection
                    {
                        FileName = "AssistviewData.cs",
                        Id="AssistviewData",
                    }
                }
            },
            new Sample
            {
                Name = "Math Equations",
                Category = "AI AssistView",
                Type = SampleType.New,
                Directory = "AISamples/AIAssistView",
                Url = "ai-assistview/ai-math",
                FileName = "MathEquations.razor",
                MetaTitle = "Blazor AI Examples - Math Equations | AI Demos | Syncfusion",
                HeaderText = "Smart Blazor AI AssistView Math Equations Example",
                MetaDescription = "See how the Syncfusion Blazor Math Equations demo renders LaTeX formulas in AI AssistView answers with KaTeX, so equations display as clean formatted math.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "MathEquations.razor",
                        Id="MathEquations",
                    },
                    new SourceCollection
                    {
                        FileName = "AssistviewData.cs",
                        Id="AssistviewData",
                    }
                }
            },
    #endif
            new Sample
            {
                Name = "Template",
                Category = "AI AssistView",
                Type = SampleType.Updated,
                Directory = "InteractiveChat/AIAssistView",
                Url = "ai-assistview/template",
                FileName = "Template.razor",
                MetaTitle = "Blazor AIAssistView - Template | InteractiveChat Demo | Syncfusion",
                HeaderText = "Blazor AI AssistView Example - Template Customization",
                NotificationDescription = [@"AI AssistView now supports loading indicator Templates, allowing you to display customized loading content while AI responses are being generated and fetched."],
                MetaDescription = "See how the Syncfusion Blazor AI AssistView uses templates to customize layouts with HTML and styling to enhance AI message presentation and responses",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "Template.razor",
                        Id="Template",
                    },
                    new SourceCollection
                    {
                        FileName = "PromptResponseData.cs",
                        Id="PromptResponseData",
                    }
                }
            },
            new Sample
            {
                Name = "Conversation History",
                Category = "AI AssistView",
                Type = SampleType.New,
                Directory = "InteractiveChat/AIAssistView",
                Url = "ai-assistview/conversation-history",
                FileName = "ConversationHistory.razor",
                MetaTitle = "Blazor AI AssistView - Conversation History | AI Demos | Syncfusion",
                HeaderText = "Blazor AI AssistView Example - Conversation History",
                NotificationDescription = [@"AI AssistView now saves every chat in a conversation history panel, letting users start a new conversation or return to an earlier one."],
                MetaDescription = "See how the Syncfusion Blazor AI AssistView saves conversations in a history panel so users can start new chats, search past ones, and resume them anytime.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "ConversationHistory.razor",
                        Id="ConversationHistory",
                    },
                    new SourceCollection
                    {
                        FileName = "PromptResponseData.cs",
                        Id="PromptResponseData",
                    }
                }
            },
            new Sample
            {
                Name = "Notes Assistant",
                Category = "Use Cases",
                Directory = "InteractiveChat/AIAssistView",
                Url = "ai-assistview/dialog",
                FileName = "Dialog.razor",
                MetaTitle = "Blazor AIAssistView Demos - Notes Assistant Examples | Syncfusion",
                HeaderText = "Blazor AI AssistView Example - Dialog Integration",
                MetaDescription = "See how the Syncfusion Blazor AI AssistView integrates notes assistant in dialogs with structured layouts to provide seamless and guided user assistance.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "Dialog.razor",
                        Id="Dialog",
                    },
                    new SourceCollection
                    {
                        FileName = "PromptResponseData.cs",
                        Id="PromptResponseData",
                    }
                }
            },
             new Sample
            {
                Name = "Speech To Text",
                Category = "Speech",
                Directory = "InteractiveChat/AIAssistView",
                Url = "ai-assistview/ai-speechtotext",
                FileName = "SpeechToText.razor",
                MetaTitle = "Blazor AIAssistView Demos - Speech To Text Examples | Syncfusion",
                HeaderText = "Blazor AI AssistView Example - Speech To Text",
                MetaDescription = "See how the Syncfusion Blazor AI AssistView enables speech to text conversion with voice input and transcription to enhance conversational interactions.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "SpeechToText.razor",
                        Id="SpeechToText",
                    },
                    new SourceCollection
                    {
                        FileName = "OpenAIService.cs",
                        Id="OpenAIService",
                    }
                }
            },
            new Sample
            {
                Name = "Text To Speech",
                Category = "Speech",
                Directory = "InteractiveChat/AIAssistView",
                Url = "ai-assistview/ai-texttospeech",
                FileName = "TextToSpeech.razor",
                MetaTitle = "Blazor AIAssistView Demos - Text To Speech Examples | Syncfusion",
                HeaderText = "Blazor AI AssistView Example - Text To Speech",
                MetaDescription = "See how the Syncfusion Blazor AI AssistView converts responses to audio with playback controls and AI voices to improve accessibility and engagement easily.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "TextToSpeech.razor",
                        Id="TextToSpeech",
                    },
                    new SourceCollection
                    {
                        FileName = "AzureOpenAIService.cs",
                        Id="AzureOpenAIService",
                    }
                }
            }
        };

        public List<Sample> ChatUI { get; set; } = new List<Sample> {
            new Sample
            {
                Name = "Default Functionalities",
                Category = "Chat UI",
                Directory = "InteractiveChat/ChatUI",
                Url = "chat-ui/default-functionalities",
                FileName = "Default.razor",
                MetaTitle = "Blazor ChatUI - Default | InteractiveChat Demos | Syncfusion",
                HeaderText = "Blazor ChatUI Example - Default Functionalities",
                MetaDescription = "See how the Syncfusion Blazor Default Functionalities builds chat interfaces with message history, avatars, and timestamps to enable real time communication.",
                CustomCanonicalUrl = "https://www.syncfusion.com/blazor-components/blazor-chat-ui",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "Default.razor",
                        Id="DefaultFunctionalities",
                    },
                    new SourceCollection
                    {
                        FileName = "ChatMessagesData.cs",
                        Id="ChatMessagesData",
                    }
                }
            },
            new Sample
            {
                Name = "Load On-Demand",
                Category = "Chat UI",
                Directory = "InteractiveChat/ChatUI",
                Url = "chat-ui/loadondemand",
                FileName = "LoadOnDemand.razor",
                MetaTitle = "Blazor ChatUI - Load On-Demand | InteractiveChat Demos | Syncfusion",
                HeaderText = "Blazor ChatUI Example - Load On-Demand Messages",
                MetaDescription = "See how the Syncfusion Blazor Chat UI loads chat history dynamically on demand using virtualization and lazy loading to improve performance and speed.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "LoadOnDemand.razor",
                        Id="LoadOnDemand",
                    },
                    new SourceCollection
                    {
                        FileName = "ChatMessagesData.cs",
                        Id="ChatMessagesData",
                    }
                }
            },
            new Sample
            {
                Name = "File Attachments",
                Category = "Chat UI",
                Directory = "InteractiveChat/ChatUI",
                Url = "chat-ui/attachments",
                FileName = "Attachments.razor",
                MetaTitle = "Blazor ChatUI - File Attachments | InteractiveChat Demos | Syncfusion",
                HeaderText = "Blazor ChatUI Example - File Attached Messages",
                MetaDescription = "See how the Syncfusion Blazor Chat UI supports file uploads and previews within chats to improve communication and enable efficient data sharing workflows.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "Attachments.razor",
                        Id="Attachments",
                    }
                }
            },
            new Sample
            {
                Name = "Template",
                Category = "Chat UI",
                Directory = "InteractiveChat/ChatUI",
                Url = "chat-ui/template",
                FileName = "Template.razor",
                MetaTitle = "Blazor ChatUI - Template | InteractiveChat Demos | Syncfusion",
                HeaderText = "Blazor ChatUI Example - Custom Message Templates",
                MetaDescription = "See how the Syncfusion Blazor Chat UI demonstrates real-world chat applications with integrations and UI components to build complete messaging solutions.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "Template.razor",
                        Id="ChatTemplate",
                    },
                    new SourceCollection
                    {
                        FileName = "ChatMessagesData.cs",
                        Id="ChatMessagesData",
                    }
                }
            },
            new Sample
            {
                Name = "API",
                Category = "Chat UI",
                Directory = "InteractiveChat/ChatUI",
                Url = "chat-ui/api",
                FileName = "Api.razor",
                MetaTitle = "Blazor ChatUI Demos - API Sample | InteractiveChat Demos | Syncfusion",
                HeaderText = "Blazor ChatUI Example - API Methods Usage",
                MetaDescription = "See how the Syncfusion Blazor Chat UI provides API methods to control chat behavior with message handling and scrolling for dynamic chat applications.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "Api.razor",
                        Id="API",
                    },
                    new SourceCollection
                    {
                        FileName = "ChatMessagesData.cs",
                        Id="ChatMessagesData",
                    }
                }
            },
            new Sample
            {
                Name = "Use Case",
                Category = "Chat UI",
                Directory = "InteractiveChat/ChatUI",
                Url = "chat-ui/chat-integration",
                FileName = "ChatIntegration.razor",
                MetaTitle = "Blazor ChatUI - Use Case | InteractiveChat Demos | Syncfusion",
                HeaderText = "Blazor ChatUI Example - Application Integration",
                MetaDescription = "See how the Syncfusion Blazor Chat UI demonstrates real world chat applications with integrations and UI components to build complete messaging solutions.",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "ChatIntegration.razor",
                        Id="ChatIntegration",
                    },
                    new SourceCollection
                    {
                        FileName = "ChatMessagesData.cs",
                        Id="ChatMessagesData",
                    },
                    new SourceCollection
                    {
                        FileName = "ChatIntegration.razor.css",
                        Id="ChatIntegrationStyle"
                    }
                }
            }

        };

        public List<Sample> InlineAIAssist { get; set; } = new List<Sample> {
        #if SERVER
            new Sample
            {
                Name = "Overview",
                Category = "Inline AI Assist",
                Directory = "AISamples/InlineAIAssist",
                Url = "inline-ai-assist/overview",
                FileName = "Overview.razor",
                MetaTitle = "Blazor InlineAIAssist - Overview | InteractiveChat Demos | Syncfusion",
                HeaderText = "Blazor InlineAIAssist - AI Powered Overview Example",
                NotificationDescription = [@"The Blazor Inline AI Assist component streams AI responses inline and inserts AI-generated content directly into the editor; provides customizable commands for performing quick AI queries and exposes response actions to process generated outputs (for example: accept, edit, insert, or discard) and integrate them into the editing workflow."],
                MetaDescription = "Blazor InlineAIAssist demo shows default features such as command menu interacCtions and response menu actions with interactive AI response visualization.",
                CustomCanonicalUrl = "https://www.syncfusion.com/blazor-components",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "Overview.razor",
                        Id="Overview",
                    }
                }
            },
            new Sample
            {
                Name = "Speech To Text",
                Category = "Speech",
                Directory = "AISamples/InlineAIAssist",
                Url = "inline-ai-assist/ai-speech-to-text",
                FileName = "AISpeechToText.razor",
                MetaTitle = "Blazor InlineAIAssist - Speech To Text | AI Demos | Syncfusion",
                HeaderText = "Smart Blazor InlineAIAssist Speech To Text Integration Example",
                NotificationDescription = [@"Inline AI Assist now supports built-in speech-to-text conversion, allowing users to enter prompts through voice and apply AI-generated suggestions to selected meeting note content."],
                MetaDescription = "See how the Syncfusion Blazor Inline AI Assist uses speech-to-text and AI-powered editing to create, review, refine, and apply inline suggestions easily.",
                CustomCanonicalUrl = "https://www.syncfusion.com/blazor-components",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "AISpeechToText.razor",
                        Id="AISpeechToText",
                    }
                }
            },
            new Sample
            {
                Name = "Rich Text Editor",
                Category = "Integration",
                Directory = "AISamples/InlineAIAssist",
                Url = "inline-ai-assist/ai-rich-text-editor",
                FileName = "AiRichTextEditor.razor",
                MetaTitle = "Blazor Inline AI Assist Rich Text Editor Demo | Syncfusion",
                HeaderText = "Blazor InlineAIAssist - Rich Text Editor Integration Example",
                NotificationDescription = [@"Experience the seamless RTE integration in Inline AI Assist, enabling AI-generated content to be edited and inserted directly within the rich text editor."],
                MetaDescription = "Discover Syncfusion Blazor Inline AI Assist in Rich Text Editor. Create, review, and apply AI-powered suggestions inline with accept or discard actions.",
                CustomCanonicalUrl = "https://www.syncfusion.com/blazor-components",
                SourceFiles = new List<SourceCollection>
                {
                    new SourceCollection
                    {
                        FileName = "AiRichTextEditor.razor",
                        Id="AiRichTextEditor",
                    }
                }
            },
        #endif
        };
    }
}
