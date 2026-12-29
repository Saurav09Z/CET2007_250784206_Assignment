# Game Library and Player Stats Manager

## 1. Project Overview

The Game Library and Player Stats Manager is a C# console application developed to manage players and their gameplay statistics. The system allows users to register players, record and update gameplay statistics, search for players, and generate reports based on player activity and game scores.

The application uses JSON file storage to save and load player information between sessions. It also includes a logging system to record important application activities.

## 2. Features

- **Player Management:** Register, list, rename and remove players.
- **Game List: Display the two predefined games.
- **Gameplay Statistics:** Record and update players' gameplay hours and high scores.
- **Player Search:** Search for players using their player ID or username.
- **Reports:** Generate reports showing the most active players and top scores for a selected game.
- **Data Persistence:** Save and load player information and gameplay statistics using JSON files.
- **Application Logging:** Record important application events and errors in a text log file.
- **Input Validation:** Validate user input and handle invalid data to maintain data consistency.

## 3. Technologies Used

- C#
- .NET 10
- Visual Studio 2026
- JSON for data persistence
- MSTest for unit testing
- Git and GitHub for version control

## 4. Project Structure

The solution is organised into four projects to separate responsibilities and improve maintainability. Each project handles a specific part of the application.

| Project | Responsibility |
|---|---|
| GameLibrary.Presentation | Handles the console user interface and application entry point. |
| GameLibrary.Services | Contains the application logic, player management, gameplay statistics and report generation. |
| GameLibrary.Persistence | Handles JSON data storage and application logging. |
| GameLibrary.Tests |  Contains unit and integration tests for core application functionality. |

## 5. Design Choices

### User Interface Structure

The console interface is split by responsibility. `ConsoleUI` handles the main menu, `PlayerMenu` handles player management and gameplay statistics,
`SearchMenu` handles searches and `ReportMenu` handles reports. `ConsoleHelper` contains shared input and display methods.

### Object-Oriented Programming

The application uses object-oriented programming principles to organise its functionality:

- **Encapsulation:** Classes control access to their internal data through properties and methods.
- **Inheritance:** Report classes inherit from a common abstract Report class.
- **Abstraction:** Interfaces such as `IReport`, `IDataStore` and `ILogger` define contracts for different components.
- **Polymorphism:** Different report classes provide their own implementations of report generation and can be handled through the common `IReport` interface.

### Design Patterns

**Singleton Pattern**

The Logger class uses the Singleton pattern so that all parts of the application write to the log through one shared object, keeping logging consistent and controlled in one place.

**Factory Pattern**

The Factory pattern is implemented through `ReportFactory` to create different report types. This separates report creation from the console user interface and reduces its dependency on concrete report classes.

### Search and Sorting Algorithms

The application implements the following algorithms:

- **Linear Search:** Used to find players by their player ID.
- **Binary Search:** Used to find players by username. A copy of the player collection is sorted with LINQ `OrderBy`, followed by a manual binary search. Sorting on every search adds overhead, so reusing the sorted list would be a future improvement.
- **Insertion Sort:** Used to arrange players in descending order of total gameplay hours in the most active players report.
- **LINQ (built-in) Sorting:** Used in the Top Score report to order players by their highest score in the selected game using OrderByDescending.

## 6. How to Run the Application

### Prerequisites

- Windows operating system.
- Visual Studio 2026.
- .NET 10 SDK.

### Running the Application

1. Clone or download the project repository from GitHub.
2. Open `CET2007_250784206_Assignment.slnx` in Visual Studio 2026.
3. Set `GameLibrary.Presentation` as the startup project.
4. Build the solution.
5. Run the application using Visual Studio.

When the application runs, a Data directory is automatically created in the GameLibrary.Presentation output directory if it does not already exist. This directory stores the `players.json` data file and the `application.log` file.

## 7. Running Unit Tests

1. Open the solution in Visual Studio 2026.
2. Open **Test Explorer** from the Test menu.
3. Select **Run All Tests**.
4. Review the test results in Test Explorer.

The test project uses MSTest to verify core application functionality through unit and integration tests. Unit tests cover areas such as player management, gameplay statistics, reports and JSON persistence, while integration tests verify that different components work together correctly.

## 8. Version Control

Git and GitHub were used to manage the source code and track development progress through regular commits. Commit messages describe the changes made during development, providing a record of the implementation process.

### Continuous Integration

GitHub Actions is used to automate the build and testing process. The workflow runs on a Windows environment using the .NET 10 SDK.
When code is pushed to the master branch or a pull request is created, the workflow automatically:

1. Restores the project dependencies.
2. Builds the solution to check for compilation errors.
3. Runs the automated unit and integration tests.

This helps identify build or testing issues whenever changes are made to the project.
