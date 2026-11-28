using Azure;
using Azure.AI.OpenAI;
using Microsoft.Agents.AI;
using OpenAI.Chat;
internal class ChatOptions
{
    public static async Task BasicChat1(string endpoint, string apiKey, string modelName)
    {
        AzureOpenAIClient azureClient = new AzureOpenAIClient(
            new Uri(endpoint),
            new AzureKeyCredential(apiKey));
        ChatClient chatClient = azureClient.GetChatClient(modelName);

        var requestOptions = new ChatCompletionOptions()
        {
            MaxOutputTokenCount = 4096,
            Temperature = 1.0f,
            TopP = 1.0f,

        };

        List<ChatMessage> messages = new List<ChatMessage>()
        {
            new SystemChatMessage("You are a helpful .NET developer assistant."),
            new UserChatMessage("What is a delegate in c#?"),
        };

        var response = await chatClient.CompleteChatAsync(messages, requestOptions);
        Console.WriteLine(response.Value.Content[0].Text);
    }

    // Manage the history of that conversation and send the latest messages to the model.
    public static async Task MultiTurnChat1(string endpoint, string apiKey, string modelName)
    {

        AzureOpenAIClient azureClient = new AzureOpenAIClient(
            new Uri(endpoint),
            new AzureKeyCredential(apiKey));
        ChatClient chatClient = azureClient.GetChatClient(modelName);

        List<ChatMessage> messages = new List<ChatMessage>()
        {
            new SystemChatMessage("You are a helpful .NET developer assistant."),
            new UserChatMessage("What are the benefits of using delegates in C#?"),
        };

        var response = await chatClient.CompleteChatAsync(messages);
        System.Console.WriteLine(response.Value.Content[0].Text);
        // Append the model response to the chat history.
        messages.Add(new AssistantChatMessage(response.Value.Content[0].Text));
        // Append new user question.
        messages.Add(new UserChatMessage("Give me a practical example of the first benefit?"));

        response = await chatClient.CompleteChatAsync(messages);
        System.Console.WriteLine(response.Value.Content[0].Text);
    }

    // Stream the output from the model as it is generated, instead of waiting for the entire response to be generated.
    public static async Task StreamOutputChat1(string endpoint, string apiKey, string modelName)
    {

        AzureOpenAIClient azureClient = new AzureOpenAIClient(
            new Uri(endpoint),
            new AzureKeyCredential(apiKey));
        ChatClient chatClient = azureClient.GetChatClient(modelName);

        List<ChatMessage> messages = new List<ChatMessage>()
        {
            new SystemChatMessage("You are a helpful .NET developer assistant."),
            new UserChatMessage("What are the benefits of using delegates in C#?"),
        };

        await foreach (StreamingChatCompletionUpdate update in chatClient.CompleteChatStreamingAsync(messages))
        {
            foreach (ChatMessageContentPart updatePart in update.ContentUpdate)
            {
                System.Console.Write(updatePart.Text);
            }
        }
        System.Console.WriteLine("");

    }
    public static async Task UserPromptChat1(string endpoint, string apiKey, string modelName)
    {
        // Create Azure OpenAI client
        var client = new AzureOpenAIClient(
            new Uri(endpoint),
            new AzureKeyCredential(apiKey));
        var chatClient = client.GetChatClient(modelName);
        // System prompt — sets the AI's personality
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage("You are a helpful .NET developer assistant."),
        };
        Console.WriteLine("AI Assistant ready! Type your question (or 'exit' to quit)\n");
        while (true)
        {
            Console.Write("You: ");
            var userInput = Console.ReadLine();
            if (string.IsNullOrEmpty(userInput) || userInput == "exit") break;
            messages.Add(new UserChatMessage(userInput));
            Console.Write("AI: ");
            var result = await chatClient.CompleteChatAsync(messages);
            var response = result.Value.Content[0].Text;
            Console.WriteLine(response);
            Console.WriteLine();
            // Add response to history → enables multi-turn conversation
            messages.Add(new AssistantChatMessage(response));
        }
    }


    // AI Agent Chat 1 - a simple implementation of an AI agent that can answer questions.
    public static async Task AIAgentChat1(string endpoint, string apiKey, string modelName)
    {
        Console.WriteLine("Hi, I'm your .NET developer assistant! I can help you with questions about C# and .NET.");
        var azureClient = new AzureOpenAIClient(
            new Uri(endpoint),
            new AzureKeyCredential(apiKey));

        ChatClient chatClient = azureClient.GetChatClient(modelName);

        AIAgent agent = chatClient.AsAIAgent(
            instructions: "You are a helpful .NET developer assistant. Give only 3 benefits of using C# and .NET feature given by the user.",
            name: "DotNetAssistant");
        Console.Write("Enter a .NET or C# feature to ask about the benefits: ");
        var userPrompt = Console.ReadLine() ?? "Delegate";

        var response = await agent.RunAsync(
            userPrompt);

        Console.WriteLine(response);
    }


    // AI Agent Chat 1 - a simple implementation of an AI agent that can answer questions and don't have a conversation with the user.
    public static async Task AIAgentChatStateless(string endpoint, string apiKey, string modelName)
    {
        Console.WriteLine("Hi, I'm your .NET developer assistant! I can help you with questions about C# and .NET.");
        var azureClient = new AzureOpenAIClient(
            new Uri(endpoint),
            new AzureKeyCredential(apiKey));

        ChatClient chatClient = azureClient.GetChatClient(modelName);

        AIAgent agent = chatClient.AsAIAgent(
            instructions: "You are a helpful .NET developer assistant. Give only 3 benefits of using C# and .NET feature given by the user.",
            name: "DotNetAssistant");
        Console.Write("Enter a .NET or C# feature to ask about the benefits: ");
        var userPrompt = Console.ReadLine() ?? "Delegate";

        var response = await agent.RunAsync(
            userPrompt);

        Console.WriteLine(response);

        //Now ask the agent what was the last question asked by the user and what was the answer given by the agent.
        response = await agent.RunAsync(
            "What was the last question asked by the user and what was the answer given by the agent?");
        Console.WriteLine("Agent Answer for What was the last question asked by the user and what was the answer given by the agent?");
        Console.WriteLine(response);
        //This AI Agent is Stateless, so it does not remember the previous conversation. If you want to make it stateful, you can use a database or a file to store the conversation history and retrieve it when needed.
    }

    // AIAgentChatStateful - a simple implementation of an AI agent that can answer questions and have a conversation with the user, and remembers the previous conversation.
    public static async Task AIAgentChatStateful(string endpoint, string apiKey, string modelName)
    {
        Console.WriteLine("Hi, I'm your .NET developer assistant! I can help you with questions about C# and .NET.");
        var azureClient = new AzureOpenAIClient(
            new Uri(endpoint),
            new AzureKeyCredential(apiKey));

        ChatClient chatClient = azureClient.GetChatClient(modelName);

        AIAgent agent = chatClient.AsAIAgent(
            instructions: "You are a helpful .NET developer assistant. Remember details from this conversation and use them in later answers.",
            name: "StatefulDotNetAssistant");

        // The same session must be passed to every RunAsync call. The agent stores
        // the conversation state in this session between requests.
        AgentSession session = await agent.CreateSessionAsync();

        Console.WriteLine("Ask questions about C# or .NET. Type 'exit' to quit.");
        while (true)
        {
            Console.Write("You: ");
            var userPrompt = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(userPrompt) ||
                userPrompt.Equals("exit", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            var response = await agent.RunAsync(userPrompt, session);

            Console.Write("Assistant: ");
            Console.WriteLine(response);

            response = await agent.RunAsync(
            "What was the last question asked by the user and what was the answer given by the agent?",  session);
            Console.WriteLine("Agent Answer for What was the last question asked by the user and what was the answer given by the agent?");
            Console.WriteLine(response);
        }

    }

    // AI Agent Chat 2 - a small RAG example: retrieve context, augment the prompt, then generate an answer.
    //For a beginner-friendly demo, use an in-memory knowledge base first. Later, replace the retrieval method with Azure AI Search or a vector database.
    public static async Task AIAgentChatRAG(string endpoint, string apiKey, string modelName)
    {
        var azureClient = new AzureOpenAIClient(
            new Uri(endpoint),
            new AzureKeyCredential(apiKey));

        ChatClient chatClient = azureClient.GetChatClient(modelName);

        AIAgent agent = chatClient.AsAIAgent(
            instructions: """
                Answer using only the supplied retrieved context.
                If the context does not contain the answer, say that you do not know.
                Keep the answer concise.
                """,
            name: "RagDotNetAssistant");

        var documents = new[]
        {
            "A C# delegate is a type-safe reference to a method. Delegates support callbacks and event handlers.",
            "Interfaces define a contract that classes can implement. A class can implement multiple interfaces.",
            "LINQ enables querying collections with methods such as Where, Select, OrderBy, and GroupBy.",
            "Async and await allow asynchronous operations without blocking the calling thread."
        };

        Console.Write("Ask a C# or .NET question: ");
        var userPrompt = Console.ReadLine() ?? string.Empty;

        // Retrieval: select the documents sharing the most words with the question.
        var terms = userPrompt.Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var retrievedDocuments = documents
            .Select(document => new
            {
                Document = document,
                Score = terms.Count(term =>
                    document.Contains(term, StringComparison.OrdinalIgnoreCase))
            })
            .Where(item => item.Score > 0)
            .OrderByDescending(item => item.Score)
            .Take(2)
            .Select(item => item.Document)
            .ToArray();

        var context = retrievedDocuments.Length == 0
            ? "No relevant documents were retrieved."
            : string.Join(Environment.NewLine, retrievedDocuments);

        // Augmentation: provide the retrieved context to the agent with the question.
        var augmentedPrompt = $"""
            Retrieved context:
            {context}

            Question: {userPrompt}
            """;

        // Generation: ask the agent to answer using the augmented prompt.
        var response = await agent.RunAsync(augmentedPrompt);

        /*
         * The current retrieval implementation uses keyword matching only for demonstration. 
         * For a production-quality RAG implementation, replace RetrieveDocuments with a search 
         * against Azure AI Search, typically using vector embeddings and optionally hybrid 
         * keyword-plus-vector search. In a typical RAG implementation, the retrieval step is separate from the generation step,
         * Example in the Azure AI search, chunks of contents would be stored in a vector database, and the retrieval step would return the most relevant chunks based on the user's query. 
         * Like the user prompt woud be converted to a vector embedding and used to search the vector database for the most relevant chunks of content.
         * That means the user prompt vector would be matched with the vector embeddings of the stored chunks to find the most relevant ones. This is called vector search or semantic search (Retrival).       
         * The user prompt would be augmented with the retrieved context before being sent to the model for generation.
         * That means the retrieved chunks would then be combined with the user prompt to create an augmented prompt that is sent to the model for generation. The generated response would then be returned to the user.         

         */

        Console.WriteLine(response);
    }

}