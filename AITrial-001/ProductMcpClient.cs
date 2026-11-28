using Azure;
using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using OpenAI.Chat;
internal class ProductMcpClient
{
    public static async Task McpAgentChat(
    string endpoint,
    string apiKey,
    string modelName)
    {
        AIAgent agent;
        string serverProjectPath = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            "ProductMcpServer",
            "ProductMcpServer.csproj"));

        await using (var mcpClient =
            await McpClient.CreateAsync(
                new StdioClientTransport(
                    new StdioClientTransportOptions
                    {
                        Name = "Product MCP Server",
                        Command = "dotnet",
                        Arguments =
                        [
                            "run",
                            "--project",
                            serverProjectPath,
                            "--no-launch-profile"
                        ]
                    })))
        {
            var tools = await mcpClient.ListToolsAsync();

            agent = CreateAgent(
                endpoint,
                apiKey,
                modelName,
                """
            You are a product assistant.
            Use the available MCP tools when product information is required.
            Do not invent product information.
            """,
                "ProductMcpAssistant",
                tools);

            Console.Write("Ask about a product: ");
            var question = Console.ReadLine() ?? string.Empty;

            var response = await agent.RunAsync(question);

            Console.WriteLine(response);
        }
    }

    private static AIAgent CreateAgent(
    string endpoint,
    string apiKey,
    string modelName,
    string instructions,
    string name,
    IEnumerable<AITool>? tools = null)
    {
        var azureClient = new AzureOpenAIClient(
            new Uri(endpoint),
            new AzureKeyCredential(apiKey));

        ChatClient chatClient = azureClient.GetChatClient(modelName);

        return chatClient.AsAIAgent(
            instructions: instructions,
            name: name,
            tools: tools?.ToArray());
    }

}