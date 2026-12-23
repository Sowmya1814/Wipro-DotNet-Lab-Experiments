
# Experiment 23 – Model Context Protocol (MCP) Server

## Aim

To expose REST API endpoints as MCP tools and demonstrate
tool discovery and execution using an MCP client.

## Technologies Used

- Python 3.11
- FastAPI
- Uvicorn
- Model Context Protocol (MCP 1.x)
- Requests
- JSON
- STDIO Transport

## Implementation

1. Developed a Product Management REST API.
2. Created an MCP server using FastMCP.
3. Exposed REST API endpoints as MCP tools.
4. Implemented an asynchronous MCP client.
5. Established communication using STDIO transport.
6. Tested tool discovery and execution.
7. Verified product details and stock availability.

## MCP Tools

| Tool | Description |
|---|---|
| get_products | Retrieves all products |
| get_product | Retrieves a product by ID |
| search_products | Searches products by name |
| check_availability | Checks product stock |

## Execution

Install dependencies:

    python -m pip install -r requirements.txt

Start the Product REST API:

    python -m uvicorn product_api:app --port 8000

Run the MCP client in another terminal:

    python test_mcp.py

## Results

- MCP connection established successfully.
- All four MCP tools discovered successfully.
- Product information retrieved from the REST API.
- Product search executed successfully.
- Stock availability verified successfully.

## Screenshots

Refer to the Screenshots folder for implementation evidence.

## Conclusion

Successfully implemented a local MCP server that exposes
REST API endpoints as callable tools and demonstrated
communication between an MCP client and the Product API.

