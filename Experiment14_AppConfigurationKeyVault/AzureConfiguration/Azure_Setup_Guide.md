# Azure App Configuration and Key Vault Setup

## Azure App Configuration

1. Create an Azure App Configuration resource.
2. Create a configuration key named `FeatureFlags:PremiumReports`.
3. Set its value to `true` or `false`.
4. Configure dynamic refresh with a 30-second refresh interval.
5. Modify the configuration value without redeploying the application.

## Azure Key Vault

Create the following secrets:

| Secret Name | Purpose |
|---|---|
| ConnectionStrings--DefaultConnection | Database connection string |
| ExternalAPI--ApiKey | External API authentication key |

The Key Vault configuration provider maps double hyphens to configuration separators.

## Managed Identity

1. Enable System Assigned Managed Identity in Azure App Service.
2. Assign the App Configuration Data Reader role on Azure App Configuration.
3. Assign the Key Vault Secrets User role on Azure Key Vault configured for Azure RBAC.
4. Configure the resource endpoints in the application.
5. Retrieve configuration and secrets using Managed Identity without storing authentication credentials in source code.

## Implementation Status

The Azure integration code is provided as a reference sample. Actual Azure resource creation, role assignments, cloud configuration refresh and Managed Identity authentication have not been executed.

The local implementation demonstrates dynamic configuration using ASP.NET Core configuration reload and development secret storage using .NET User Secrets.