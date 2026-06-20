using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;
using ProductOrderManagement.Models;

namespace ProductOrderManagement
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Initialize database
            try
            {
                Database.SetInitializer<ProductOrderDBEntities>(new SmartWatchDbInitializer());
                using (var db = new ProductOrderDBEntities())
                {
                    db.Database.Initialize(true);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("DB Init Error: " + ex.Message);
            }

            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
    }

    // Inline Database Initializer
    public class SmartWatchDbInitializer : DropCreateDatabaseIfModelChanges<ProductOrderDBEntities>
    {
        protected override void Seed(ProductOrderDBEntities context)
        {
            base.Seed(context);
            
            try
            {
                // Product Categories
                var categories = new List<ProductCategory>
                {
                    new ProductCategory { CategoryName = "Sports Smartwatch", CategoryDescription = "Fitness and sports tracking smartwatches" },
                    new ProductCategory { CategoryName = "Luxury Smartwatch", CategoryDescription = "Premium design luxury smartwatches" },
                    new ProductCategory { CategoryName = "Kids Smartwatch", CategoryDescription = "Smartwatches specially designed for kids" },
                    new ProductCategory { CategoryName = "Health Monitoring", CategoryDescription = "Health monitoring smartwatches" },
                    new ProductCategory { CategoryName = "Accessories", CategoryDescription = "Smartwatch straps and accessories" }
                };
                foreach (var cat in categories) context.ProductCategories.Add(cat);
                context.SaveChanges();

                // Products
                var products = new List<Product>
                {
                    new Product { ProductName = "FitPro X1", Unit = "Pcs", UnitPrice = 5500.00m, AvailableQuantity = 50, IsActive = true, ProductCategoryId = 1 },
                    new Product { ProductName = "Runner Watch Pro", Unit = "Pcs", UnitPrice = 7200.00m, AvailableQuantity = 40, IsActive = true, ProductCategoryId = 1 },
                    new Product { ProductName = "Elite Gold Watch", Unit = "Pcs", UnitPrice = 25000.00m, AvailableQuantity = 15, IsActive = true, ProductCategoryId = 2 },
                    new Product { ProductName = "Classic Steel Watch", Unit = "Pcs", UnitPrice = 18000.00m, AvailableQuantity = 20, IsActive = true, ProductCategoryId = 2 },
                    new Product { ProductName = "Kids Tracker Watch", Unit = "Pcs", UnitPrice = 4500.00m, AvailableQuantity = 60, IsActive = true, ProductCategoryId = 3 },
                    new Product { ProductName = "Junior Smart Watch", Unit = "Pcs", UnitPrice = 3800.00m, AvailableQuantity = 70, IsActive = true, ProductCategoryId = 3 },
                    new Product { ProductName = "Health Plus Watch", Unit = "Pcs", UnitPrice = 8500.00m, AvailableQuantity = 45, IsActive = true, ProductCategoryId = 4 },
                    new Product { ProductName = "HeartCare Smartwatch", Unit = "Pcs", UnitPrice = 9200.00m, AvailableQuantity = 35, IsActive = true, ProductCategoryId = 4 },
                    new Product { ProductName = "Silicone Strap", Unit = "Pcs", UnitPrice = 600.00m, AvailableQuantity = 200, IsActive = true, ProductCategoryId = 5 },
                    new Product { ProductName = "Leather Strap", Unit = "Pcs", UnitPrice = 1200.00m, AvailableQuantity = 150, IsActive = true, ProductCategoryId = 5 }
                };
                foreach (var prod in products) context.Products.Add(prod);
                context.SaveChanges();

                // Customers
                var customers = new List<Customer>
                {
                    new Customer { CustomerName = "Rahim Uddin", ContactNumber = "01710000001", ContactAddress = "Dhaka, Bangladesh" },
                    new Customer { CustomerName = "Karima Sultana", ContactNumber = "01710000002", ContactAddress = "Chittagong, Bangladesh" },
                    new Customer { CustomerName = "Hasan Mahmud", ContactNumber = "01710000003", ContactAddress = "Sylhet, Bangladesh" }
                };
                foreach (var cust in customers) context.Customers.Add(cust);
                context.SaveChanges();

                // Orders
                var c1 = context.Customers.FirstOrDefault(c => c.ContactNumber == "01710000001");
                var c2 = context.Customers.FirstOrDefault(c => c.ContactNumber == "01710000002");
                var p1 = context.Products.FirstOrDefault(p => p.ProductName == "FitPro X1");
                var p3 = context.Products.FirstOrDefault(p => p.ProductName == "Elite Gold Watch");
                var p9 = context.Products.FirstOrDefault(p => p.ProductName == "Silicone Strap");

                if (c1 != null && p1 != null && p9 != null)
                {
                    var o1 = new Order { CustomerId = c1.CustomerId, OrderDate = DateTime.Now.AddDays(-2), TotalAmount = 9100.00m };
                    context.Orders.Add(o1);
                    context.SaveChanges();

                    context.OrderDetails.Add(new OrderDetail { OrderId = o1.OrderId, ProductCategoryId = 1, ProductId = p1.ProductId, OrderQuantity = 1, OrderUnit = "Pcs", UnitPrice = 5500.00m, Amount = 5500.00m });
                    context.OrderDetails.Add(new OrderDetail { OrderId = o1.OrderId, ProductCategoryId = 5, ProductId = p9.ProductId, OrderQuantity = 6, OrderUnit = "Pcs", UnitPrice = 600.00m, Amount = 3600.00m });
                }

                if (c2 != null && p3 != null)
                {
                    var o2 = new Order { CustomerId = c2.CustomerId, OrderDate = DateTime.Now.AddDays(-1), TotalAmount = 25000.00m };
                    context.Orders.Add(o2);
                    context.SaveChanges();

                    context.OrderDetails.Add(new OrderDetail { OrderId = o2.OrderId, ProductCategoryId = 2, ProductId = p3.ProductId, OrderQuantity = 1, OrderUnit = "Pcs", UnitPrice = 25000.00m, Amount = 25000.00m });
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Seed Error: " + ex.Message);
            }
        }
    }
}
