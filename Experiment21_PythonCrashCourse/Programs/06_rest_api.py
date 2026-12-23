# REST API using Requests

import requests
import json
from pathlib import Path

url = "https://jsonplaceholder.typicode.com/users"

try:
    response = requests.get(url, timeout=15)

    response.raise_for_status()

    users = response.json()

    print("HTTP Status Code:", response.status_code)
    print("Total Users:", len(users))

    print("\n===== API User Details =====")

    for user in users:
        print("ID:", user["id"])
        print("Name:", user["name"])
        print("Email:", user["email"])
        print("City:", user["address"]["city"])
        print("-" * 35)

    data_folder = Path(__file__).resolve().parent.parent / "Data"
    data_folder.mkdir(exist_ok=True)

    output_file = data_folder / "api_users.json"

    with open(output_file, "w", encoding="utf-8") as file:
        json.dump(users, file, indent=4)

    print("\nAPI response saved successfully.")

except requests.exceptions.RequestException as error:
    print("API Request Failed:", error)

except ValueError as error:
    print("Invalid JSON Response:", error)