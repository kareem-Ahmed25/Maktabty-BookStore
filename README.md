# Maktabty 📚

Maktabty is a full-featured online bookstore built with **ASP.NET Core MVC (.NET 10)**. Customers can browse books, add them to a cart and pay with Stripe, while admins manage products, orders, users and see sales on a dashboard.

🔗 **Live demo:** [http://maktabty.doasp.net/Customer]
> Payments run in **Stripe test mode**. No real money is charged. Use the test card `4242 4242 4242 4242` with any future expiry date and any CVC.

![Home page](<img width="1917" height="927" alt="Screenshot 2026-12-15 234308" src="https://github.com/user-attachments/assets/f4b4ac7f-0452-4a8b-9043-de7abd6632a0" /><img width="1917" height="927" alt="Screenshot 2026-12-15 234308" src="https://github.com/user-attachments/assets/108fda8a-ad1f-4829-946c-34ee698bc937" />
)

## Features

**Customers**
- Browse books by category and view book details
- Shopping cart with quantity updates and live totals (cart count in the navbar)
- Checkout with Stripe, order confirmation and email notifications
- My Orders page to track order status
- Register, login, logout and change password

**Admins**
- Dashboard with revenue and order charts
- Product management (create, edit, delete) with image upload and a rich-text description editor
- Order management: filter by status, edit details, update status and refund payments
- User management: lock or unlock accounts and change roles
- Category management

## Screenshots

| Home | Product details |
|---|---|
| ![Home](<img width="1917" height="927" alt="Screenshot 2026-12-15 234308" src="https://github.com/user-attachments/assets/3ca2c66d-466a-4ac9-a5c4-a32fbf89fe48" />) | ![Details](<img width="1917" height="923" alt="Screenshot 2026-12-15 234320" src="https://github.com/user-attachments/assets/242f8abe-b9ab-4a12-b9a1-8141eb045015" />) |

| Cart | Admin dashboard |
|---|---|
| ![Cart](<img width="1917" height="928" alt="Screenshot 2026-12-15 234336" src="https://github.com/user-attachments/assets/8d7cf813-5104-4714-ab33-44acc42b0958" />) | ![Dashboard](<img width="1917" height="928" alt="Screenshot 2026-12-15 234218" src="https://github.com/user-attachments/assets/cbdd0edc-29c4-4128-b0a4-9ed5773b75f4" />) |

## Tech stack

- **Backend:** ASP.NET Core MVC (.NET 10), C#, Entity Framework Core, SQL Server
- **Auth:** ASP.NET Core Identity with roles (Admin, Customer)
- **Frontend:** Razor views, Bootstrap, jQuery, DataTables, Chart.js, Quill, SweetAlert, Toastr
- **Integrations:** Stripe (payments and refunds), MailJet (email)
- **Hosting:** MonsterASP.NET

## Architecture

The solution is split into layers, so each project has one job:

```
Maktabty.sln
├── MaktabtyWeb          # MVC web app: Areas (Admin, Customer), controllers, views, view components
├── Maktabty.Business    # Services and their interfaces (cart, orders, payments, email...)
├── Maktabty.DataAccess  # DbContext, migrations, database initializer
├── Maktabty.Models      # Entities and view models
└── Maktabty.Utility     # Shared constants and settings (roles, order statuses...)
```

Request flow: **Controller → Service (interface, injected) → DbContext → SQL Server**.

Highlights:
- Areas separate the admin and customer sides, each with its own layout
- Services behind interfaces, registered with dependency injection
- Anti-forgery tokens, server-side validation and role-based authorization
- Prices and totals are calculated on the server
- A database initializer applies migrations and seeds the roles and an admin user on startup

## Getting started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB or Express is fine)
- Visual Studio 2026 (or the `dotnet` CLI)
- A free [Stripe](https://stripe.com) account (test mode) and a [MailJet](https://www.mailjet.com) account

### Setup

1. **Clone the repo**
   ```bash
   git clone https://github.com/kareem-Ahmed25/Maktabty-BookStore.git
   cd Maktabty-BookStore
   ```

2. **Add your secrets.** Right-click `MaktabtyWeb` > **Manage User Secrets** (or use `dotnet user-secrets`) and add:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=Maktabty;Trusted_Connection=True;TrustServerCertificate=True"
     },
     "Stripe": {
       "SecretKey": "sk_test_...",
       "PublishableKey": "pk_test_..."
     },
     "MailJet": {
       "ApiKey": "...",
       "SecretKey": "..."
     },
     "Admin": {
       "Email": "admin@example.com",
       "Password": "choose-a-strong-password"
     }
   }
   ```
   Use the same key names your `appsettings.json` and code expect.

3. **Create the database.** The app applies migrations and seeds the roles and the admin user on startup. To do it manually, run this in the Package Manager Console with **Default project** set to `Maktabty.DataAccess`:
   ```
   Update-Database
   ```

4. **Run the app** with `F5` in Visual Studio, or:
   ```bash
   dotnet run --project MaktabtyWeb
   ```

5. Log in with the admin account from your secrets to open the admin area.

## Deployment

Deployed to MonsterASP.NET with a hosted SQL Server database. The connection string, Stripe and MailJet keys and the admin credentials are set as app settings on the host, never committed to the repo.

## Roadmap

- Stripe webhooks for more reliable payment confirmation
- Cloud storage (for example Azure Blob Storage) for product images
- Automated tests and a CI pipeline with GitHub Actions
- Search, filtering and book reviews

## Author

**Kareem Ahmed**: [GitHub](https://github.com/kareem-Ahmed25)
