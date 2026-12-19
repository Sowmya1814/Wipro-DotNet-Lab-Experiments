# Experiment 05 – AJAX with MVC

## Aim

To develop an ASP.NET Core MVC application that implements cascading dropdowns and live product search using AJAX, JSON responses and partial views without full-page reloads.

## Technologies Used

- ASP.NET Core MVC (.NET 10)
- C#
- Razor Views
- HTML, CSS and Bootstrap
- JavaScript and jQuery
- AJAX
- JSON
- Visual Studio Code

## Features Implemented

### 1. Cascading Dropdowns

- Country, State and City selection.
- Dynamic loading of states based on the selected country.
- Dynamic loading of cities based on the selected state.
- Automatic resetting of dependent dropdowns.
- JSON-based AJAX communication.
- Dynamic location result using a Razor partial view.

### 2. Live Product Search

- Real-time product search.
- Search by product name and category.
- Case-insensitive filtering.
- Dynamic product count.
- Product list rendered using a partial view.
- No matching products notification.
- 300 ms debounce to reduce unnecessary requests.

### 3. AJAX and Partial Views

- Asynchronous communication with MVC controllers.
- JSON responses for retrieving data.
- Partial HTML responses for updating page sections.
- Cancellation of previous dropdown and search requests.
- No full-page reload during AJAX operations.

## Project Structure

- Controllers/
  - LocationController.cs
  - ProductController.cs
- Models/
  - Country.cs
  - State.cs
  - City.cs
  - Product.cs
- Data/
  - SampleData.cs
- Views/
  - Location/
    - Index.cshtml
    - _LocationResult.cshtml
  - Product/
    - Index.cshtml
    - _ProductList.cshtml
  - Shared/
    - _Layout.cshtml
- Screenshots/
- Program.cs
- README.md

## Application Endpoints

| Endpoint | Purpose |
|---|---|
| /Location/Index | Cascading dropdown page |
| /Location/GetStates | Retrieve states as JSON |
| /Location/GetCities | Retrieve cities as JSON |
| /Location/LocationResult | Render location partial view |
| /Product/Index | Live product search page |
| /Product/Search | Retrieve filtered products as JSON |
| /Product/ProductList | Render product list partial view |

## Working Principle

1. The user selects a dropdown value or enters a search query.
2. jQuery sends an asynchronous AJAX request to the MVC controller.
3. The controller filters the sample data.
4. The controller returns JSON data or rendered partial HTML.
5. JavaScript updates the relevant page section without reloading the entire page.

## How to Run

Prerequisite: .NET 10 SDK.

Run the following commands from the project directory:

    dotnet restore
    dotnet build
    dotnet run

Open the localhost URL displayed in the terminal.

Use the navigation bar to access Cascading Dropdowns and Live Product Search.

## Testing

- Country, State and City selection.
- Dependent dropdown resetting.
- Product name and category search.
- Empty search and no-result handling.
- JSON response verification.
- Partial view rendering.
- AJAX request verification using browser developer tools.

## Screenshots

Implementation and testing screenshots are available in the Screenshots folder.

## Result

Successfully developed an ASP.NET Core MVC application implementing cascading dropdowns, live product search, AJAX communication, JSON responses and dynamic partial view updates without full-page reloads.