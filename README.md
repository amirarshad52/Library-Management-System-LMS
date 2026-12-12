# 📚 Library Management System (LMS)

[![LinkedIn](https://img.shields.io/badge/LinkedIn-Amir%20Arshad-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/aamir-arshad-40531725a/)
[![GitHub](https://img.shields.io/badge/GitHub-amirarshad52-181717?style=for-the-badge&logo=github)](https://github.com/amirarshad52)

**Developed by [Amir Arshad](https://www.linkedin.com/in/aamir-arshad-40531725a/)**

![.NET](https://img.shields.io/badge/.NET-10-512BD4) ![Architecture](https://img.shields.io/badge/Architecture-Layered-blue) ![Status](https://img.shields.io/badge/Status-Active%20Development-green)

A modern, role-based **Library Management System** built with ASP.NET Core MVC, .NET 10, Entity Framework Core 10, and Microsoft SQL Server.

The system is designed to simplify library operations, manage multiple libraries, organize book collections, track physical book copies, handle book circulation, and provide centralized administration through a secure and structured web application.

---

## 📖 Project Overview

The Library Management System (LMS) is a web-based application developed to manage library resources and daily library activities efficiently.

It follows a layered architecture that separates presentation, business logic, data access, and domain models. This makes the application easier to maintain, extend, test, and update.

The system supports multiple libraries, centralized administration, library-specific management, staff operations, and student access.

---

## ✨ Key Features

### 🔐 Authentication and Security
- Google Sign-In authentication.
- Email verification through Google authentication.
- Role-based authentication and authorization.
- Secure application authentication cookies.
- Active and inactive account management.
- Session validation against current account status and role.
- Secure configuration using ASP.NET Core User Secrets during development.

### 🏛️ Multi-Library Management
- Centralized management of multiple libraries.
- Assign Library Managers and Staff to specific libraries.
- Monitor library activity across the system.
- Manage library assignments and transfers.
- View library-specific book and circulation statistics.

### 📚 Book Catalogue Management
- Centralized book catalogue.
- Add and manage book information.
- Store book title, author, publisher, description, and other details.
- Upload and display book cover images.
- Search and filter books.
- Organize physical copies separately from book records.

### 📦 Physical Book Copy Management
- Maintain multiple physical copies of a book.
- Generate and manage individual copy records.
- Track copy availability and status.
- Support Available, Issued, and Maintenance statuses.
- Maintain library-specific copy records.

### 🔄 Book Issue and Return
- Issue available book copies to students.
- Record issue and due dates.
- Process book returns.
- Track currently borrowed books.
- Monitor overdue loans.
- Maintain borrowing history.
- Enforce borrowing limits and circulation rules.

### 👥 User Management
- Manage system users and profiles.
- Support different user roles.
- Activate and deactivate accounts.
- Maintain user account audit records.
- Manage library-specific staff assignments.

### 📊 Dashboard and Reporting
- Role-specific dashboards.
- Library statistics and summaries.
- Total books and physical copies.
- Currently borrowed and returned books.
- Visual charts and graphical reports.

---

## 👤 User Roles

The application supports four main roles:

| Role | Responsibilities |
|---|---|
| Admin | System-wide administration and monitoring of all libraries. |
| Library Manager | Management of an assigned library and its operations. |
| Staff | Daily library operations, including book issue and return. |
| Student | Access to the library catalogue and personal borrowing information. |

Each role has its own authorized features and dashboard.

---

## 🏗️ Project Architecture

The application follows a layered architecture to maintain separation of concerns.

```text
Library Management System
├── LMS/                  # Presentation layer
│   ├── Controllers/
│   ├── Views/
│   ├── Models/
│   ├── wwwroot/
│   └── Program.cs
├── BLL/                  # Business logic layer
│   ├── Books/
│   ├── BookCopies/
│   ├── Loans/
│   ├── Authentication/
│   ├── AdminManagement/
│   ├── Dashboard/
│   ├── Reports/
│   ├── StudentPortal/
│   ├── AccountProfile/
│   ├── Chat/
│   ├── Emailing/
│   └── Extensions/
├── DAL/                  # Data access layer
│   ├── DB/
│   ├── Queries/
│   │   ├── BookQueries.cs
│   │   ├── BookCopyQueries.cs
│   │   ├── LoanQueries.cs
│   │   ├── AuthenticationQueries.cs
│   │   ├── SessionQueries.cs
│   │   └── ...
│   └── Extensions/
├── Model/
│   └── ViewModels/
└── LMS.slnx
```

### Layer Responsibilities

- **LMS:** MVC controllers, Razor views, static assets and application configuration.
- **BLL:** Application services and workflow coordination using direct service classes registered through dependency injection.
- **DAL:** Entity Framework Core context, database entities and dedicated query classes for database operations. Some query methods also retain associated validation and mapping from the original implementation.
- **Model:** Shared ViewModels used for data transfer and presentation.

### Recent Refactoring

- Consolidated database operations into 15 dedicated classes under `DAL/Queries`.
- Replaced custom service interfaces with direct service classes.
- Updated controller references and dependency injection registrations.
- Added the DAL-to-Model project reference for shared ViewModels.
- Addressed reported session-query syntax errors and project-reference issues.
- Preserved the existing UI, Razor templates, static assets and database schema as the refactoring scope.

---

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| .NET 10 | Application framework |
| ASP.NET Core MVC | Web application architecture |
| Entity Framework Core 10 | ORM and database access |
| Microsoft SQL Server | Relational database |
| SQL Server Management Studio | Database administration |
| Razor Views | Dynamic user interfaces |
| HTML5 | Web page structure |
| CSS3 | Styling and layouts |
| JavaScript | Client-side interactions |
| Google Authentication | User sign-in |
| Visual Studio | Development environment |
| Git and GitHub | Version control and source management |

---

## 🗄️ Database

The application uses Microsoft SQL Server with Entity Framework Core.

The database is designed to manage:

- User accounts and authentication information.
- Admin profiles.
- Staff profiles.
- Student profiles.
- Library records.
- Book catalogue records.
- Physical book copies.
- Loan transactions.
- Email notifications.
- User account audit logs.
- User library transfer records.
- Internal messages.

The database structure supports relational integrity, unique constraints, and controlled deletion behavior.

---

## ⚙️ Prerequisites

Before running the application, install:

1. Visual Studio 2026 or a compatible Visual Studio version.
2. .NET 10 SDK.
3. Microsoft SQL Server.
4. SQL Server Management Studio (SSMS).
5. Git.
6. A Google Cloud project with OAuth 2.0 credentials for Google Sign-In.

---

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/amirarshad52/Library-Management-System-LMS.git
```

### 2. Open the Solution

Open the cloned project directory and launch:

```text
LMS.slnx
```

using Visual Studio.

### 3. Configure the Database

Create a SQL Server database for the application.

Configure the database connection string using ASP.NET Core User Secrets during development.

Example:

```json
{
  "ConnectionStrings": {
    "LMSConnection": "YOUR_SQL_SERVER_CONNECTION_STRING"
  }
}
```

### 4. Configure Google Authentication

Create Google OAuth 2.0 credentials in Google Cloud Console.

Configure the following settings using User Secrets:

```json
{
  "Authentication": {
    "Google": {
      "ClientId": "YOUR_GOOGLE_CLIENT_ID",
      "ClientSecret": "YOUR_GOOGLE_CLIENT_SECRET"
    }
  }
}
```

Configure the authorized redirect URI according to the application's Google authentication callback configuration.

### 5. Configure Email Settings

If email notifications are enabled, configure SMTP settings and credentials securely.

Example:

```json
{
  "Email": {
    "SmtpServer": "smtp.gmail.com",
    "Port": 587,
    "Username": "YOUR_EMAIL_ADDRESS",
    "FromEmail": "YOUR_EMAIL_ADDRESS",
    "AppPassword": "YOUR_GMAIL_APP_PASSWORD"
  }
}
```

### 6. Restore and Build

Visual Studio can restore NuGet dependencies automatically.

Alternatively, run:

```bash
dotnet restore
dotnet build
```

### 7. Run the Application

Set `LMS` as the startup project and run it using Visual Studio.

---

## 🔒 Security and Configuration

Sensitive information must never be committed to the public repository.

This project uses ASP.NET Core User Secrets for local development configuration.

Examples of sensitive information include:

- Google OAuth Client Secret.
- Email application passwords.
- Database connection credentials.
- Other private configuration values.

The repository contains the application source code and non-sensitive configuration templates.

**Important:** User Secrets are intended for development. Production deployments should use environment variables or the hosting provider's secure configuration settings.

---

## 📁 Static Assets

The application uses the following static asset organization:

```text
wwwroot/
│
└── Image/
    ├── Logo/
    ├── Home/
    └── BookCover/
```

- `Logo` – Application logo.
- `Home` – Homepage images and carousel assets.
- `BookCover` – Book cover images.

---

## 🌐 Deployment

The application is designed for ASP.NET Core hosting environments that support .NET 10.

Deployment requires:

- A compatible .NET 10 hosting environment.
- SQL Server database connectivity.
- Production authentication configuration.
- Secure SMTP configuration where required.
- Correct Google OAuth production callback URLs.

Production secrets should be configured through secure hosting environment settings, not committed to GitHub.

---

## 🎯 Project Goals

The main objectives of this project are:

- Digitize library management operations.
- Centralize management of multiple libraries.
- Improve book catalogue organization.
- Maintain accurate physical copy records.
- Simplify book issue and return workflows.
- Provide secure role-based access.
- Improve monitoring and reporting.
- Maintain a scalable and maintainable application architecture.

---

## 📌 Project Status

**Development Status:** Active Development

The application is being developed with a focus on modular architecture, secure authentication, multi-library operations, and efficient library management workflows.

---

## 👨‍💻 Author

**Amir Arshad**

GitHub: [@amirarshad52](https://github.com/amirarshad52)

LinkedIn: [Amir Arshad](https://www.linkedin.com/in/aamir-arshad-40531725a/)

---

## 📄 License

No open-source license has currently been assigned to this project.

Unless a license is added, all rights are reserved by the copyright owner.
