# SAAD.DEV — Authentication System

A secure user authentication system built with **ASP.NET Core MVC and ASP.NET Core Identity**.

This project demonstrates how to implement essential account management and security features, including user registration, login, email confirmation, password management, and email-based password recovery.

The application focuses on understanding authentication workflows, Identity integration, and building a clean, maintainable ASP.NET Core application.

---

## Features

### Account Management
- User Registration
- User Login and Logout
- Remember Me functionality
- Change Password
- User Account Management

### Authentication & Security
- ASP.NET Core Identity integration
- Password hashing through Identity
- Email Confirmation
- Account Lockout after multiple failed login attempts
- Login protection for unconfirmed email accounts
- Anti-forgery token validation

### Password Management
- Forgot Password
- Password Reset using secure Identity tokens
- Password confirmation validation
- Identity password policy validation

### Email Services
- SMTP email integration
- Email confirmation messages
- Password reset emails

### User Interface
- Custom authentication pages
- Responsive login interface
- Consistent SAAD.DEV visual identity
- Bootstrap-based styling

---

## Tech Stack

| Technology | Purpose |
|---|---|
| C# | Programming Language |
| ASP.NET Core MVC | Web Application Framework |
| ASP.NET Core Identity | Authentication and User Management |
| Entity Framework Core | ORM |
| SQL Server / LocalDB | Database |
| Bootstrap 5 | UI Styling |
| HTML & CSS | Frontend |
| SMTP | Email Delivery |

---

## Project Structure

The application is organized around ASP.NET Core MVC conventions, with separate areas for controllers, models, views, services, and data access.

```text
Authentication/
│
├── Controllers/
│   └── AccountController.cs
│
├── Data/
│   └── AppDbContext.cs
│
├── Models/
│   └── ApplicationUser.cs
│
├── Services/
│   ├── IEmailService.cs
│   └── EmailService.cs
│
├── ViewModels/
│   ├── LoginViewModel.cs
│   ├── RegisterViewModel.cs
│   ├── ForgotPasswordViewModel.cs
│   └── ResetPasswordViewModel.cs
│
├── Views/
│   ├── Account/
│   └── Shared/
│       └── _Layout.cshtml
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
│
├── appsettings.json
├── Program.cs
└── README.md
```

*Adjust folder names in this example to match the actual project structure.*

---

## Getting Started

### Prerequisites

Make sure you have installed:

- .NET SDK compatible with the project
- Visual Studio
- SQL Server or SQL Server LocalDB
- A Gmail account with 2-Step Verification enabled, if using Gmail SMTP

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR_USERNAME/YOUR_REPOSITORY.git
```

### 2. Open the Project

Open the `.sln` file using Visual Studio.

### 3. Configure the Database

Update the connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=Authentication;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Use the SQL Server instance available on your machine.

### 4. Configure Email Settings

Add your SMTP configuration:

```json
{
  "EmailSettings": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": "587",
    "Email": "YOUR_EMAIL@gmail.com",
    "Password": "YOUR_GMAIL_APP_PASSWORD"
  }
}
```

**Important:** Never commit real email credentials, SMTP passwords, or other secrets to GitHub. Use User Secrets or environment variables for local development and deployment.

### 5. Apply Database Migrations

Open the Package Manager Console in Visual Studio and run:

```powershell
Update-Database
```

If the project does not have an existing migration, create one first:

```powershell
Add-Migration InitialCreate
Update-Database
```

### 6. Run the Application

Run the project from Visual Studio or use:

```bash
dotnet run
```

Open the local URL displayed in the application output.

---

## Authentication Workflow

### Registration

1. The user submits registration information.
2. ASP.NET Core Identity creates the account.
3. An email confirmation token is generated.
4. A confirmation link is sent through the email service.
5. The user confirms their email address.

### Login

1. The user enters their email and password.
2. Identity validates the credentials.
3. Unconfirmed accounts are prevented from signing in when email confirmation is required.
4. Failed login attempts are handled according to the configured lockout policy.

### Password Recovery

1. The user requests a password reset.
2. Identity generates a password reset token.
3. The application sends a reset link by email.
4. The user submits a new password.
5. Identity validates the token and updates the password securely.

---

## Security Notes

- Passwords are managed and hashed by ASP.NET Core Identity.
- Password reset and email confirmation use Identity-generated tokens.
- Account lockout helps protect against repeated failed login attempts.
- Anti-forgery validation is applied to sensitive form submissions.
- Email credentials should be stored outside source control.
- Production deployments should use HTTPS and properly configured persistent Data Protection keys.

---

## Future Improvements

- Two-Factor Authentication (2FA)
- Role-Based Authorization
- External Authentication Providers (Google, Microsoft)
- Automated Unit and Integration Tests
- Production deployment configuration
- Improved logging and monitoring

---

## Author

**Saad Abdelmaged Elfiky**

Systems & Computers Engineering Graduate

Backend Developer | ASP.NET Core & .NET

- GitHub: [github.com/soudyAbdElmagedElfiky](https://github.com/soudyAbdElmagedElfiky)

---

*Built as a practical project to explore ASP.NET Core Identity, authentication workflows, and secure account management.*