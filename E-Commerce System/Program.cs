        using E_Commerce_System;
        using E_Commerce_System.Models;
        using Microsoft.EntityFrameworkCore;
        using System.Net;

        internal class Program
        {
        static ECommerceContext context = new ECommerceContext();

        //1-
        static void RegisterUser(ECommerceContext context)
        {
        Console.WriteLine("\n= Register New User: =");

        Console.Write("Username: "); 
        string username = Console.ReadLine();

        Console.Write("Full Name: "); 
        string fullName = Console.ReadLine();

        Console.Write("Email: "); 
        string email = Console.ReadLine();

        Console.Write("Password: "); 
        string password = Console.ReadLine();

        Console.Write("Phone Number : "); 
        string phone = Console.ReadLine();

        User user = new User
        {
        Username = username,
        FullName = fullName,
        Email = email,
        PasswordHash = password,
        PhoneNumber = phone,
        Address = "", 
        RegistrationDate = DateTime.Now,
        IsActive = true
        };

        context.Users.Add(user);
        context.SaveChanges();

        Console.WriteLine($"User Registered Successfully.");
        Console.WriteLine($"Assigned User ID = {user.UserId}");
        }

        //2-
        static void AddProduct(ECommerceContext context)
        {
        Console.WriteLine("\n= Add New Product: =");
        Console.WriteLine("Available Categories:");
        var categories = context.Categories.ToList();
        foreach (var cat in categories)
        {
        Console.WriteLine($"ID: {cat.CategoryId} | Name: {cat.CategoryName}");
        }

        Console.Write("Enter Category ID: "); 
        int categoryId = int.Parse(Console.ReadLine());

        Console.Write("Product Name: "); 
        string productName = Console.ReadLine();

        Console.Write("Price: "); 
        decimal price = decimal.Parse(Console.ReadLine());

        Console.Write("Stock Quantity: "); 
        int stock = int.Parse(Console.ReadLine());

        Product product = new Product
        {
        ProductName = productName,
        Price = price,
        StockQuantity = stock,
        IsAvailable = true,
        CreatedAt = DateTime.Now,
        CategoryId = categoryId,
        Description = "",
        ImageUrl = ""
        };
        context.Products.Add(product);
        context.SaveChanges();

        Console.WriteLine($"Product '{product.ProductName}' Added Successfully with ID = {product.ProductId}");
        }

        //3-
        static void PlaceOrder(ECommerceContext context)
        {
        Console.WriteLine("\n= Place an Order =");

        Console.Write("Enter User ID: "); 
        int userId = int.Parse(Console.ReadLine());
        
        Order order = new Order
        {
        UserId = userId,
        OrderDate = DateTime.Now,
        Status = "Pending",
        TotalAmount = 0
        };
        context.Orders.Add(order);
        context.SaveChanges();

        decimal totalAmount = 0;
        bool addMoreItems = true;

        while (addMoreItems)
        {
        Console.Write("\nEnter Product ID: ");
        int productId = int.Parse(Console.ReadLine());

        Console.Write("Enter Quantity: "); 
        int quantity = int.Parse(Console.ReadLine());

        var product = context.Products.FirstOrDefault(p => p.ProductId == productId);
        if (product != null)
        {
        OrderProduct orderProduct = new OrderProduct
        {
        OrderId = order.OrderId,
        ProductId = productId,
        Quantity = quantity
        };
        context.OrderProducts.Add(orderProduct);
        totalAmount += product.Price * quantity;
        product.StockQuantity -= quantity;
        }
        Console.Write("Do you want to add another product? (yes/no): ");
        string response = Console.ReadLine().ToLower();
        if (response != "yes")
        {
        addMoreItems = false;
        }
        }
        order.TotalAmount = totalAmount;
        context.SaveChanges();
        Console.WriteLine($"\nOrder Placed Successfully with ID = {order.OrderId}");
        Console.WriteLine($"Total Order Amount = {order.TotalAmount}");
        }

        //4-
        static void WriteReview(ECommerceContext context)
        {
        Console.WriteLine("\n= Write a Product Review =");

        Console.WriteLine("Available Users:"); 
        var users = context.Users.ToList();
        
        foreach (var u in users)
        {
        Console.WriteLine($"ID: {u.UserId} | Name: {u.FullName}");
        }
        Console.WriteLine("\nAvailable Products:"); 
        var products = context.Products.ToList();

        foreach (var p in products)
        {
        Console.WriteLine($"ID: {p.ProductId} | Name: {p.ProductName}");
        }

        Console.Write("\nEnter User ID: "); 
        int userId = int.Parse(Console.ReadLine());

        Console.Write("Enter Product ID: "); 
        int productId = int.Parse(Console.ReadLine());

        Console.Write("Enter Rating (1-5): "); 
        int rating = int.Parse(Console.ReadLine());

        Console.Write("Enter Comment: "); 
        string comment = Console.ReadLine();
        
        Review review = new Review
        {
        UserId = userId,
        ProductId = productId,
        Rating = rating,
        Comment = comment,
        ReviewDate = DateTime.Now
        };
        context.Reviews.Add(review);
        context.SaveChanges();

        Console.WriteLine($"\nReview Submitted Successfully with ID = {review.ReviewId}");
        }

        //5-
        static void UpdateProductPriceAndAvailability(ECommerceContext context)
        {
        Console.WriteLine("\n= Update Product Price and Availability =");

        Console.Write("Enter Product ID to update: "); 
        int productId = int.Parse(Console.ReadLine());

        var product = context.Products.FirstOrDefault(p => p.ProductId == productId);
        if (product == null)
        {
        Console.WriteLine("Product not found!"); return;
        }

        Console.Write($"Enter New Price (Current: {product.Price}): "); 
        decimal newPrice = decimal.Parse(Console.ReadLine());

        Console.Write($"Is Available? (true/false) (Current: {product.IsAvailable}): "); 
        bool isAvailable = bool.Parse(Console.ReadLine());
        
        product.Price = newPrice;
        product.IsAvailable = isAvailable;

        context.SaveChanges();
        Console.WriteLine($"\nProduct ID {product.ProductId} updated successfully by the manager.");
        }

        //6-
        static void CancelOrder(ECommerceContext context)
        {
        Console.WriteLine("\n= Cancel an Order =");

        Console.Write("Enter Order ID to cancel: ");
        int orderId = int.Parse(Console.ReadLine());


        var order = context.Orders.FirstOrDefault(o => o.OrderId == orderId);

        if (order == null)
        {
        Console.WriteLine("Order not found!");
        return;
        }

        var orderItems = context.OrderProducts.Where(oi => oi.OrderId == orderId).ToList();

        foreach (var item in orderItems)
        {
        var product = context.Products.FirstOrDefault(p => p.ProductId == item.ProductId);
        if (product != null)
        {
        product.StockQuantity += item.Quantity;  
        }
        }

        order.Status = "Cancelled";
        context.SaveChanges();

        Console.WriteLine($"\nOrder ID {order.OrderId} has been Cancelled successfully, and stock is restored.");
        }

        //7-
        static void DeleteReview(ECommerceContext context)
        {
        Console.WriteLine("\n= Delete a Review =");

        Console.Write("Enter Review ID to delete: ");
        int reviewId = int.Parse(Console.ReadLine());

        var review = context.Reviews.FirstOrDefault(r => r.ReviewId == reviewId);

        if (review == null)
        {
        Console.WriteLine("Review not found!");
        return;
        }

        context.Reviews.Remove(review);
        context.SaveChanges();

        Console.WriteLine($"Review ID {reviewId} has been permanently deleted by the moderator.");
        }

        //8-
        static void ViewAllProducts(ECommerceContext context)
        {
        Console.WriteLine("\n= View All Products =");

        var products = context.Products.ToList();

        if (!products.Any())
        {
        Console.WriteLine("No products found in the database.");
        return;
        }

        Console.WriteLine(string.Format("| {0,-5} | {1,-20} | {2,-10} | {3,-10} | {4,-12} |", "ID", "Name", "Price", "Stock", "Availability"));
       
        foreach (var p in products)
        {

        string availabilityText = p.IsAvailable ? "Available" : "Out of Stock";

        Console.WriteLine(string.Format("| {0,-5} | {1,-20} | {2,-10} | {3,-10} | {4,-12} |",
        p.ProductId,
        p.ProductName,
        p.Price.ToString("0.00"),
        p.StockQuantity,
        availabilityText));
        }
        }

        //9-
        static void FilterProducts(ECommerceContext context)
        {
        Console.WriteLine("\n= Filter Products by Category and Price Range =");

        Console.Write("Enter Category ID: ");
        int categoryId = int.Parse(Console.ReadLine());

        Console.Write("Enter Minimum Price: ");
        decimal minPrice = decimal.Parse(Console.ReadLine());

        Console.Write("Enter Maximum Price: ");
        decimal maxPrice = decimal.Parse(Console.ReadLine());

        var filteredProducts = context.Products
        .Where(p => p.CategoryId == categoryId && p.Price >= minPrice && p.Price <= maxPrice)
        .OrderBy(p => p.Price)
        .ToList();

        if (!filteredProducts.Any())
        {
        Console.WriteLine("\nNo products found matching these filters.");
        return;
        }

        Console.WriteLine($"\nFound {filteredProducts.Count} products matching your criteria (Sorted by Price Ascending):");
        foreach (var p in filteredProducts)
        {
        Console.WriteLine($"ID: {p.ProductId} | Name: {p.ProductName} | Price: {p.Price} | Stock: {p.StockQuantity}");
        }
        }

        //10-
        static void GetCategoryWithProducts(ECommerceContext context)
        {

        static void GetCategoryWithProducts(ECommerceContext context)
        {
        Console.WriteLine("\n= Get Category with All Its Products =");

        Console.Write("Enter Category ID: ");
        int id = int.Parse(Console.ReadLine());

        var category = context.Categories
        .Include(c => c.Products)
        .FirstOrDefault(c => c.CategoryId == id);

        if (category == null)
        {
        Console.WriteLine("Category not found!");
        return;
        }

        Console.WriteLine($"\nCategory Name: {category.CategoryName}");
        Console.WriteLine($"Description: {category.Description}");

        Console.WriteLine("Products in this category:");
        if (category.Products == null || !category.Products.Any())
        {
        Console.WriteLine("No products found in this category.");
        return;
        }

        foreach (var p in category.Products)
        {
        Console.WriteLine($"   - Product ID: {p.ProductId} | Name: {p.ProductName} | Price: {p.Price} | Stock: {p.StockQuantity}");
        }
        }
        }

        //11-
        static void ViewOrderHistory(ECommerceContext context)
        {
        Console.WriteLine("\n= View Order History with Full Details =");

        Console.Write("Enter User ID: ");
        int id = int.Parse(Console.ReadLine());

        var user = context.Users
        .Include(u => u.Orders)
        .ThenInclude(o => o.OrderProducts)
        .ThenInclude(op => op.Product)
        .FirstOrDefault(u => u.UserId == id);

        if (user == null)
        {
        Console.WriteLine("User not found!");
        return;
        }

        Console.WriteLine($"\nOrder History for User: {user.FullName} (ID: {user.UserId})");

        if (user.Orders == null || !user.Orders.Any())
        {
        Console.WriteLine("No orders found for this user.");
        return;
        }

        foreach (var order in user.Orders)
        {
        Console.WriteLine($"\nOrder ID: {order.OrderId} | Date: {order.OrderDate} | Status: {order.Status}");
        Console.WriteLine($"Total Amount: {order.TotalAmount:C}");
        Console.WriteLine("  Products Ordered:");

        if (order.OrderProducts == null || !order.OrderProducts.Any())
        {
        Console.WriteLine("    No products found in this order.");
        continue;
        }

        foreach (var item in order.OrderProducts)
        {
        if (item.Product != null)
        {
        Console.WriteLine($"    - Product: {item.Product.ProductName} | Quantity: {item.Quantity} | Current Unit Price: {item.Product.Price:C}");
        }
        }
        }
        }
        //12-
        static void ProductSummaryReport(ECommerceContext context)
        {
        var reportData = context.Products.Select(p => new
        {
        p.ProductName,
        CategoryName = p.Category.CategoryName,
        ReviewCount = p.Reviews.Count(),
        AvgRating = p.Reviews.Any() ? p.Reviews.Average(r => r.Rating) : 0,
        p.StockQuantity
        }).ToList();

        foreach (var item in reportData)
        {
        Console.WriteLine($"Product: {item.ProductName} | Category: {item.CategoryName} | Reviews: {item.ReviewCount} | Avg Rating: {item.AvgRating:0.0} | Stock: {item.StockQuantity}");
        }

        var singleProduct = context.Products.FirstOrDefault();
        if (singleProduct != null)
        {
            
        var lazyReviews = singleProduct.Reviews;
        Console.WriteLine($"Total reviews: {lazyReviews?.Count ?? 0}");
        }
        }


        //main:
        static void Main(string[] args)
        {
        Console.WriteLine("==================================================");
        Console.WriteLine("       WELCOME TO E-COMMERCE SYSTEM               ");
        Console.WriteLine("==================================================");

        RegisterUser(context);
        AddProduct(context);
        PlaceOrder(context);
        WriteReview(context);
        UpdateProductPriceAndAvailability(context);
        CancelOrder(context);
        DeleteReview(context);
        ViewAllProducts(context);
        FilterProducts(context);
        GetCategoryWithProducts(context);
        ViewOrderHistory(context);
        ProductSummaryReport(context);


        Console.WriteLine("\nPress any key to exit:");
        Console.ReadKey();
        }
        }