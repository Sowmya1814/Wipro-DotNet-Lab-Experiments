# Experiment 03 – Model-Level Validation and Custom Routing

## Aim
To develop an ASP.NET Core MVC application demonstrating model-level validation, cross-field validation, attribute routing and conventional routing.

## Technologies Used
- ASP.NET Core MVC (.NET 10)
- C#
- Razor Views
- HTML and Bootstrap
- Data Annotations
- Visual Studio Code

## Features Implemented
- Student registration form
- Required field validation
- Email format validation
- Age range validation
- Age and Date of Birth consistency validation
- Start Date and End Date validation
- Custom validation using IValidatableObject
- Attribute routing
- Conventional routing
- Integer route constraints
- Anti-forgery token validation

## Application Routes

| Route | Description |
|---|---|
| /student/register | Student registration |
| /student/success | Registration success |
| /student/index | Default conventional route |
| /students/2027/IT | Custom conventional route |
| /students/attribute/2027/IT | Custom attribute route |
| /student/details/101 | Integer route constraint |

## Testing
- Empty field validation
- Invalid email validation
- Invalid age range validation
- Age and DOB mismatch validation
- Invalid end date validation
- Successful registration
- Custom routing verification
- Invalid route constraint verification

## How to Run

1. Open the project in Visual Studio Code.
2. Execute `dotnet build`.
3. Execute `dotnet run`.
4. Open the localhost URL with `/student/register`.

## Screenshots
Application screenshots are stored in the Screenshots folder.

## Scope
This application demonstrates validation and routing. Database persistence is not implemented.

## Result
The ASP.NET Core MVC application was successfully implemented with model-level validation, cross-field validation and custom routing.