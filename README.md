# 📦 SmartWatch Store - Product & Order Management System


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
