# CulinaCore

ASP.NET Core MVC restaurant operations application targeting .NET 10. The web UI uses Razor views and the MVC pattern; the same application exposes authenticated, versioned JSON APIs. MySQL stores application data between restarts.

## Requirements

- Visual Studio 2026 (18.0 or newer) with the ASP.NET and web development workload and the .NET 10 SDK
- MySQL Server 8.x running locally (MySQL Workbench is the database client; it does not run the database server)
- Optional: a Gemini API key for the assistant

## First run

1. Start the local MySQL Server service.
2. Open `CulinaCore.sln` in Visual Studio 2026.
3. In `CulinaCore/appsettings.json`, set the `CulinaCore` connection string to your MySQL username and password. The default expects a local `root` account with an empty password. The application creates the `culinacore` database and tables on first launch.
4. Optional assistant setup: right-click the `CulinaCore` project in Visual Studio, choose **Manage User Secrets**, and add:

   ```json
   {
     "Gemini": {
       "ApiKey": "YOUR_GEMINI_API_KEY",
       "Model": "gemini-3.5-flash-lite"
     }
   }
   ```

   Keep the key in User Secrets or an environment variable; do not commit it to source control. Without a key, the rest of the app works and the assistant shows a configuration message.

5. Select the `CulinaCore` run profile and press **F5**. NuGet packages restore on first build. Browse to `http://localhost:5178` if Visual Studio does not open it automatically.

On first launch the database is seeded once with five role accounts, 30 menu products (18 dishes, 5 drinks, 7 desserts), more than 70 ingredients, recipes, stock batches, and sample sales. Normal application restarts keep database records. Deleting the database and launching again creates a fresh demo dataset.

## Demo accounts

All accounts use the password `CulinaDemo!2026`.

| Role | Email |
|---|---|
| Administrator | `admin@culinacore.local` |
| Restaurant Manager | `manager@culinacore.local` |
| Inventory Manager | `inventory@culinacore.local` |
| Kitchen Staff | `kitchen@culinacore.local` |
| Cashier / Sales Clerk | `sales@culinacore.local` |

These are demonstration credentials. Change them before using the application with real restaurant records.

## Main workflows

- Menu catalogue shows recipe ingredients and an estimated food cost.
- Inventory tracks ingredient batches, expiry, par levels, adjustments, and a movement ledger.
- Sales validate available recipe stock and deduct ingredient quantities in a database transaction.
- Purchase orders move through pending, approved/rejected, and received states. Receiving records a new stock batch.
- Waste records reduce inventory and appear in the waste log.
- Recommendations flag below-par stock and batches expiring within five days.
- The assistant receives a limited summary of menu, inventory, and sales data. It cannot change business records.
- Five seeded roles control access to approvals and editing actions.

## API groups

All endpoints require an authenticated session cookie. Sign in through the web interface before exploring them in a browser or HTTP client.

- `GET /api/v1/menu-items?q=&category=&page=1&pageSize=25`
- `GET /api/v1/menu-items/{id}`
- `GET /api/v1/inventory?q=&status=low`
- `GET /api/v1/inventory/alerts`
- `POST /api/v1/inventory/adjustments` (privileged roles)
- `POST /api/v1/sales` (manager or sales clerk)
- `GET /api/v1/reports/sales?from=2026-12-01&to=2026-12-14`
- `GET /api/v1/recommendations`
- `POST /api/v1/assistant/messages`

Example adjustment JSON: `{"ingredientId":1,"quantityChange":2.5,"note":"Count correction"}`. Example sale JSON: `{"menuItemId":1,"quantity":2,"servicePeriod":"Dinner"}`.

## Important scope notes

This is a complete runnable academic demonstration of core menu, inventory, purchasing, sales, reporting, access control, APIs, and AI explanation flows. It does not yet include POS integration, multi-branch management, CSV import, barcode scanning, advanced demand forecasting, or production-grade account recovery. Reorder suggestions currently top up to the configured par level. Recipe quantities and costs are seeded examples and should be reviewed before operational use. The initial database schema is created with EF Core `EnsureCreated`; for later schema changes during development, reset the demo database or add EF Core migrations before retaining important data.

