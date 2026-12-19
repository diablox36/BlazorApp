# BlazorApp

A simple Blazor web application using .NET 10, SQL Server LocalDB, and Entity Framework Core.

## Requirements

- .NET 10 SDK
- SQL Server LocalDB

## Run the application

1. Open a terminal in the project folder.
2. Configure SendGrid as described in [Email confirmation](#email-confirmation). If you do not configure it, email content is logged in the Visual Studio Output window instead.
3. Create the database. If you have not installed the Entity Framework tool, install it first:

   ```powershell
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   ```

4. Restore and run the app:

   ```powershell
   dotnet restore
   dotnet run
   ```

5. Open the HTTPS URL shown in the terminal.

## Email confirmation

New accounts need to confirm their email address before signing in. The app uses SendGrid to send confirmation emails.

To configure SendGrid, set `SendGridKey` in `appsettings.json`:

```json
{
  "SendGridKey": "YOUR_SENDGRID_API_KEY"
}
```

For local development, you can also store the key with .NET User Secrets instead of putting it in a file:

```powershell
dotnet user-secrets set "SendGridKey" "YOUR_SENDGRID_API_KEY"
```

If `SendGridKey` is not configured, emails are not sent; their recipient, subject, and content are logged in the Visual Studio Output window instead.

## Database commands

Install the Entity Framework tool:

```powershell
dotnet tool install --global dotnet-ef
```

Create or update the database:

```powershell
dotnet ef database update
```

Delete the database:

```powershell
dotnet ef database drop
```