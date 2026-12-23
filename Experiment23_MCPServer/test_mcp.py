
import asyncio
import sys
from pathlib import Path

from mcp import ClientSession, StdioServerParameters
from mcp.client.stdio import stdio_client


async def main():

    server_params = StdioServerParameters(
        command=sys.executable,
        args=[
            str(Path(__file__).resolve().parent / "mcp_server.py")
        ]
    )

    async with stdio_client(server_params) as (read, write):

        async with ClientSession(read, write) as session:

            await session.initialize()

            print("===== MCP CONNECTION SUCCESSFUL =====")

            tools = await session.list_tools()

            print("\n===== AVAILABLE MCP TOOLS =====")

            for tool in tools.tools:
                print("Tool:", tool.name)
                print("Description:", tool.description)
                print("-" * 40)

            test_cases = [
                ("get_products", {}),
                ("get_product", {"product_id": 1}),
                ("search_products", {"name": "Mouse"}),
                ("check_availability", {"product_id": 4})
            ]

            for tool_name, arguments in test_cases:

                print(f"\n===== {tool_name.upper()} =====")

                result = await session.call_tool(
                    tool_name,
                    arguments=arguments
                )

                for content in result.content:
                    if content.type == "text":
                        print(content.text)


if __name__ == "__main__":
    asyncio.run(main())
