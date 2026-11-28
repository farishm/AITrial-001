using Azure;
using Azure.AI.OpenAI;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;

Console.WriteLine("Hello, AI World!");

// Load config from appsettings.json
var config = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var endpoint = config["AzureOpenAI:Endpoint"]!;
var apiKey = config["AzureOpenAI:ApiKey"]!;
var modelName = config["AzureOpenAI:DeploymentName"]!;


// Basic Chat 1
//await ChatOptions.BasicChat1(endpoint, apiKey, modelName);

// Multi-Turn Chat 1
//await ChatOptions.MultiTurnChat1(endpoint, apiKey, modelName);

// Stream Output Chat 1
//await ChatOptions.StreamOutputChat1(endpoint, apiKey, modelName);

// User PromptChat 1
//await ChatOptions.UserPromptChat1(endpoint, apiKey, modelName);

// AI Agent Chat
//await ChatOptions.AIAgentChat1(endpoint, apiKey, modelName);

// Stateless AI Agent Chat
//await ChatOptions.AIAgentChatStateless(endpoint, apiKey, modelName);

// Stateful AI Agent Chat
//await ChatOptions.AIAgentChatStateful(endpoint, apiKey, modelName);

//AI Agent Chat 2  
//await ChatOptions.AIAgentChatRAG(endpoint, apiKey, modelName);

// Product MCP Agent Chat
await ProductMcpClient.McpAgentChat(endpoint, apiKey, modelName);

