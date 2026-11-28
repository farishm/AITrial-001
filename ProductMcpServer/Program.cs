using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();

[McpServerToolType]
public static class ProductTools
{
    [McpServerTool]
    [Description("Searches the product catalog by product name or category.")]
    public static string SearchProducts(
        [Description("The product name or category to search for.")]
        string query)
    {
        if (query.Contains("laptop", StringComparison.OrdinalIgnoreCase))
        {
            return "Laptop Pro 15: 16 GB RAM, 512 GB SSD, price $1,299.";
        }

        if (query.Contains("monitor", StringComparison.OrdinalIgnoreCase))
        {
            return "Monitor UltraWide 34: 3440x1440 resolution, price $599.";
        }

        return "No matching products were found.";
    }

    [McpServerTool]
    [Description("Returns the current product catalog summary.")]
    public static string GetCatalogSummary()
    {
        return "The catalog contains laptops, monitors, keyboards, and docking stations.";
    }
}