# Student Management System

A web-based application for managing student records, built with ASP.NET Core MVC.

## 📋 Features

- **Student Management**
  - View all students
  - Add new students
  - Edit existing student information
  - View student details
  - Delete students

- **Data Validation**
  - Client-side and server-side validation
  - Required field validation
  - Email format validation
  - Phone number validation

## 🚀 Technologies Used

- **Backend**: ASP.NET Core MVC
- **Database**: SQL Server
- **Frontend**: 
  - HTML5, CSS3
  - Bootstrap 5
  - jQuery
  - jQuery Validation
- **ORM**: Entity Framework Core

## ⚙️ Prerequisites

- .NET 8.0 SDK or later
- SQL Server (LocalDB, Express, or full version)
- Visual Studio 2022 or Visual Studio Code

## 🛠️ Setup and Installation

1. **Clone the repository**
   ```bash
   git clone [repository-url]
   cd Student
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update the connection string**
   - Open `appsettings.json`
   - Update the connection string with your SQL Server credentials
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost,1433;Database=StudentsDb;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;Trusted_Connection=False;"
   }
   ```

4. **Run database migrations**
   The application is configured to create the database automatically on first run. If you want to use migrations instead, run:
   ```bash
   dotnet ef database update
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```
   Or run from Visual Studio by pressing F5.

6. **Access the application**
   Open a web browser and navigate to:
   ```
   https://localhost:5001
   ```
   or
   ```
   http://localhost:5000
   ```

## 📂 Project Structure

```
Student/
├── Controllers/        # MVC Controllers
├── Data/               # Data context and database configuration
├── Models/             # Domain models
├── Views/              # Razor views
├── wwwroot/            # Static files (CSS, JS, images)
├── Program.cs          # Application entry point
└── appsettings.json    # Configuration settings
```

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Built with [.NET Core](https://dotnet.microsoft.com/)
- Styled with [Bootstrap](https://getbootstrap.com/)
- Icons from [Bootstrap Icons](https://icons.getbootstrap.com/)
