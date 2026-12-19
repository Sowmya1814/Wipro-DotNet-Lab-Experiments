# Experiment 04 – Session, Cookies and MVC Filters

## Aim

To implement session management, cookies and custom MVC filters in an ASP.NET Core MVC application.

## Technologies Used

- ASP.NET Core MVC
- .NET 10
- C#
- Razor Views
- Bootstrap
- Visual Studio Code
- Git and GitHub

## Features Implemented

### 1. Session Management

- Session-based shopping cart.
- Add and remove products.
- Update product quantities.
- Calculate total cart amount.
- Maintain cart data across requests.
- Clear shopping cart.

### 2. Cookie Management

- Login with Remember Me functionality.
- Store remembered username for seven days.
- Retrieve username from cookies.
- Remove cookie when Remember Me is disabled.
- HttpOnly and SameSite cookie configuration.

### 3. Custom Authorization Filter

- Implemented using IAuthorizationFilter.
- Validates user session.
- Prevents unauthorized dashboard access.
- Redirects unauthenticated users to the login page.

### 4. Action Filter

- Implemented using IActionFilter.
- Logs action execution start and completion.
- Measures execution time using Stopwatch.
- Registered globally through dependency injection.

### 5. Exception Filter

- Implemented using IExceptionFilter.
- Handles unhandled controller action exceptions.
- Logs exception details.
- Displays a user-friendly error page.

### 6. Filter Registration Levels

| Level | Filter |
|---|---|
| Global | ExecutionTimeFilter |
| Global | CustomExceptionFilter |
| Controller | ControllerLoggingFilter |
| Action | SessionAuthorizationFilter |

## Application Routes

| Route | Purpose |
|---|---|
| /Cart/Index | Product listing |
| /Cart/ViewCart | Shopping cart |
| /Account/Login | Login and Remember Me |
| /Account/Dashboard | Protected dashboard |
| /Home/TestException | Exception filter demonstration |

## How to Run

1. Open the project folder in Visual Studio Code.
2. Execute `dotnet restore`.
3. Execute `dotnet build`.
4. Execute `dotnet run`.
5. Open the localhost URL displayed in the terminal.

## Demo Credentials

- Username: admin
- Password: Admin@123

These credentials are for educational demonstration only. Remember Me stores only the username, not the password.

## Screenshots

Implementation and testing screenshots are available in the Screenshots folder.

## Result

Successfully implemented session-based shopping cart management, cookie-based username remembrance, custom authorization, action and exception filters at different registration levels using ASP.NET Core MVC and .NET 10.