--------------------Cinema Manager – C# Console Application------------------------

A C# Console Application for managing cinema operations, including movies, customers, tickets, theaters, screens, and showtimes.
The application uses JSON-based persistence to store and retrieve data between sessions.

 Features

 Movie Management

View available movies with details (genre, duration, rating)

 Customer Management

View existing customers

Add new customers with seat and screen assignment

 Ticket Management

View issued tickets

Add new tickets linked to customers and movies

 Theater Management

View cinema theaters and their locations

 Screen Management

View cinema screens with seating capacity

 Showtime Management

View movie showtimes with date, time, and screen assignment

 Persistent Storage

Automatic save/load using JSON files

 Technologies Used

C# (.NET)

Console Application

System.Text.Json

File I/O (System.IO)

 Project Structure
CinemaManager/
│
├── Program.cs
├── movies.json
├── customers.json
├── tickets.json
├── theaters.json
├── screens.json
├── showtimes.json
└README.md

Data Persistence

All data is stored locally using JSON serialization:

Entity	File Name
Movies	movies.json
Customers	customers.json
Tickets	tickets.json
Theaters	theaters.json
Screens	screens.json
Showtimes	showtimes.json

Data is:

Loaded on application start

Saved automatically on exit

▶️ How to Run the Application
Prerequisites

.NET SDK installed

Visual Studio / VS Code / CLI

Steps
dotnet run


or

Open the project in Visual Studio
Press Ctrl + F5

 Sample Data

The application includes predefined sample data on first run:

Popular movies (Inception, Titanic, Avengers, etc.)

Multiple theaters and screens

Sample showtimes

One default customer and ticket (if none exist)

 Core Classes

Movie

Customer

Ticket

Theater

Screen

Showtime

Each class represents a real-world cinema entity and is serialized into JSON.

⚠️ Limitations

No seat availability validation

No authentication or authorization

Console-based UI only

No relational database (JSON storage only)

 Future Improvements

Seat reservation validation

Admin / User roles

Dynamic pricing

Reporting and statistics

GUI (WPF / WinForms) or Web version (ASP.NET)

 Testing

Currently, the project does not include automated tests.
Manual testing can be done through the console interface.

 Author

Developed as a learning and practice project for:

C# fundamentals

Console applications

File handling & JSON serialization

 License

This project is licensed under the MIT License.
Feel free to use, modify, and distribute.
