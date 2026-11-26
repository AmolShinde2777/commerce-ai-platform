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

    public static FunctionTool UpdateProduct { get; } =
        ResponseTool.CreateFunctionTool(
            functionName: "update_product",
            functionDescription:
                "Updates one or more fields of an existing product. " +
                "Use this tool when the user explicitly asks to change product information such as price, name, description, SKU, quantity, category, or image.",
            functionParameters: BinaryData.FromString(
                """
                {
                "type": "object",
                "properties": {
                    "id": {
                    "type": "string",
                    "description": "The unique ID of the product."
                    },
                    "name": {
                    "type": ["string", "null"],
                    "description": "The new product name."
                    },
                    "sku": {
                    "type": ["string", "null"],
                    "description": "The new product SKU."
                    },
                    "description": {
                    "type": ["string", "null"],
                    "description": "The new product description."
                    },
                    "price": {
                    "type": ["number", "null"],
                    "description": "The new product price."
                    },
                    "quantityInStock": {
                    "type": ["integer", "null"],
                    "description": "The new quantity available in stock."
                    },
                    "categoryName": {
                    "type": ["string", "null"],
                    "description": "The new product category."
                    },
                    "imageUrl": {
                    "type": ["string", "null"],
                    "description": "The new product image URL."
                    }
                },
                "required": [
                    "id",
                    "name",
                    "sku",
                    "description",
                    "price",
                    "quantityInStock",
                    "categoryName",
                    "imageUrl"
                ],
                "additionalProperties": false
                }
                """),
            strictModeEnabled: true);

    public static FunctionTool ActivateProduct { get; } =
        ResponseTool.CreateFunctionTool(
            functionName: "activate_product",
            functionDescription:
                "Activates a product so it becomes Active in the catalog. " +
                "Use this tool only when the user explicitly asks to activate or publish a product. " +
                "This changes the product's lifecycle status; update_product cannot do that.",
            functionParameters: BinaryData.FromString(
                """
                {
                "type": "object",
                "properties": {
                    "id": {
                    "type": "string",
                    "description": "The unique ID of the product to activate."
                    }
                },
                "required": [
                    "id"
                ],
                "additionalProperties": false
                }
                """),
            strictModeEnabled: true);

    public static FunctionTool ArchiveProduct { get; } =
        ResponseTool.CreateFunctionTool(
            functionName: "archive_product",
            functionDescription:
                "Archives a product so it becomes Archived and is retired from the catalog. " +
                "Use this tool only when the user explicitly asks to archive a product. " +
                "This changes the product's lifecycle status; update_product cannot do that. " +
                "It does not delete the product.",
            functionParameters: BinaryData.FromString(
                """
                {
                "type": "object",
                "properties": {
                    "id": {
                    "type": "string",
                    "description": "The unique ID of the product to archive."
                    }
                },
                "required": [
                    "id"
                ],
                "additionalProperties": false
                }
                """),
            strictModeEnabled: true);
}