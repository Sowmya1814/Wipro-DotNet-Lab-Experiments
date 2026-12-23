# Experiment 16 – GitHub Copilot Assisted Development

## Aim

To use GitHub Copilot for generating, reviewing and testing a Customer CRUD Web API.

## Technologies Used

- C#
- ASP.NET Core Web API
- .NET 10
- GitHub Copilot Chat
- xUnit
- Visual Studio Code
- PowerShell

## Implementation

- Customer model with data annotations
- Repository interface and implementation
- REST API controller
- Dependency injection
- In-memory customer management
- CRUD operations
- xUnit unit tests
- Copilot suggestion evaluation

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | /api/customers | Retrieve all customers |
| GET | /api/customers/{id} | Retrieve a customer |
| POST | /api/customers | Create a customer |
| PUT | /api/customers/{id} | Update a customer |
| DELETE | /api/customers/{id} | Delete a customer |

## Execution

Run the API:

`dotnet run --project CustomerAPI/CustomerAPI.csproj`

Run unit tests:

`dotnet test CustomerAPI.Tests/CustomerAPI.Tests.csproj`

## Evidence

The Screenshots folder contains evidence of Copilot-assisted code generation, CRUD testing and unit testing.

## Conclusion

A Customer CRUD Web API was developed using GitHub Copilot Chat, with repository-based data management, validation, dependency injection and unit testing. Generated code was reviewed and integrated manually.