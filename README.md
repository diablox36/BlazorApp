# BlazorApp

A simple Blazor web application using .NET 10, SQL Server LocalDB, and Entity Framework Core.

## Requirements

- .NET 10 SDK
- SQL Server LocalDB

## Run the application

1. Open a terminal in the project folder.
2. Restore and run the app:

   ```powershell
   dotnet restore
   dotnet run
   ```

3. Open the HTTPS URL shown in the terminal.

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

After registering, the confirmation link is written to the application output/logs. Open that link to confirm your email. A SendGrid key is required for the email-sending step and for the link to be logged. Don't commit a real API key to source control.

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