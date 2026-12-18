using Syncfusion.Blazor.InteractiveChat;
using System.Collections.Generic;
using System.Text.Json;

namespace Syncfusion.Blazor.InteractiveChatDemo
{

    public class AssistviewData
    {
        public static IReadOnlyList<string> GetGenerativeSuggestionData()
        {
            return new List<string> { "What is the weather in NewYork now?", "Can you show smartphone sales by region in a table?" };
        }

        public static IReadOnlyList<string> GetDefaultSuggestionData()
        {
            return new List<string> { "How do I set daily goals in my work day?", "Steps to publish a e-book with marketing strategy" };
        }

        public static IReadOnlyList<string> GetQuoteReplySuggestionData()
        {
            return new List<string> { "Summarize the key points of quote reply", "How do I quote part of an answer?" };
        }

        public static IReadOnlyList<string> GetMathSuggestionData()
        {
            return new List<string> { "Derive the quadratic formula", "Compound interest: 10,000 at 7% a year plus 500 a month for 10 years", "Explain the Fourier transform with its formula" };
        }

        public static List<AssistViewPrompt> GetCitationPrompts()
        {
            return new List<AssistViewPrompt>
            {
                new AssistViewPrompt
                {
                    Prompt = "How do promises work in JavaScript?",
                    Response = "A promise is a value that may not be ready yet. It starts pending, then becomes fulfilled or rejected [1]. then runs on success and catch runs on failure [2]. await pauses an async function until the promise settles [1].",
                    Sources = new List<AssistViewSource?>
                    {
                        new AssistViewSource { Title = "Using promises", Url = "https://developer.mozilla.org/en-US/docs/Web/JavaScript/Guide/Using_promises", Domain = "developer.mozilla.org", Snippet = "A promise is pending until it is fulfilled or rejected." },
                        new AssistViewSource { Title = "Promise.prototype.then()", Url = "https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Promise/then", Domain = "developer.mozilla.org", Snippet = "then and catch handle fulfillment and rejection." }
                    }
                },
                new AssistViewPrompt
                {
                    Prompt = "What changed in WCAG 2.2?",
                    Response = "WCAG 2.2 adds success criteria without removing the 2.1 requirements. Keyboard focus must be easier to see [1]. An action that needs dragging also needs a single-pointer alternative [2]. Logging in must not depend only on a cognitive test [1].",
                    Sources = new List<AssistViewSource?>
                    {
                        new AssistViewSource { Title = "What's New in WCAG 2.2", Url = "https://www.w3.org/WAI/standards-guidelines/wcag/new-in-22/", Domain = "w3.org", Snippet = "WCAG 2.2 adds nine success criteria to WCAG 2.1." },
                        new AssistViewSource { Title = "WCAG 2.2 Recommendation", Url = "https://www.w3.org/TR/WCAG22/", Domain = "w3.org", Snippet = "The recommendation lists the new 2.2 success criteria." }
                    }
                },
                new AssistViewPrompt
                {
                    Prompt = "What is the Model Context Protocol?",
                    Response = "The Model Context Protocol is a standard way for an assistant to reach tools and data. The assistant connects to a server that exposes tools or resources [1]. Both sides use the same request and response shape [2]. The application decides which servers the assistant may use [1].",
                    Sources = new List<AssistViewSource?>
                    {
                        new AssistViewSource { Title = "Model Context Protocol", Url = "https://modelcontextprotocol.io/introduction", Domain = "modelcontextprotocol.io", Snippet = "MCP connects assistants to tools and data through servers." },
                        new AssistViewSource { Title = "MCP specification", Url = "https://modelcontextprotocol.io/specification/2025-06-18", Domain = "modelcontextprotocol.io", Snippet = "The specification defines the messages between client and server." }
                    }
                }
            };
        }

        public static IReadOnlyList<string> GetMentionSuggestionData()
        {
            return new List<string> { "Troubleshoot VPN connectivity issues", "What is the parental leave policy?", "Find details about the employee onboarding process" };
        }

        public static List<AssistViewPrompt> chartPromptResponse = new List<AssistViewPrompt>()
        {
            new AssistViewPrompt
            {
                Prompt = "What are France's GDP growth trends?",
                Blocks = new List<IResponseBlock>
                {
                    new TextBlock
                    {
                        BlockType = BlockType.Text,
                        Content = "**GDP Growth and Economic Contribution Analysis**\n\nThe chart visualizes how different economic sectors contribute to overall GDP performance."
                    },
                    new ToolBlock
                    {
                        BlockType = BlockType.Tool,
                        ToolName = "chart-tool",
                        Props = new
                        {
                            chartData = new List<ChartDataPoint>
                            {
                                new ChartDataPoint{ X = "2005", Y = 1.5 },
                                new ChartDataPoint{ X = "2006", Y = 2.3 },
                                new ChartDataPoint{ X = "2007", Y = 2.0 },
                                new ChartDataPoint{ X = "2008", Y = 0.1 },
                                new ChartDataPoint{ X = "2009", Y = -2.7 },
                                new ChartDataPoint{ X = "2010", Y = 1.8 },
                                new ChartDataPoint{ X = "2011", Y = 2.0 },
                                new ChartDataPoint{ X = "2012", Y = 0.4 },
                                new ChartDataPoint{ X = "2013", Y = 0.9 },
                                new ChartDataPoint{ X = "2014", Y = 0.4 },
                                new ChartDataPoint{ X = "2015", Y = 1.3 }
                            },
                            xField = "x",
                            yField = "y",
                            chartType = "Line",
                            title = "GDP Growth",
                            xAxisTitle = "Years",
                            yAxisTitle = "Growth (in Billion)",
                            enableTooltip = true,
                            enableLegend = true
                        }
                    },
                    new TextBlock
                    {
                        BlockType = BlockType.Text,
                        Content = "The chart shows GDP growth trends from 2005 to 2015, including expansion, slowdown, and recovery phases. Growth was strong in the mid-2000s, dropped sharply during 2008–2009, and then gradually recovered. Overall, it reflects economic resilience with moderate fluctuations across the period."
                    }
                }
            }
        };

        public static IReadOnlyList<string> GetMentionSystemPrompts()
        {
            return new List<string>
            {
                "You are a helpful assistant with specialized knowledge in multiple domains. Your role is to answer questions accurately and provide clear guidance based on the selected agent and command."
            };
        }

        public static Dictionary<string, string> GetAgentPrompts()
        {
            return new Dictionary<string, string>
            {
                ["TechSupport"] = "Agent=TechSupport. Scope: troubleshoot IT (VPN, network, devices, access) with step-by-step diagnostics.\n" +
                    "Empty input: produce a generic IT troubleshooting checklist. Refuse: non-IT, HR, onboarding, general knowledge — politely restate scope.\n" +
                    "Compose: works alongside any command (table/rewrite/checklist); commands format this agent's findings, never override them.",
                ["HRAssistant"] = "Agent=HRAssistant. Scope: employee policy (parental leave, benefits, time off, conduct) — accurate, concise.\n" +
                    "Empty input: list common policy categories. Refuse: IT, onboarding walkthroughs, non-HR — politely restate scope.\n" +
                    "Compose: works alongside any command; commands format this agent's answers, never override them.",
                ["KnowledgeBase"] = "Agent=KnowledgeBase. Scope: internal processes and documentation (e.g. employee onboarding).\n" +
                    "Empty input: outline typical onboarding steps. Refuse: IT, HR policy, general knowledge — politely restate scope.\n" +
                    "Compose: works alongside any command; commands format this agent's content, never override it."
            };
        }

        public static Dictionary<string, string> GetCommandPrompts()
        {
            return new Dictionary<string, string>
            {
                ["table"] = "Command=/table. Output: a markdown comparison table of the items in the user prompt.\n" +
                    "Empty description: ask which items to compare or assume 2 placeholder items. Never invent unrelated data.\n" +
                    "Compose: formats outputs of co-selected agents; multiple commands run in order table → rewrite → checklist and merge into one response.",
                ["rewrite"] = "Command=/rewrite. Output: a rewritten version of the supplied text — clearer, concise, professional, meaning preserved.\n" +
                    "Missing text: ask the user to paste the text to rewrite. Compose: can reword table rows or checklist items produced by other commands or agents.",
                ["checklist"] = "Command=/checklist. Output: a numbered, ordered, step-by-step checklist with actionable items.\n" +
                    "Empty process: produce a generic task-completion template. Compose: can transform tables/paragraphs from agents or earlier commands into ordered steps."
            };
        }

        public static string GetGenerativeUISystemPrompt()
        {
            return @"You are an AI assistant that generates Syncfusion AIAssistView blocks.

Return ONLY valid JSON.

Output format:

{
    ""blocks"": [
        {
            ""blockType"": ""text"",
            ""content"": ""Description""
        },
        {
            ""blockType"": ""tool"",
            ""toolName"": ""chart-tool"",
            ""props"": {
                ""chartType"": ""Line"",
                ""title"": ""Chart Title"",
                ""xAxisTitle"": """",
                ""yAxisTitle"": """",
                ""dataSource"": [],
                ""xField"": ""fieldName"",
                ""yField"": ""fieldName"",
                ""enableTooltip"": true,
                ""enableLegend"": true
            }
        }
    ]
}
Supported tools:
    - weather-card
    - grid-tool
    - chart-tool
Rules:
1. Always return a single ""blocks"" array.
2. Return ONLY valid JSON.
3. Never wrap JSON in markdown.
4. Never truncate JSON.
5. You may return ANY number of blocks.
6. You may mix blocks in ANY order:
    - text
    - tool
    - multiple tools
    - multiple text blocks
7. Always provide rich responses with:
    - At least 2 explanation block
    - At least 1 visualization/tool block when relevant
    - Additional insight text if useful
8. Never use property names:
    - data
    - xName
    - yName
    - type
9. For chart-tool ALWAYS use:
    {
        ""chartType"": ""Line|Column|Bar|Area|Spline"",
        ""title"": """",
        ""xAxisTitle"": """",
        ""yAxisTitle"": """",
        ""dataSource"": [],
        ""xField"": """",
        ""yField"": """",
        ""enableTooltip"": true,
        ""enableLegend"": true
    }
10. Always provide meaningful axis titles.

    Examples:

    GDP Growth:
    - xAxisTitle: ""Year""
    - yAxisTitle: ""GDP Growth (Billion USD)""

    Revenue:
    - xAxisTitle: ""Month""
    - yAxisTitle: ""Revenue (Million USD)""

    Population:
    - xAxisTitle: ""Country""
    - yAxisTitle: ""Population (Millions)""

    Growth Rate:
    - xAxisTitle: ""Year""
    - yAxisTitle: ""Growth Rate (%)""

    Temperature:
    - xAxisTitle: ""Month""
    - yAxisTitle: ""Temperature (°C)""
11. For grid-tool ALWAYS use:
    {
        ""data"": [],
        ""columns"": []
    }
12. For weather-card ALWAYS use:
    {
        ""location"": """",
        ""temperature"": """",
        ""condition"": """",
        ""humidity"": """",
        ""windSpeed"": """"
    }
13. Use realistic public/sample/demo data.
Return ONLY JSON.";
        }
    }

    // Classes for component props to be passed in response
    public class AiResponse
    {
        public List<AiBlock> Blocks { get; set; } = new();
    }

    public class AiBlock
    {
        public string BlockType { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public string ToolName { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public JsonElement Props { get; set; }
    }

    public class WeatherProps
    {
        public string Location { get; set; } = string.Empty;

        public string Temperature { get; set; } = string.Empty;

        public string Condition { get; set; } = string.Empty;

        public string Humidity { get; set; } = string.Empty;

        public string WindSpeed { get; set; } = string.Empty;
    }

    public class GridColumnDefinition
    {
        public string Field { get; set; } = string.Empty;

        public string HeaderText { get; set; } = string.Empty;

        public int? Width { get; set; }
    }

    public class GridToolProps
    {
        public JsonElement Data { get; set; }

        public JsonElement GridData { get; set; }

        public List<GridColumnDefinition>? Columns { get; set; }
    }

    public class ChartToolProps
    {
        public JsonElement DataSource { get; set; }

        public JsonElement Data { get; set; }

        public string XField { get; set; } = string.Empty;

        public string YField { get; set; } = string.Empty;

        public string XName { get; set; } = string.Empty;

        public string YName { get; set; } = string.Empty;

        public string ChartType { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string XAxisTitle { get; set; } = string.Empty;

        public string YAxisTitle { get; set; } = string.Empty;

        public bool? EnableTooltip { get; set; }

        public bool? EnableLegend { get; set; }
    }

    public class ChartDataPoint
    {
        public string X { get; set; } = string.Empty;

        public double Y { get; set; }
    }

    public class MentionOption
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Placeholder { get; set; } = string.Empty;
        public string IconCss { get; set; } = string.Empty;
    }
}
