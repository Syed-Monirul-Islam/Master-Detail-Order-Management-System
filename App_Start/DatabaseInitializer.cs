using ProductOrderManagement.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ProductOrderManagement
{
    /// <summary>
    /// Database initializer for SmartWatchMvcDB
    /// This class ensures that the database is created and populated with initial data
    /// as per the SQLQuery1.sql file
    /// </summary>
    public class SmartWatchMvcDbInitializer : DropCreateDatabaseIfModelChanges<ProductOrderDBEntities>
    {
        protected override void Seed(ProductOrderDBEntities context)
        {
            base.Seed(context);
            
            try
            {
                SeedProductCategories(context);
                SeedProducts(context);
                SeedCustomers(context);
                SeedOrders(context);
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Seeding error: {ex.Message}");
            }
        }

        private void SeedProductCategories(ProductOrderDBEntities context)
        {
            var categories = new List<ProductCategory>
            {
                new ProductCategory { CategoryName = "Sports Smartwatch", CategoryDescription = "Fitness and sports tracking smartwatches" },
                new ProductCategory { CategoryName = "Luxury Smartwatch", CategoryDescription = "Premium design luxury smartwatches" },
                new ProductCategory { CategoryName = "Kids Smartwatch", CategoryDescription = "Smartwatches specially designed for kids" },
                new ProductCategory { CategoryName = "Health Monitoring", CategoryDescription = "Health monitoring smartwatches" },
                new ProductCategory { CategoryName = "Accessories", CategoryDescription = "Smartwatch straps and accessories" }
            };

            foreach (var category in categories)
            {
                context.ProductCategories.Add(category);
            }
        }

        private void SeedProducts(ProductOrderDBEntities context)
        {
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

            foreach (var product in products)
            {
                context.Products.Add(product);
            }
        }

        private void SeedCustomers(ProductOrderDBEntities context)
        {
            var customers = new List<Customer>
            {
                new Customer { CustomerName = "Rahim Uddin", ContactNumber = "01710000001", ContactAddress = "Dhaka, Bangladesh" },
                new Customer { CustomerName = "Karima Sultana", ContactNumber = "01710000002", ContactAddress = "Chittagong, Bangladesh" },
                new Customer { CustomerName = "Hasan Mahmud", ContactNumber = "01710000003", ContactAddress = "Sylhet, Bangladesh" }
            };

            foreach (var customer in customers)
            {
                context.Customers.Add(customer);
            }
        }

        private void SeedOrders(ProductOrderDBEntities context)
        {
            context.SaveChanges();
            
            var cust1 = context.Customers.FirstOrDefault(c => c.ContactNumber == "01710000001");
            var cust2 = context.Customers.FirstOrDefault(c => c.ContactNumber == "01710000002");
            var product1 = context.Products.FirstOrDefault(p => p.ProductName == "FitPro X1");
            var product3 = context.Products.FirstOrDefault(p => p.ProductName == "Elite Gold Watch");
            var product9 = context.Products.FirstOrDefault(p => p.ProductName == "Silicone Strap");

            if (cust1 != null && product1 != null && product9 != null)
            {
                var order1 = new Order
                {
                    CustomerId = cust1.CustomerId,
                    OrderDate = DateTime.Now.AddDays(-2),
                    TotalAmount = 9100.00m
                };
                context.Orders.Add(order1);
                context.SaveChanges();

                context.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order1.OrderId,
                    ProductCategoryId = 1,
                    ProductId = product1.ProductId,
                    OrderQuantity = 1,
                    OrderUnit = "Pcs",
                    UnitPrice = 5500.00m,
                    Amount = 5500.00m
                });

                context.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order1.OrderId,
                    ProductCategoryId = 5,
                    ProductId = product9.ProductId,
                    OrderQuantity = 6,
                    OrderUnit = "Pcs",
                    UnitPrice = 600.00m,
                    Amount = 3600.00m
                });
            }

            if (cust2 != null && product3 != null)
            {
                var order2 = new Order
                {
                    CustomerId = cust2.CustomerId,
                    OrderDate = DateTime.Now.AddDays(-1),
                    TotalAmount = 25000.00m
                };
                context.Orders.Add(order2);
                context.SaveChanges();

                context.OrderDetails.Add(new OrderDetail
                {
                    OrderId = order2.OrderId,
                    ProductCategoryId = 2,
                    ProductId = product3.ProductId,
                    OrderQuantity = 1,
                    OrderUnit = "Pcs",
                    UnitPrice = 25000.00m,
                    Amount = 25000.00m
                });
            }
        }
    }
}
