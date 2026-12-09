# DietTracker Web Forms starter

Target: ASP.NET Web Forms Web Application, .NET Framework 4.8, Visual Studio 2022.

## NuGet packages
Install these into your existing Web Forms project:
- Newtonsoft.Json (13.x)

The C# helper classes are placed in an `Infrastructure` folder (not the special ASP.NET `App_Code` folder) because this is intended for a Web Application project. The starter uses ADO.NET and a custom PBKDF2-SHA256 password hasher. It uses Forms Authentication cookies for the traditional Web Forms browser application; JWT is not needed for this architecture.

## Setup
1. Create/open your ASP.NET Web Forms **Web Application** targeting .NET Framework 4.8.
2. Install Newtonsoft.Json using NuGet.
3. Run `Database/DietTrackerDB.sql` in SQL Server Management Studio.
4. Copy the folders/files from this package into your project. If the project already has Web.config, merge the connectionStrings, appSettings, authentication, authorization, and httpCookies sections rather than replacing the whole file.
5. Update the SQL connection string in Web.config.
6. Get a USDA FoodData Central API key from https://api.data.gov/signup/ and put it in `USDA_API_KEY`.
7. Add all `.cs` files and `.aspx` pages to the Web Application project. After adding/copying each `.aspx` page in Visual Studio, right-click the page and choose **Convert to Web Application** (or otherwise regenerate its `.designer.cs` file) so server-control fields are generated. Set `Login.aspx` as the start page.
8. For local development, `requireSSL="false"` is used. Deploy only over HTTPS and change it to `true` in production.
9. Build the project. If Visual Studio asks, ensure the `.aspx` `Inherits` values match the code-behind namespaces/classes.

## Pages
- Register.aspx / Register.aspx.cs
- Login.aspx / Login.aspx.cs
- SearchFood.aspx / SearchFood.aspx.cs
- Dashboard.aspx / Dashboard.aspx.cs
- Logout.aspx / Logout.aspx.cs

## USDA behavior
Search is restricted to Foundation, SR Legacy, and Survey (FNDDS) data types. The app interprets the selected nutrient values as per-100g values. The UI labels them as per 100g. Verify the selected record's food description/preparation (raw vs cooked). API availability and returned nutrient completeness vary by record.

## Important production hardening
- Use HTTPS everywhere; set `requireSSL="true"`.
- Keep the USDA key in a protected configuration/secret store in production.
- Add rate limiting, account lockout, email verification, password reset, audit logging, and CSRF protection before public deployment.
- Use a least-privilege SQL login; do not deploy with a SQL sysadmin account.
- Add a unique index on normalized email (included in script).
- Do not trust a UserId posted by the browser. The app obtains it from the authenticated user's email.
- Nutrition values are stored as snapshots in FoodEntries so historical totals do not change if API data changes.

This is a starter implementation for learning, not a security audit or production certification.
