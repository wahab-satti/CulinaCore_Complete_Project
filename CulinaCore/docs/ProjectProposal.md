# CulinaCore
## Restaurant Operations and Intelligence Platform

**Project proposal**  
**Prepared by:** Zara Sumbal (09-131242-100) and Raja Abdul Wahab Satti (09-131242-098)  
**Course:** Visual Programming  
**Proposal date:** 28 September 2026

---

## Executive summary

CulinaCore is a responsive web application for managing day-to-day restaurant operations and turning operational records into practical decisions. It brings menu and recipe management, ingredient inventory, batch and expiry tracking, purchasing, supplier records, sales, waste, promotions, reporting, and staff access controls into one system.

The project will use an ASP.NET Core Web API built in C#, a React web interface, and MySQL managed with MySQL Workbench. The application will persist its data in MySQL so that recorded work remains available after browser, application, or computer restarts. Three or more documented APIs will connect the interface and backend and support internal communication between modules. A Gemini-powered assistant will answer questions using relevant CulinaCore data and explain recommendations. Core calculations will remain in application code, so the system can continue operating when the AI service or internet is unavailable.

The initial demonstration will use a Pakistani restaurant dataset with at least 18 dishes, 5 drinks, 7 desserts, 70 distinct ingredients, recipe quantities, suppliers, stock batches, and realistic sample sales and purchase history. The interface will use a restrained, minimalist visual style with responsive layouts, clear status colors, charts, filters, and practical action flows.

## 1. Problem and opportunity

Independent restaurants often manage recipes, stock, purchasing, expiry dates, supplier prices, and sales in separate records. Staff may discover a shortage during service, overlook a batch nearing expiry, or discount a dish without checking its food cost. Managers need a reliable view of what is on hand, what is committed to recipes, what may expire, and what should be purchased next.

CulinaCore connects these records. It helps staff maintain accurate operations and helps managers act on clear signals such as low stock, upcoming expiry, unusual waste, changing sales, and margin pressure. Recommendations will show the inputs and reasoning behind them; managers retain control over purchases, promotions, and operational decisions.

## 2. Aim and measurable objectives

The aim is to design and implement a database-backed restaurant operations and decision-support web application that is usable across desktop, tablet, and mobile screens.

The project will:

1. Provide authenticated access with role-based permissions for at least five staff roles.
2. Maintain a searchable menu containing at least 30 sellable products across dishes, drinks, and desserts.
3. Store at least 70 distinct ingredients and link them to recipes with units and quantities.
4. Track stock by ingredient, location, batch, supplier, quantity, cost, and expiry date.
5. Record sales, purchases, stock movements, waste, and adjustments with timestamps and responsible users.
6. Calculate recipe cost, gross margin, reorder needs, expiry risk, and basic demand estimates from recorded data.
7. Provide at least three versioned REST APIs with validation, authorization, and consistent error responses.
8. Offer a Gemini-powered assistant that can explain system data and recommendations while respecting user permissions.
9. Seed a reproducible demonstration dataset and provide a documented setup process for restoring the application after a restart.
10. Deliver a responsive interface with at least 30 meaningful interactive features.

## 3. Scope and operating workflow

CulinaCore will support a single restaurant location in its initial release. It will cover the following connected workflow:

**Menu and recipes → sales and consumption → stock and expiry → purchasing and receiving → cost and margin → recommendations and reporting.**

A sale can reduce estimated ingredient stock using recipe quantities. Receiving a purchase creates or increases ingredient batches. Every stock change is recorded in a movement ledger. The system flags when actual stock is low, when an expiry date is approaching, or when recorded usage differs from expected usage. Staff can review and confirm adjustments instead of the application silently changing inventory.

The first release is an operational management and decision-support system. It will not claim to replace a POS terminal, accounting system, food-safety inspection, or human approval of purchases and promotions. Sales can be entered directly or imported from a prepared CSV format; live POS integration is a future extension.

## 4. Interactive feature set

The initial release will include the following **36 interactive features**:

### Dashboard and navigation

1. **Role-aware dashboard:** Show relevant tasks and metrics based on the signed-in role.
2. **Date-range controls:** Change reporting periods and compare them with the previous period.
3. **Sales trend charts:** Filter sales by date, product, category, and service period.
4. **Inventory health summary:** See total tracked ingredients grouped by healthy, low, near-expiry, and critical status.
5. **Action centre:** Review shortages, pending approvals, expiring batches, and failed imports in one queue.
6. **Global search:** Find dishes, ingredients, suppliers, purchase orders, and sales records.

### Menu and recipe management

7. **Menu catalogue:** Browse, filter, sort, and search dishes, drinks, and desserts.
8. **Product detail view:** Inspect price, category, availability, recipe, cost, margin, and sales.
9. **Recipe builder:** Add ingredients, quantities, units, preparation notes, and yield.
10. **Recipe scaling:** Recalculate quantities for a selected number of servings.
11. **Cost and margin calculator:** Update estimated recipe cost and gross margin when ingredient costs change.
12. **Availability control:** Mark a menu item available, temporarily unavailable, or retired.
13. **Menu price history:** Record price changes with dates and authorized users.

### Inventory and procurement

14. **Ingredient catalogue:** Search and maintain units, categories, minimum stock, storage notes, and preferred suppliers.
15. **Batch-level stock tracking:** View quantities and expiry dates for separate received batches.
16. **Visual inventory status:** Filter ingredient cards by stock level and expiry risk.
17. **Stock movement ledger:** Review receipts, usage, wastage, transfers, and corrections.
18. **Stock count workflow:** Enter counted quantities, compare expected stock, and submit variance for approval.
19. **Expiry alerts:** Configure warning windows and inspect batches nearing expiry.
20. **Supplier directory:** Maintain supplier contacts, lead times, notes, and supplied ingredients.
21. **Purchase order creation:** Build an order from selected ingredients and quantities.
22. **Purchase approval:** Submit, approve, reject, or revise orders according to role permissions.
23. **Receiving workflow:** Record delivered quantities, purchase costs, batch expiry, and discrepancies.
24. **Reorder suggestions:** Calculate suggested order quantities from par levels, on-hand stock, committed recipe use, and expected demand.

### Sales, waste, and promotions

25. **Sales entry:** Record a sale by product, quantity, date, and service period.
26. **CSV sales import:** Preview, validate, and report row-level import errors before committing data.
27. **Sales history filters:** Explore product, category, weekday, and service-period patterns.
28. **Waste recording:** Record ingredient or prepared-product waste, quantity, reason, date, and user.
29. **Waste analysis:** Compare waste by ingredient, reason, and time period.
30. **Promotion planner:** Draft a discount with start/end times, eligible products, and a manager approval step.
31. **Promotion impact view:** Compare sales and margin before and during a recorded promotion.

### Insights and assistance

32. **Expiry utilization suggestions:** Identify recipes that use at-risk ingredients and show quantities and constraints.
33. **Demand estimates:** Calculate transparent short-term estimates from historical sales and weekday patterns when sufficient records exist.
34. **Recommendation explanations:** Show the underlying stock, sales, recipe, threshold, and date inputs behind each suggestion.
35. **Gemini chat assistant:** Ask questions about authorized restaurant records and receive sourced, contextual explanations.
36. **Audit and activity history:** Review sensitive edits, approvals, sign-ins, imports, and stock adjustments.

## 5. Roles and access control

The system will enforce permissions on the server for every protected action. Hiding a button in the interface will not count as authorization.

| Role | Typical access |
|---|---|
| **Administrator** | Manage users, role assignments, restaurant settings, reference data, integrations, and audit records. Full system configuration access. |
| **Restaurant Manager** | View operational and financial dashboards; approve purchases and promotions; manage menu prices; authorize stock adjustments and review reports. |
| **Inventory Manager** | Maintain ingredients and suppliers; count, receive, and adjust stock; prepare purchase orders; review batches and expiry. Approval limits can be configured. |
| **Kitchen Staff** | View recipes and stock availability; record preparation, ingredient use, and waste; cannot change costs, users, or approve purchases. |
| **Cashier / Sales Clerk** | Enter or import sales and view the sellable menu; cannot access supplier costs, user administration, or approval actions. |

Permissions will be granular and can be assigned through role-policy mappings. Sensitive operations will require an authenticated user and will be written to the audit log.

## 6. Seed data and demonstration content

The database seed will be repeatable and suitable for a clean demonstration. It will avoid duplicate records when run more than once and will clearly mark sample transactions as demo data.

### Menu seed targets

At least **30 menu products** will be supplied, grouped as follows:

- **18 Pakistani dishes:** Chicken Karahi, Mutton Karahi, Chicken Biryani, Beef Biryani, Chicken Pulao, Nihari, Haleem, Chicken Handi, Mutton Korma, Seekh Kebab, Chapli Kebab, Chicken Tikka, Malai Boti, Daal Makhani, Chana Masala, Aloo Palak, Beef Chapli Burger, and Chicken Zinger Burger.
- **5 drinks:** Sweet Lassi, Salted Lassi, Mint Lemonade, Mango Shake, and Masala Chai.
- **7 desserts:** Gulab Jamun, Kheer, Shahi Tukray, Gajar Halwa, Ras Malai, Zarda, and Kulfi.

Product records will include SKU, display name, category, description, selling price, active status, preparation time, and recipe link. Names and recipes are demonstration content and may be adjusted for the selected restaurant.

### Ingredient seed targets

At least **70 distinct ingredients** will be seeded, each with a stable ingredient ID, stock unit, category, minimum stock level, reorder lead time, and optional preferred supplier. Sample categories include meat and poultry, rice and grains, dairy, produce, herbs and spices, bakery, oils, pantry goods, and packaging. Recipe lines will use consistent units and conversion rules so stock calculations do not mix incompatible measures. Where a conversion is not supported, the system will require an explicit conversion instead of guessing.

### Operational demo records

The seeded environment will include suppliers, ingredient batches with different expiry dates, purchase orders in different states, stock movements, sample sales across several weeks, a few waste records, and example recommendations. Seed data will be labelled as sample data and kept separate from production records.

## 7. Recommendations and AI behavior

### Deterministic application calculations

The backend will calculate operational figures using explicit rules:

- **Available stock:** on-hand quantity minus committed or reserved quantity where applicable.
- **Reorder suggestion:** target stock for the planning window minus available stock, adjusted for lead time and incoming orders; never below zero.
- **Recipe cost:** sum of each recipe quantity multiplied by the current ingredient unit cost, using validated unit conversions.
- **Gross margin estimate:** selling price less estimated recipe cost; packaging, tax, labour, and overhead are excluded unless configured and supplied.
- **Expiry risk:** batch quantity and days until expiry compared with configurable alert windows.
- **Demand estimate:** a baseline derived from recent sales and weekday history, with the sample count and limitations shown to the user.
- **Promotion candidate:** eligible products that use an at-risk ingredient, with current recipe cost and estimated margin displayed for review.

The application will label estimates and identify missing or insufficient data. It will not present a small sample as a reliable forecast. Recommendations will remain suggestions and require a human decision where purchasing, pricing, or discounts are involved.

### Gemini assistant

The assistant will answer questions such as “Which batches need attention this week?”, “Why is more basmati rice suggested?”, and “Which dishes use the chicken batch expiring soon?” The backend will retrieve only the records required to answer an authorized request and provide that context to the Gemini API. The model will explain the supplied records; it will not be treated as the source of truth for stock, costs, or approvals.

The assistant will not execute purchases, change prices, edit inventory, or approve actions. If a question requires unavailable data, it will say so. The UI will show when an answer was generated, and the system will handle timeouts, service errors, rate limits, and malformed responses. API credentials will be stored in server-side environment configuration, never in React code or committed source files. The system will minimize data sent to the provider and avoid sending credentials or unnecessary personal information.

## 8. Technical architecture

| Layer | Proposed technology and responsibility |
|---|---|
| Web client | React with responsive HTML and CSS; forms, accessible controls, charts, dashboards, and API calls. |
| Application API | ASP.NET Core Web API in C#; authentication, authorization, validation, business rules, reporting, and integrations. |
| Data access | Entity Framework Core with a MySQL provider; migrations, parameterized access, and transaction handling. |
| Database | MySQL; durable relational storage for users, menu, recipes, ingredients, batches, sales, purchasing, and audit history. |
| AI integration | Server-side Gemini API client behind an application service with timeout, rate, and error handling. |
| Development environment | Visual Studio 2026 for the C# application and solution; MySQL Workbench for schema inspection and database administration. |
| API exploration | Postman or an equivalent HTTP client for endpoint examples and manual verification. |

### Internal communication APIs

The browser will communicate with the C# service over HTTPS using JSON REST endpoints. At least the following three API groups will be implemented, with additional endpoints as required by the features:

| API group | Example endpoints | Purpose |
|---|---|---|
| **Menu and recipe API** | `GET /api/v1/menu-items`, `GET /api/v1/menu-items/{id}`, `POST /api/v1/menu-items`, `PUT /api/v1/recipes/{id}` | Search menu items, view recipes, and manage menu and recipe data according to role. |
| **Inventory and purchasing API** | `GET /api/v1/inventory`, `GET /api/v1/inventory/alerts`, `POST /api/v1/purchase-orders`, `POST /api/v1/receipts` | Read stock status, create purchase orders, receive deliveries, and record stock movements. |
| **Sales and insights API** | `POST /api/v1/sales`, `GET /api/v1/reports/sales`, `GET /api/v1/recommendations` | Record sales, retrieve reports, and return explainable recommendations. |
| **Assistant API** | `POST /api/v1/assistant/messages` | Submit a user question with authorized context and return an AI-generated explanation. |
| **Identity and administration API** | `POST /api/v1/auth/login`, `GET /api/v1/users/me`, `POST /api/v1/users` | Authenticate users and administer accounts subject to authorization. |

Endpoints will use appropriate HTTP methods and status codes, request validation, pagination for list results, consistent error bodies, and API versioning. Create and approval operations will avoid duplicate submission where practical and use database transactions for related writes.

## 9. Data model overview

Core entities will include:

- **User, Role, Permission, UserRole:** identity and server-enforced access.
- **MenuItem, Category, Recipe, RecipeIngredient:** sellable products and quantities required per recipe yield.
- **Ingredient, Unit, UnitConversion:** stock identity, base unit, and supported conversions.
- **Supplier, SupplierIngredient:** supplier details, lead times, and known ingredient relationships.
- **InventoryBatch, StockMovement, StockCount:** received batches, expiry dates, auditable changes, and count variances.
- **PurchaseOrder, PurchaseOrderLine, GoodsReceipt:** order lifecycle, expected quantities, received quantities, and costs.
- **Sale, SaleLine, Promotion:** sales activity and approved offers.
- **WasteRecord, Recommendation, AuditEvent:** operational losses, system suggestions, and user activity history.

Each record will have a primary identifier, creation and update timestamps, and relevant user attribution. SKUs will be unique for menu products; ingredient IDs will remain stable even if names change. Foreign keys, indexes, required fields, and deletion rules will protect data integrity. Operational records such as purchases and stock movements will be retained as history rather than erased through cascading deletes.

## 10. Security, reliability, and persistence

- Store passwords using a modern, salted password-hashing implementation; never save plaintext passwords.
- Enforce role permissions in API endpoints and validate all incoming values on the server.
- Use parameterized database operations through the data-access layer.
- Keep secrets and provider keys outside source control and outside the client application.
- Use transactions for sales-to-stock, receipt-to-stock, and approval workflows where records must stay consistent.
- Record significant stock, price, access, and approval changes in an audit trail.
- Use database migrations and a documented initialization/seed command to recreate the schema and demo records.
- Run MySQL as a persistent database service with data stored on disk; restarting the application or computer does not clear records. Backups and restore instructions will be documented.
- Provide useful loading, empty, validation, permission, offline, and service-error states in the web interface.
- Protect the assistant endpoint against excessive requests and return a clear fallback message when Gemini cannot be reached.

## 11. Interface principles

The interface will use a minimalist visual system with a consistent navigation rail, page titles, restrained color, readable tables, and clear action buttons. Users will be able to switch between summary cards and detailed records where appropriate. Status will be communicated with text and icon as well as color. Forms will validate inline, preserve user input after recoverable errors, and support keyboard navigation. Tables and dashboards will adapt to smaller screens without horizontal page overflow; dense data may use a focused scrollable table region on mobile.

## 12. Delivery plan

| Phase | Deliverables |
|---|---|
| **1. Foundation** | Confirm scope; create solution and React client; configure MySQL connection; establish migrations, seed process, repository structure, and responsive design foundation. |
| **2. Accounts and core data** | Implement authentication and five roles; create menu, recipe, ingredient, supplier, and unit records; add seeded products and ingredients. |
| **3. Inventory and purchasing** | Implement batches, expiry alerts, movement ledger, stock counts, purchase orders, approvals, and receiving workflow. |
| **4. Sales and reporting** | Add sales entry/import, recipe-based consumption, dashboard summaries, waste tracking, cost and margin calculations, and reports. |
| **5. Recommendations and assistant** | Add transparent reorder and expiry suggestions; connect the Gemini assistant through the server; add failure and usage handling. |
| **6. Stabilization and presentation** | Review all role flows, validation, responsive layouts, seed repeatability, database persistence, API examples, setup documentation, and demonstration scenarios. |

The project should be demonstrated in increments, with each phase producing a working application that builds on the persistent database and API foundation.

## 13. Acceptance criteria

The project will be considered complete for its planned demonstration when:

1. A user can sign in and see only actions permitted by their assigned role.
2. The menu contains at least 18 dishes, 5 drinks, and 7 desserts, each with a unique SKU and category.
3. At least 70 distinct ingredients exist, and recipes link menu items to measured ingredient quantities.
4. Receiving a purchase creates traceable stock and batch records; a sale or approved adjustment creates traceable stock movements.
5. Inventory screens identify low and near-expiry batches from configurable thresholds.
6. The interface can create and review purchases, stock counts, waste records, and promotions according to permissions.
7. The system can show recipe cost and explain the inputs used in a reorder or expiry suggestion.
8. At least three documented API groups work with validated requests and appropriate response codes.
9. The assistant can answer questions from authorized context and reports unavailable information or provider errors without corrupting business data.
10. Restarting the web application and computer does not erase committed database records; documented backup and restore steps are available.
11. The principal screens work on desktop and mobile viewport sizes and provide clear validation and error feedback.
12. Demo data can be initialized consistently without duplicating products or ingredients on repeat runs.

## 14. Risks and mitigations

| Risk | Mitigation |
|---|---|
| Historical sales are limited | Seed clearly labelled sample history; show the number of observations; present simple estimates rather than unsupported certainty. |
| Incorrect recipe units distort stock and cost | Define base units and explicit conversions; validate recipe units; show conversion assumptions. |
| Inventory records diverge from physical stock | Provide scheduled counts, variance review, movement history, and authorized correction flows. |
| AI responses may be incomplete or unavailable | Keep calculations in C#; constrain assistant context; show service status and handle failures cleanly. |
| Feature scope becomes too large | Build in phases; prioritize the complete inventory-to-purchasing workflow before optional reporting refinements. |
| Credentials or business data are exposed | Keep keys server-side, enforce API permissions, minimize provider context, and avoid committing secrets. |
| Computer restart interrupts the application | Persist business records in MySQL on disk; document service startup and database backup/restore. |

## 15. Future development

After the initial release, CulinaCore could support multiple branches, POS connectors, supplier price comparisons, barcode scanning, purchase order exports, customer ordering, configurable tax and service charges, advanced forecasting, notifications, and mobile-focused workflows. These extensions will build on the same role, API, and data foundations without being required for the first project demonstration.

## 16. Expected outcome

The expected outcome is a functional, responsive restaurant operations platform that supports staff workflows and gives managers understandable, data-based recommendations. CulinaCore will demonstrate web development, C# application design, event-driven interactions, relational database design, CRUD operations, REST API communication, validation, authentication, algorithms, and third-party AI integration in one coherent product.

Its central operating loop will be:

**Record sales and stock → detect operational risks → review explainable recommendations → approve actions → measure results.**

CulinaCore is designed to be a credible project prototype with a clear path toward a broader restaurant product. Its recommendations assist staff; the restaurant remains in control of operational decisions.
