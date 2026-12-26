# Experiment 14 – Azure App Configuration and Key Vault

## Aim

To implement dynamic feature configuration and external secret management in an ASP.NET Core Web API and demonstrate Azure App Configuration, Key Vault and Managed Identity integration concepts.

## Technologies Used

- ASP.NET Core Web API (.NET 10)
- IConfiguration
- JSON Configuration
- .NET User Secrets
- Azure App Configuration
- Azure Key Vault
- Managed Identity

## Implementation

### Dynamic Feature Configuration

- Implemented a PremiumReports feature flag.
- Enabled automatic configuration reload.
- Enabled and disabled the feature without restarting or redeploying the application.
- Restricted premium report access when the feature was disabled.

### Secret Management

- Stored a sample database connection string outside the project source code.
- Stored a generated sample API key using .NET User Secrets.
- Retrieved configuration values through IConfiguration.
- Verified secret availability without exposing actual values.
- Restricted the secret verification endpoint to the Development environment.

### Azure Integration

- Prepared Azure App Configuration integration sample.
- Prepared Azure Key Vault integration sample.
- Documented Managed Identity authentication and required RBAC roles.

## API Endpoints

| Endpoint | Purpose |
|---|---|
| GET /api/features/status | Verify feature flag status |
| GET /api/features/premium-report | Access premium report |
| GET /api/secrets/status | Verify secret configuration |

## Execution Results

| Test Case | Result |
|---|---|
| Feature disabled | Passed |
| Runtime feature enablement | Passed |
| Premium report access | Passed |
| Connection string retrieval | Passed |
| API key retrieval | Passed |
| Secret values hidden from API response | Passed |

## Deployment Status

Dynamic feature configuration and secret retrieval were demonstrated locally.

.NET User Secrets is intended for development and does not provide the production security guarantees of Azure Key Vault.

Azure cloud integration is provided as an unexecuted reference sample. Actual cloud resource creation, Managed Identity authentication, database connectivity and external API authentication were not tested.

## Conclusion

Successfully demonstrated dynamic feature configuration without application redeployment and external secret retrieval without exposing sensitive values. Azure integration samples were prepared for future cloud deployment.