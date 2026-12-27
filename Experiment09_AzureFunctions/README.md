# Experiment 09 – Azure Functions and Durable Functions

## Aim

To implement serverless order processing using Azure Functions HTTP Trigger, Timer Trigger, Durable Function Chaining and Fan-out/Fan-in orchestration.

## Technologies Used

- C# and .NET 10
- Azure Functions Core Tools 4.17.0
- Azure Functions Isolated Worker
- Azurite Storage Emulator 3.38.0
- Azure Durable Functions
- PowerShell
- Visual Studio Code

## Part A – HTTP Trigger

Implemented an HTTP-triggered function to receive customer orders, validate input and calculate the total order amount.

Endpoint: POST /api/orders

### Test Results

- Product: Laptop
- Quantity: 2
- Unit Price: INR 45,000
- Total Amount: INR 90,000
- Status: Processed

## Part B – Timer Trigger

Implemented a scheduled function that executes every 30 seconds using a CRON expression.

The function identifies and removes sample pending orders older than 24 hours.

### Test Results

- Orders before cleanup: 4
- Expired orders removed: 2
- Remaining orders: 2
- Execution duration: 279 ms
- Execution status: Succeeded

## Part C – Durable Function Chaining

Implemented sequential order processing using a Durable Functions orchestrator.

Endpoint: POST /api/orders/workflow

### Workflow

1. Validate Order
2. Process Payment
3. Send Confirmation

### Test Results

- Order validation: Successful
- Simulated payment amount: INR 90,000
- Confirmation: Generated
- Orchestration status: Completed

## Part D – Fan-out/Fan-in

Implemented concurrent activity scheduling for multiple customer orders using Durable Functions.

The orchestrator schedules independent activities and aggregates their results using Task.WhenAll.

Endpoint: POST /api/orders/batch

### Test Results

| Product | Quantity | Total Amount (INR) |
|---|---:|---:|
| Laptop | 2 | 90,000 |
| Mouse | 5 | 2,500 |
| Keyboard | 3 | 3,600 |
| Total | 10 | 96,100 |

- Total orders: 3
- Successful orders: 3
- Combined order value: INR 96,100
- Orchestration status: Completed

## Execution Steps

1. Install .NET 10 SDK, Azure Functions Core Tools and Azurite.
2. Start Azurite using the azurite command.
3. Configure AzureWebJobsStorage as UseDevelopmentStorage=true in local.settings.json.
4. Configure FUNCTIONS_WORKER_RUNTIME as dotnet-isolated.
5. Navigate to the OrderFunctions project.
6. Execute dotnet build.
7. Execute func start --port 7071.
8. Test the HTTP endpoints using PowerShell.
9. Verify Timer Trigger logs and Durable Functions orchestration results.

## Evidence

The Screenshots and Outputs directories contain execution evidence and test results.

## Conclusion

Successfully implemented and tested HTTP-triggered functions, scheduled background processing, sequential orchestration and Fan-out/Fan-in patterns using Azure Functions and Durable Functions.

The experiment was executed locally using Azure Functions Core Tools and Azurite without an Azure subscription. Order cleanup uses in-memory sample data, and payment and confirmation operations are simulated. Azure cloud deployment, real payment processing and production-level testing were not performed.