# Experiment 13 – CI/CD using GitHub Actions and Azure DevOps

## Aim

To implement an automated CI/CD pipeline for an ASP.NET Core Web API using GitHub Actions and prepare a multi-stage deployment pipeline using Azure DevOps.

## Technologies Used

- ASP.NET Core Web API (.NET 10)
- Git and GitHub
- GitHub Actions
- Azure DevOps YAML
- Docker
- xUnit
- PowerShell

## Implementation

### 1. Automated Unit Testing

- Created an xUnit test project for the Product API.
- Implemented product input validation test cases.
- Integrated automated testing into the CI pipeline.

### 2. GitHub Actions Pipeline

Configured a workflow to automatically execute on pushes and pull requests targeting the main branch.

Pipeline stages:

- Checkout source code.
- Install .NET SDK.
- Restore dependencies.
- Build the application.
- Execute automated unit tests.
- Upload test results as artifacts.
- Build the Docker image.
- Start the application container.
- Verify application availability.
- Verify unauthorized access returns HTTP 401.
- Clean up the test container.

### 3. Azure DevOps Pipeline

Prepared a multi-stage YAML pipeline containing:

- Build and Test stage.
- Application publishing.
- Artifact generation.
- Production deployment stage.
- Production environment for approval checks.
- Azure App Service deployment configuration.

### 4. Execution Results

| Parameter | Result |
|---|---|
| GitHub Actions Workflow | Successful |
| Workflow Run | #5 |
| Build and Test | Passed |
| Docker Build and Smoke Test | Passed |
| Authentication Verification | Passed |
| Total Execution Time | 1 minute 29 seconds |
| Test Artifacts | Generated |

## Project Structure

- ProductAPI.Tests – Automated unit tests.
- Pipelines – GitHub Actions and Azure DevOps YAML files.
- Screenshots – Pipeline execution evidence.
- Outputs – Unit test results and execution artifacts.

## Deployment Status

The GitHub Actions pipeline was successfully executed using a temporary Docker container on a GitHub-hosted runner.

The Azure DevOps pipeline is provided as a deployment template. Actual Azure App Service deployment, Azure service connection setup and production approval configuration require an Azure environment and have not been executed.

## Conclusion

Successfully implemented and verified an automated build, testing and container-based smoke testing pipeline using GitHub Actions. A multi-stage Azure DevOps deployment pipeline was also prepared to demonstrate enterprise CI/CD architecture.