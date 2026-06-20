# 📦 SmartWatch Store - Product & Order Management System

A robust, full-featured **ASP.NET MVC 5** web application designed for a SmartWatch retail store. This application manages **Products**, **Product Categories**, **Customers**, and processes customer orders using a dynamic **Master-Detail** entry form. 

---

## 🚀 Key Features

* **Dynamic Master-Detail Ordering:** Allows adding, updating, and removing multiple order items dynamically on a single screen without page refreshes, powered by jQuery.
* **Automatic Customer Management:** Automatically detects existing customers based on their contact number to update their profiles, or registers them as new customers upon order placement.
* **Real-time Stock Validation:** Validates product stock availability (`AvailableQuantity`) in real-time before completing orders, preventing overselling.
* **Automated Stock Restoration:** Modifying or deleting an order automatically restores/adjusts product stock levels in the database.
* **Transactional Integrity:** Utilizes `TransactionScope` to ensure that either all database changes (orders, details, stock updates) succeed together, or roll back safely in case of failure.
* **Product CRUD with Image Upload:** Supports adding products with image uploads (saved physically in `~/Images` directory), automatically clean up old images when a product image is updated or deleted.
* **AJAX Status Toggle:** Admins can toggle product availability (`IsActive` status) instantly via AJAX.

---

## 🛠️ Tech Stack & Libraries

* **Backend Framework:** ASP.NET MVC 5 (C#) on .NET Framework 4.8
* **Database & ORM:** Entity Framework 6 (EDMX Database First Approach)
* **Database Engine:** SQL Server LocalDB (`(localdb)\MSSQLLocalDB`)
* **Styling & UI:** Bootstrap 4 & Vanilla CSS
* **Client Scripts & Validation:** jQuery, jQuery Validation & Unobtrusive Validation
* **JSON Handler:** Newtonsoft.Json (handles deserialization of order items from client to server)

---

## 🗄️ Database Design (Schema)

The database, **SmartWatchMvcDB**, consists of five tables with normalized relations:
1. `ProductCategory` - Manages smartwatch categories (e.g., Sports, Luxury, Health, Kids, Accessories).
2. `Product` - Holds details of smartwatches, prices, stock quantities, status, and images.
3. `Customer` - Records customer name, phone number, and address.
4. `Order` - Holds master order records including date and total amounts.
5. `OrderDetail` - Relates order items back to the parent order, tracking quantity, unit, price, and calculated amount.

---

## ⚙️ How to Setup & Run

No database scripts are required! The application uses an Entity Framework Initializer to create the database and seed it automatically on the first run.

### Prerequisites
* **Visual Studio** (2019 or later recommended)
* **.NET Framework 4.8 targeting pack**
* **SQL Server LocalDB** (installed by default with Visual Studio)

### Step-by-Step Installation
1. **Clone the Repository:**
   ```bash
   git clone https://github.com/YOUR_USERNAME/YOUR_REPOSITORY_NAME.git
