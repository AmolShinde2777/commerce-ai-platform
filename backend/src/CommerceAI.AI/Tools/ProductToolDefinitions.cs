using OpenAI.Responses;

namespace CommerceAI.AI.Tools;

public static class ProductToolDefinitions
{
    public static FunctionTool GetProducts { get; } =
        ResponseTool.CreateFunctionTool(
            functionName: "get_products",
            functionDescription: "Gets all products from the commerce catalog.",
            functionParameters: BinaryData.FromString(
                """
                {
                  "type": "object",
                  "properties": {},
                  "additionalProperties": false
                }
                """),
            strictModeEnabled: true);

    public static FunctionTool GetProduct { get; } =
        ResponseTool.CreateFunctionTool(
            functionName: "get_product",
            functionDescription: "Gets a single product from the commerce catalog by its ID.",
            functionParameters: BinaryData.FromString(
                """
                {
                  "type": "object",
                  "properties": {
                    "id": {
                      "type": "string",
                      "description": "The unique ID of the product."
                    }
                  },
                  "required": [
                    "id"
                  ],
                  "additionalProperties": false
                }
                """),
            strictModeEnabled: true);

    public static FunctionTool SearchProducts { get; } =
        ResponseTool.CreateFunctionTool(
            functionName: "search_products",
            functionDescription:
                "Searches the commerce catalog for products matching a search term. " +
                "The search can match product name, SKU, description, or category.",
            functionParameters: BinaryData.FromString(
                """
                {
                "type": "object",
                "properties": {
                    "query": {
                    "type": "string",
                    "description": "The product name, SKU, description, or category to search for."
                    }
                },
                "required": [
                    "query"
                ],
                "additionalProperties": false
                }
                """),
            strictModeEnabled: true);
}