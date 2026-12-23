
from mcp.server.fastmcp import FastMCP
import requests

mcp = FastMCP("Product Management MCP")

BASE_URL = "http://127.0.0.1:8000"


def call_api(endpoint, params=None):
    try:
        response = requests.get(
            f"{BASE_URL}{endpoint}",
            params=params,
            timeout=10
        )

        response.raise_for_status()
        return response.json()

    except requests.exceptions.RequestException as error:
        return {"error": str(error)}


@mcp.tool()
def get_products() -> list | dict:
    """Retrieve all products with price and stock details."""
    return call_api("/products")


@mcp.tool()
def get_product(product_id: int) -> dict:
    """Retrieve a specific product using its product ID."""
    return call_api(f"/products/{product_id}")


@mcp.tool()
def search_products(name: str) -> list | dict:
    """Search products by their name."""
    return call_api(
        "/products/search",
        params={"name": name}
    )


@mcp.tool()
def check_availability(product_id: int) -> dict:
    """Check whether a product is available in stock."""
    return call_api(
        f"/products/{product_id}/availability"
    )


if __name__ == "__main__":
    mcp.run(transport="stdio")
