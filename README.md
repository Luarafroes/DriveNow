

# DriveNow

A car rental management web application developed using **Blazor Web App (.NET 10)**. The application allows staff members to log in and manage cars, create and cancel bookings, and view car rental branch locations.

**CA3 – Full Stack Development 1 (Final Project)**

---

## Project Description

DriveNow is a web application designed to help staff manage the main activities of a car rental company.

After logging in, staff can access a dashboard where they can see information about the cars, bookings and rental locations. They can also add, edit and manage vehicles, create bookings for customers and check the different branch locations.

The application works as a front end and gets its information from three REST APIs provided by egolance.com. I used separate services to communicate with the APIs and added error handling to make sure users receive helpful messages when something goes wrong.

## Features

### Login and User Roles

- Users can log in and log out.
- Custom authentication using an `AuthenticationStateProvider`.
- Login information is kept in protected browser session storage, so users stay logged in when refreshing the page.
- All pages except the Login page require authentication.
- Two different user roles: **Admin** and **Staff**.
- Only Admin users can delete cars.

### Dashboard

- Displays four statistics: Total Cars, Available Cars, Active Bookings and Total Locations.
- Refresh button to update the information.
- Loading indicators while information is being retrieved.
- Displays fallback information if one of the APIs is unavailable.

### Cars

- View all available cars in a table.
- Search cars by registration, make, model or fuel type.
- Filter cars by availability.
- Add new cars and edit existing ones using a pop-up form.
- Form validation with helpful error messages.
- Delete cars with a confirmation message (Admin only).

### Bookings

- View all bookings and their current status (Upcoming, In Progress or Finished).
- Search bookings by customer, vehicle or registration.
- Display booking duration and estimated cost.
- Create new bookings by entering the customer's name and booking dates.
- Prevent overlapping bookings for the same car.
- Display a friendly message if the API returns a booking conflict (HTTP 409).
- View cars that are currently unavailable because of active bookings.
- Delete bookings with a confirmation message.

### Locations

- View all rental branches using cards.
- Search locations by branch name, city or county.
- Open a separate page to see more information about each location.

### Other Features

- Shared state service to keep the sidebar information updated when cars or bookings change.
- Reusable components to avoid repeating the same code.
- Loading indicators, empty states and friendly error messages.
- Custom 404 page for pages that cannot be found.
- Responsive design using Bootstrap 5.

Some of the reusable components include `NavMenu`, `SearchBox`, `ConfirmDeleteModal`, `DashboardCard`, `AppAlert`, `LoadingSpinner`, `CarForm`, `BookingForm` and `LocationCard`.

## Technologies Used

- Blazor Web App
- .NET 10
- C#
- Bootstrap 5.3
- Interactive Server render mode
- REST APIs
- HttpClient and dependency injection
- Data Annotations and EditForm for form validation
- Git and GitHub
- GitHub Actions for automated building and publishing

## APIs Used

The application uses three REST APIs from egolance.com:

| Resource | Endpoint | Operations |
|---|---|---|
| Cars | `https://egolance.com/api/cars` | GET, GET by ID, POST, PUT, DELETE |
| Bookings | `https://egolance.com/api/bookings` | GET, GET by ID, POST, DELETE |
| Locations | `https://egolance.com/api/locations` | GET, GET by ID |

## How to Run the Project

### Requirements

Before running the application, make sure you have:

- Visual Studio with the **ASP.NET and web development** workload.
- **.NET 10 SDK** installed.
- An internet connection to access the APIs and Bootstrap.

### Installation

1. Clone the GitHub repository:

```bash
git clone <repository-url>
```

2. Open `DriveNow.sln` in Visual Studio.

3. Press **F5** or click the green HTTPS run button.

4. The application should open in your browser. The default address is usually `https://localhost:7045`, but this can be different depending on the project settings.

5. Log in using one of the demo accounts below.

You can also run the project from the terminal:

```bash
dotnet run --project DriveNow
```

### Demo Accounts

| Role | Username | Password |
|---|---|---|
| Admin | `admin` | `Admin123!` |
| Staff | `staff` | `Staff123!` |

The user accounts are hard-coded, as allowed by the assignment requirements.

## Local Release Publishing

The application can be published locally in Release mode without deploying it to a public hosting service.

To check and publish the application, open the terminal in the project directory and run the following commands:

**1. Clean the project**

```bash
dotnet clean
```

**2. Restore the project dependencies**

```bash
dotnet restore
```

**3. Build the application in Release mode**

```bash
dotnet build -c Release
```

**4. Publish the application**

```bash
dotnet publish -c Release
```

The published application files are generated inside:

```text
bin/Release/net10.0/publish/
```

The output folder should contain the main application DLL, configuration files, dependencies and static web assets.

This allows the Release version to be checked locally before any future deployment.

## GitHub Actions – Automated Build and Publishing

DriveNow uses GitHub Actions to automate the Release build and publishing process.

A workflow is configured in the repository to run when changes are pushed to the `main` or `master` branch, and when pull requests target those branches.

The workflow performs the following steps:

1. Checks out the GitHub repository.
2. Sets up the .NET 10 SDK.
3. Restores project dependencies.
4. Builds the application in Release mode.
5. Publishes the application.
6. Uploads the published files as a downloadable GitHub Actions artifact.

### Workflow Location

The workflow file is stored in:

```text
.github/
└── workflows/
    └── dotnet.yml
```

### Viewing the Workflow

To check the automated build:

1. Open the DriveNow repository on GitHub.
2. Select the **Actions** tab.
3. Open the latest workflow run.
4. Check whether the build and publishing steps completed successfully.
5. Download the `DriveNow-Release` artifact to access the published application files.

The workflow also supports manual execution through the GitHub Actions interface.

This provides an automated way to check that the application builds and can be packaged correctly.

The workflow prepares the application for a future deployment, but does not deploy it to a public hosting service.

## Security Considerations

Some security considerations were taken into account during development:

- **Authentication:** A custom `AuthenticationStateProvider` is used to manage the user's authentication state.
- **Session storage:** Login information is maintained using protected browser session storage.
- **Authorization:** Pages are protected so users must log in before accessing the application.
- **User roles:** Admin and Staff roles provide different levels of access within the application.
- **Configuration:** Sensitive information such as passwords, API keys and private connection strings should not be stored in files committed to GitHub.
- **Demo accounts:** User accounts are hard-coded for this assignment. A production application should use a secure user database and proper password hashing.

For local development, sensitive configuration values can be managed using .NET User Secrets instead of storing them in committed configuration files.

Example:

```bash
dotnet user-secrets init
dotnet user-secrets set "MySettings:Example" "YourLocalValue"
```

The example setting is illustrative; the application must be configured to read any secrets that it actually needs.

## Deployment

The application was prepared for local execution and automated Release publishing using GitHub Actions. A full deployment to Microsoft Azure was not required for this project.

The application could be hosted in the future using **Microsoft Azure App Service**.

The general deployment process would involve:

1. Publishing the application in Release mode.
2. Creating an Azure App Service configured for the appropriate .NET version.
3. Deploying the published application files.
4. Configuring production settings and environment variables.
5. Testing the application after deployment.

GitHub Actions could also be extended to automate the deployment process by connecting the workflow to Azure and configuring the required deployment credentials as GitHub Secrets.

Before a production deployment, additional configuration would be required, including secure credential management, production authentication settings and appropriate access controls.

Although the application was not deployed to a public hosting service, the local Release publishing and GitHub Actions workflow help prepare it for a possible future deployment.

## Screenshots

The following screenshots show the main pages and features of the DriveNow application.

### Login

![Login Page](DriveNow/Screenshots/LoginPage.png)

### Dashboard

![Dashboard](DriveNow/Screenshots/Dashboard%20%282%29.png)

### Vehicle Management

The vehicle inventory page allows staff to view, search and filter cars. Admin users can also add, edit and delete vehicles.

![Vehicle Inventory](DriveNow/Screenshots/Vehicle%20Inventory.png)

![Add New Vehicle](DriveNow/Screenshots/AddNewVehicle.png)

![Vehicle Details](DriveNow/Screenshots/VehicleDetails.png)

### Booking Management

Staff can create bookings, view booking information and manage existing reservations.

![Bookings](DriveNow/Screenshots/Bookings.png)

![Create New Booking](DriveNow/Screenshots/CreateNewBooking.png)

### Location Management

Users can view all rental branches and open an individual location to see more information.

![Locations](DriveNow/Screenshots/Locations.png)

![Location Details](DriveNow/Screenshots/LocationDetails.png)

### Error Page

![404 Not Found](DriveNow/Screenshots/404.png)

## Project Structure

```text
DriveNow-Repository/
├── .github/
│   └── workflows/
│       └── dotnet.yml
├── DriveNow/
│   ├── Components/
│   │   ├── Layout/     MainLayout, LoginLayout, NavMenu
│   │   ├── Pages/      Home, Login, Cars, Bookings,
│   │   │               Locations, LocationDetails, NotFound
│   │   ├── Shared/     SearchBox, ConfirmDeleteModal,
│   │   │               DashboardCard, AppAlert, LoadingSpinner,
│   │   │               CarForm, BookingForm, LocationCard
│   │   ├── App.razor
│   │   ├── Routes.razor
│   │   └── _Imports.razor
│   ├── Models/         Car, Booking, Location
│   ├── Services/       CarService, BookingService, LocationService,
│   │                   AuthService, CustomAuthStateProvider,
│   │                   AppState, ApiResult
│   └── Program.cs
├── DriveNow.sln
└── README.md
```

## Some Development Decisions

During development, I made a few decisions to keep the application organised and easier to maintain.

- **Service layer:** I created a separate service for each API. This means the pages don't communicate directly with HttpClient, making the code easier to organise and manage.

- **Active bookings:** I decided that a booking is considered active if its end date is today or a future date. This includes both upcoming bookings and bookings that are currently in progress.

- **Booking conflicts:** The booking form checks if a car already has another booking during the selected dates. The API also checks this and can return HTTP 409 if there is a conflict.

- **Location model:** I created the Location model based on the actual API response, which uses `branchName`, `city` and `county`.

- **Search and filters:** I implemented search and filtering directly in the application after loading the data from the APIs. This keeps things simple for the amount of data used in this project.

- **Shared state:** I used a scoped `AppState` service to update information in the sidebar whenever a car or booking is changed.

## Known Limitations

There are a few limitations in the current version of the application:

- User accounts are hard-coded. In a real application, users and passwords would be stored securely in a database.
- Admin and Staff permissions are handled in the application interface. The external APIs do not have their own role restrictions.
- Search and filtering are done in the browser, which might not be the best solution for very large amounts of data.
- Bootstrap is loaded from a CDN, so an internet connection is required.
- The application has not been deployed to a public hosting service.

## Author

**Luara Froes**

Student ID: 78337

Dorset College Dublin

Full Stack Development 1 – CA3

