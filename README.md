# .NET Application - Setup & Run Guide

## Prerequisites

Before you begin, ensure you have the following installed:

### 1. .NET 9 SDK
- Download and install .NET 9 SDK from [dotnet.microsoft.com](https://dotnet.microsoft.com/download/dotnet/9.0)
- Verify installation:
  ```bash
  dotnet --version
  ```

### 2. Visual Studio Code
- Download and install VS Code from [code.visualstudio.com](https://code.visualstudio.com/)
- Install the **C# Dev Kit** extension from the Extensions marketplace

### 3. SQL Server
- **Windows:** Install SQL Server (Express/Developer/Standard) from [microsoft.com/sql-server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- **macOS/Linux:** Use SQL Server in Docker:
  ```bash
  docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Password" -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
  ```

### 4. SQL Server Management Tool (Optional)
- **SQL Server Management Studio (SSMS)** - Windows only
- **Azure Data Studio** - Cross-platform alternative
- **VS Code SQL Server extension** - For managing databases directly in VS Code

## Getting Started

### Clone the Repository

1. **Clone the project:**
   ```bash
   git clone <repository-url>
   cd <project-directory>
   ```

2. **Open in VS Code:**
   ```bash
   code .
   ```

3. **Restore dependencies:**
   ```bash
   dotnet restore
   ```

### Database Setup

1. **Update connection string:**
   - Edit `appsettings.json`
   - Update the connection string with your SQL Server credentials:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=YourDatabaseName;User Id=sa;Password=YourPassword;TrustServerCertificate=True"
     }
   }
   ```

2. **Apply database migrations:**
   ```bash
   dotnet ef database update
   ```
   
   If Entity Framework tools are not installed:
   ```bash
   dotnet tool install --global dotnet-ef
   ```

## Running the Application

### Development Server

1. **Run the application:**
   ```bash
   dotnet run
   ```

2. **Access the application:**
   - The application URL will be displayed in the terminal (typically `http://localhost:5000`)
   - Open your browser and navigate to the displayed URL

3. **Run with hot reload (recommended for development):**
   ```bash
   dotnet watch run
   ```
