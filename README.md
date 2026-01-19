
# SujalIntro (.NET 10, Windows Azure App Service)

This is a minimal ASP.NET Core app that introduces **Sujal Panchal** with a styled page.

## Local run
```bash
dotnet restore
dotnet run
```
Open http://localhost:5000 (or the URL shown in the console).

## Deploy to **Azure App Service (Windows)**
1. Publish locally:
   ```bash
   dotnet publish -c Release -o publish
   ```
2. Zip the **contents** of the `publish/` folder (include `web.config`).
3. Upload the zip to your Web App via **Deployment Center → Zip Deploy** or with Azure CLI:
   ```bash
   az webapp deployment source config-zip -g <RESOURCE_GROUP> -n <APP_NAME> --src sujalintro.zip
   ```

> Note: Ensure your App Service has the **.NET runtime** that matches `net10.0`. If it's not yet available, change `<TargetFramework>` in `SujalIntro.csproj` to `net9.0` or `net8.0` and republish.
