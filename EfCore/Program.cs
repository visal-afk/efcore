using EfCore.Context;
using EfCore.Enteties;
using static EfCore.Context.EShopDb;

EShopDbContext context = new EShopDbContext();


while (true)
{
    Console.WriteLine("1. Add User");
    Console.WriteLine("2. View Users");
    Console.WriteLine("3. Delete User");
    Console.WriteLine("4. Update User");
    Console.WriteLine("6. Get By Id User");
    Console.WriteLine("7. Add Category ");
    Console.WriteLine("8. View Categorys");
    Console.WriteLine("9. Delete Category");
    Console.WriteLine("10. Update Category");
    Console.WriteLine("11. Get By Id Category");
    Console.WriteLine("12. Add Product ");
    Console.WriteLine("13. View Products");
    Console.WriteLine("14. Delete Product");
    Console.WriteLine("15. Update Product");
    Console.WriteLine("16. Get By Id Product");
    Console.WriteLine("17. Add Order ");
    Console.WriteLine("18. View Orders");
    Console.WriteLine("19. Delete Order");
    Console.WriteLine("20. Update Order");
    Console.WriteLine("21. Get By Id Order");
    Console.WriteLine("0. Exit");



    Console.Write("Select an option: ");
    int choice = Convert.ToInt32(Console.ReadLine());
    if (choice == 0)
    {
        break;

    }
    else if (choice == 1)
    {
        User user = new User();
        Console.Write("Enter Username: ");
        user.Username = Console.ReadLine();
        Console.Write("Enter Email: ");
        user.Email = Console.ReadLine();
        context.Users.Add(user);
        context.SaveChanges();

    }
    else if (choice == 2)
    {
        var users = context.Users.ToList();
        foreach (var user in users)
        {
            Console.WriteLine($"ID: {user.Id}, Username: {user.Username}, Email: {user.Email}");
        }
    }


    else if (choice == 3)
    {
        Console.Write("Enter User ID to delete: ");
        int userId = Convert.ToInt32(Console.ReadLine());
        var user = context.Users.Find(userId);
        if (user != null)
        {
            context.Users.Remove(user);
            context.SaveChanges();
            Console.WriteLine("User deleted successfully.");
        }
        else
        {
            Console.WriteLine("User not found.");
        }

    }
    else if (choice == 4)
    {
        Console.Write("Enter User ID to update: ");
        int userId = Convert.ToInt32(Console.ReadLine());
        var user = context.Users.Find(userId);
        if (user != null)
        {
            Console.Write("Enter new Username: ");
            user.Username = Console.ReadLine();
            Console.Write("Enter new Email: ");
            user.Email = Console.ReadLine();
            context.SaveChanges();
            Console.WriteLine("User updated successfully.");
        }
        else
        {
            Console.WriteLine("User not found.");
        }
    }
    else if (choice == 6)
    {
        Console.Write("Enter User ID to view: ");
        int userId = Convert.ToInt32(Console.ReadLine());
        var user = context.Users.Find(userId);
        if (user != null)
        {
            Console.WriteLine($"ID: {user.Id}, Username: {user.Username}, Email: {user.Email}");
        }
        else
        {
            Console.WriteLine("User not found.");
        }
    }
    else if (choice == 7)
    {
        Category category = new Category();
        Console.Write("Enter Category Name: ");
        category.Name = Console.ReadLine();
        context.Categories.Add(category);
        context.SaveChanges();

    }
    else if (choice == 8)
    {
        var categories = context.Categories.ToList();
        foreach (var category in categories)
        {
            Console.WriteLine($"ID: {category.Id}, Name: {category.Name}");
        }
    }
    else if (choice == 9)
    {
        Console.Write("Enter Category ID to delete: ");
        int categoryId = Convert.ToInt32(Console.ReadLine());
        var category = context.Categories.Find(categoryId);
        if (category != null)
        {
            context.Categories.Remove(category);
            context.SaveChanges();
            Console.WriteLine("Category deleted successfully.");
        }
        else
        {
            Console.WriteLine("Category not found.");
        }
    }
    else if (choice == 10)
    {
        Console.Write("Enter Category ID to update: ");
        int categoryId = Convert.ToInt32(Console.ReadLine());
        var category = context.Categories.Find(categoryId);
        if (category != null)
        {
            Console.Write("Enter new Category Name: ");
            category.Name = Console.ReadLine();
            context.SaveChanges();
            Console.WriteLine("Category updated successfully.");
        }
        else
        {
            Console.WriteLine("Category not found.");
        }
    }
    else if (choice == 11)
    {
        Console.Write("Enter Category ID to view: ");
        int categoryId = Convert.ToInt32(Console.ReadLine());
        var category = context.Categories.Find(categoryId);
        if (category != null)
        {
            Console.WriteLine($"ID: {category.Id}, Name: {category.Name}");
        }
        else
        {
            Console.WriteLine("Category not found.");
        }


    }
    else if (choice == 12)
    {
        Product product = new Product();
        Console.Write("Enter Product Name: ");
        product.Name = Console.ReadLine();
        Console.Write("Enter Product Price: ");
        product.Price = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter Category ID: ");
        product.CategoryId = Convert.ToInt32(Console.ReadLine());
        context.Products.Add(product);
        context.SaveChanges();
    }
    else if (choice == 13)
    {
        var products = context.Products.ToList();
        foreach (var product in products)
        {
            Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Price: {product.Price}, Category ID: {product.CategoryId}");
        }
    }
    else if (choice == 14)
    {
        Console.Write("Enter Product ID to delete: ");
        int productId = Convert.ToInt32(Console.ReadLine());
        var product = context.Products.Find(productId);
        if (product != null)
        {
            context.Products.Remove(product);
            context.SaveChanges();
            Console.WriteLine("Product deleted successfully.");
        }
        else
        {
            Console.WriteLine("Product not found.");
        }

    }
    else if (choice == 15)
    {
        Console.Write("Enter Product ID to update: ");
        int productId = Convert.ToInt32(Console.ReadLine());
        var product = context.Products.Find(productId);
        if (product != null)
        {
            Console.Write("Enter new Product Name: ");
            product.Name = Console.ReadLine();
            Console.Write("Enter new Product Price: ");
            product.Price = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter new Category ID: ");
            product.CategoryId = Convert.ToInt32(Console.ReadLine());
            context.SaveChanges();
            Console.WriteLine("Product updated successfully.");
        }
        else
        {
            Console.WriteLine("Product not found.");
        }
    }
    else if (choice == 16)
    {
        Console.Write("Enter Product ID to view: ");
        int productId = Convert.ToInt32(Console.ReadLine());
        var product = context.Products.Find(productId);
        if (product != null)
        {
            Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Price: {product.Price}, Category ID: {product.CategoryId}");
        }
        else
        {
            Console.WriteLine("Product not found.");
        }
    }
    else if (choice == 17)
    {
        Order order = new Order();
        Console.Write("Enter Order Date (yyyy-MM-dd): ");
        order.OrderDate = DateTime.Parse(Console.ReadLine());
        Console.Write("Enter Total Amount: ");
        order.TotalAmount = Convert.ToDecimal(Console.ReadLine());
        Console.Write("Enter User ID: ");
        order.UserId = Convert.ToInt32(Console.ReadLine());
        context.Orders.Add(order);
        context.SaveChanges();
    }
    else if (choice == 18)
    {
        var orders = context.Orders.ToList();
        foreach (var order in orders)
        {
            Console.WriteLine($"ID: {order.Id}, Order Date: {order.OrderDate}, Total Amount: {order.TotalAmount}, User ID: {order.UserId}");
        }
    }
    else if (choice == 19)
    {
        Console.Write("Enter Order ID to delete: ");
        int orderId = Convert.ToInt32(Console.ReadLine());
        var order = context.Orders.Find(orderId);
        if (order != null)
        {
            context.Orders.Remove(order);
            context.SaveChanges();
            Console.WriteLine("Order deleted successfully.");
        }
        else
        {
            Console.WriteLine("Order not found.");
        }
    }
    else if (choice == 20)
    {
        Console.Write("Enter Order ID to update: ");
        int orderId = Convert.ToInt32(Console.ReadLine());
        var order = context.Orders.Find(orderId);
        if (order != null)
        {
            Console.Write("Enter new Order Date (yyyy-MM-dd): ");
            order.OrderDate = DateTime.Parse(Console.ReadLine());
            Console.Write("Enter new Total Amount: ");
            order.TotalAmount = Convert.ToDecimal(Console.ReadLine());
            Console.Write("Enter new User ID: ");
            order.UserId = Convert.ToInt32(Console.ReadLine());
            context.SaveChanges();
            Console.WriteLine("Order updated successfully.");
        }
        else
        {
            Console.WriteLine("Order not found.");
        }
    }
    else if (choice == 21)
    {
        Console.Write("Enter Order ID to view: ");
        int orderId = Convert.ToInt32(Console.ReadLine());
        var order = context.Orders.Find(orderId);
        if (order != null)
        {
            Console.WriteLine($"ID: {order.Id}, Order Date: {order.OrderDate}, Total Amount: {order.TotalAmount}, User ID: {order.UserId}");
        }
        else
        {
            Console.WriteLine("Order not found.");
        }
    }
    else
    {
        Console.WriteLine("Invalid option. Please try again.");
    }
}