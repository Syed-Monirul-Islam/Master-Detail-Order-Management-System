# Product Order Management System - ASP.NET MVC
## Project Overview
This repository contains a robust web-based Order Management System developed using **ASP.NET MVC 5** and **Entity Framework 6 (Database First approach)**. The application is designed to handle complex relational data, specifically focusing on seamless **Master-Details CRUD operations** for managing customers, products, categories, and multiple order items within a single transaction.
## Project Architecture
The project follows a strict MVC pattern with a clear separation of concerns, utilizing Data Transfer Objects (ViewModels) to pass data safely between the controllers and views.
*(Optional: If you want, you can take a screenshot of your Visual Studio Solution Explorer, name it "solution_explorer.png", put it in the Screenshots folder, and uncomment/use the line below)*
<!-- ![Solution Explorer](Screenshots/solution_explorer.png) -->
## Order Management (Master-Details)
* **Order Details & Grid:** A complex form handling the 'Master' record (Customer Info) and allowing the dynamic addition of multiple 'Details' records (Products) using jQuery and AJAX before form submission.
  ![Place New Order](Screenshots/place_order.png)
* **Order History Dashboard:** A list dashboard displaying all previously placed orders, customer details, and total amounts, with options to edit or delete orders.
  ![Order History Dashboard](Screenshots/order_list.png)
* **Stock Validation & Transactions:** Real-time stock validation prevents placing orders that exceed the available quantity. The backend uses `TransactionScope` to ensure database rollback in case of any failures.
## Inventory & Product Management
* **Product Catalog & Category CRUD:** Manage products and product categories. Supports adding products with image uploads and category classification.
  ![Product Catalog Management](Screenshots/product_list.png)
* **AJAX Status Toggle:** Instant status activation/deactivation of products directly from the grid page without full page reloads.
---
## How to Setup & Run
No database scripts are required! The application uses an Entity Framework Initializer to create the database and seed it automatically on the first run.
### Prerequisites
* **Visual Studio** (2019 or later recommended)
* **.NET Framework 4.8 targeting pack**
* **SQL Server LocalDB** (installed by default with Visual Studio)
### Step-by-Step Setup
1. **Clone the Repository:**
   ```bash
   git clone https://github.com/YOUR_USERNAME/YOUR_REPOSITORY_NAME.git
Open the Project: Open the ProductOrderManagement.sln solution file in Visual Studio.
Restore NuGet Packages: Right-click the solution in Visual Studio and click Restore NuGet Packages.
Run the Application:
Press F5 or click IIS Express in Visual Studio.
On startup, Entity Framework will automatically create the database SmartWatchMvcDB inside your LocalDB instance and seed the initial data.