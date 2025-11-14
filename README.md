# Azure POE E-Commerce Application

A complete, production-ready ASP.NET Core MVC e-commerce platform with Azure Functions integration, user authentication, shopping cart, and order management.

## 📋 Features

### Web Application
- **User Authentication & Authorization**
  - User registration with email validation
  - Secure login/logout functionality
  - User profile management
  - Password security with hashing

- **Product Management**
  - Browse all products
  - View product details
  - Filter by category
  - Real-time inventory tracking

- **Shopping Cart**
  - Add/remove products
  - Update quantities
  - Real-time cart totals
  - Persistent cart storage

- **Order Management**
  - Create orders from cart
  - View order history
  - Track order status
  - Cancel orders
  - Order details with line items

- **User Profile**
  - Update personal information
  - Manage shipping address
  - View account details

### Azure Functions
- **Order Processing** - Queue-triggered order processing
- **Batch Operations** - Timer-triggered batch processing
- **Notifications** - Email notifications for orders
- **Database Sync** - Automatic replica synchronization
- **Cleanup** - Automated cleanup of old data

## 🏗️ Architecture

### Project Structure
```
AzurePOEApp/
├── Models/                 # Database entities
│   ├── ApplicationUser.cs
│   ├── Product.cs
│   ├── Cart.cs
│   ├── Order.cs
│   └── Contract.cs
├── Controllers/            # MVC controllers
│   ├── HomeController.cs
│   ├── ProductsController.cs
│   ├── CartController.cs
│   ├── OrdersController.cs
│   └── AccountController.cs
├── Services/               # Business logic
│   ├── IProductService.cs
│   ├── ProductService.cs
│   ├── ICartService.cs
│   ├── CartService.cs
│   ├── IOrderService.cs
│   └── OrderService.cs
├── Data/                   # Database context
│   └── ApplicationDbContext.cs
├── Views/                  # Razor templates
│   ├── Home/
│   ├── Products/
│   ├── Cart/
│   ├── Orders/
│   ├── Account/
│   └── Shared/
└── wwwroot/                # Static files
    ├── css/
    └── js/

AzureFunctions/
├── OrderProcessingFunction.cs
├── host.json
└── local.settings.json
```

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core 6.0
- **ORM**: Entity Framework Core 6.0
- **Database**: SQL Server (LocalDB for development)
- **Authentication**: ASP.NET Core Identity
- **Logging**: Serilog
- **Frontend**: Bootstrap 5, Razor Views
- **Cloud**: Azure Storage, Azure Functions
- **Language**: C# 10.0

## 📦 Database Models

### ApplicationUser
Extended Identity user with additional fields:
- FirstName, LastName
- Email, Address
- City, State, ZipCode, Country
- CreatedAt, UpdatedAt

### Product
- SKU, Name, Description
- Price, Quantity (inventory)
- Category, IsActive
- CreatedAt, UpdatedAt

### Cart & CartItem
- Cart: UserId, TotalItems, TotalPrice
- CartItem: ProductId, Quantity, UnitPrice

### Order & OrderItem
- Order: OrderNumber, UserId, TotalAmount
- OrderItem: ProductId, Quantity, UnitPrice
- Status: Pending, Processing, Completed, Cancelled

### Contract
- ContractNumber, UserId, Title
- Description, Status, FileUrl

### ProcessingQueue
- OrderId, MessageId, MessageBody
- Status: Pending, Processing, Completed, Failed

## 🚀 Getting Started

### Prerequisites
- Visual Studio 2022 Community (or higher)
- .NET 6.0 SDK
- SQL Server LocalDB (included with Visual Studio)
- Azure Storage Emulator (optional)

### Installation

1. **Extract the ZIP file**
   ```
   Extract AzurePOEApp_Professional.zip
   ```

2. **Open in Visual Studio**
   - File → Open → Project/Solution
   - Select AzurePOEApp.sln

3. **Restore NuGet Packages**
   - Right-click solution → Restore NuGet Packages
   - Or: dotnet restore

4. **Create Database**
   - Tools → NuGet Package Manager → Package Manager Console
   - Run: Update-Database

5. **Run Application**
   - Press F5 or Debug → Start Debugging
   - Application opens at https://localhost:5001

## 📝 Usage

### Register & Login
1. Click "Register" on navigation bar
2. Fill in registration form
3. Login with credentials
4. Access cart and orders

### Shopping
1. Browse products on Products page
2. Click "View Details" for product information
3. Add to cart with desired quantity
4. View cart and proceed to checkout
5. Order is created and added to processing queue

### Order Management
1. View orders on "Orders" page
2. Click "View" to see order details
3. Cancel order if status allows
4. Track order status

### Profile Management
1. Click "Profile" in navigation
2. Update personal information
3. Save changes

## 🔐 Security Features

- Password hashing with ASP.NET Core Identity
- SQL injection prevention with Entity Framework
- CSRF protection on forms
- Authorization checks on controllers
- Secure session management
- HTTPS enforcement

## 📊 Database Schema

### Relationships
- ApplicationUser (1) ← → (Many) Cart
- ApplicationUser (1) ← → (Many) Order
- ApplicationUser (1) ← → (Many) Contract
- Product (1) ← → (Many) CartItem
- Product (1) ← → (Many) OrderItem
- Cart (1) ← → (Many) CartItem
- Order (1) ← → (Many) OrderItem

## 🔧 Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AzurePOEAppDb;..."
  },
  "Azure": {
    "StorageAccount": "YOUR_ACCOUNT",
    "StorageKey": "YOUR_KEY"
  }
}
```

### Seed Data
Database is automatically seeded with:
- 5 sample products
- 2 database replicas
- Default categories

## 📈 Scaling & Performance

- Connection pooling enabled
- Async/await throughout
- Pagination support
- Lazy loading with Include()
- Logging for monitoring
- Error handling and retry logic

## 🧪 Testing

### Manual Testing Checklist
- [ ] User registration
- [ ] User login/logout
- [ ] Add product to cart
- [ ] Update cart quantities
- [ ] Remove from cart
- [ ] Checkout process
- [ ] Order creation
- [ ] View order details
- [ ] Update profile
- [ ] View order history

## 📚 API Endpoints

### Products
- GET /Products - List all products
- GET /Products/Details/{id} - Product details
- GET /Products/ByCategory/{category} - Filter by category

### Cart
- GET /Cart - View cart
- POST /Cart/AddToCart - Add product
- POST /Cart/RemoveFromCart - Remove product
- POST /Cart/UpdateQuantity - Update quantity
- POST /Cart/Checkout - Create order

### Orders
- GET /Orders - List user orders
- GET /Orders/Details/{id} - Order details
- POST /Orders/Cancel - Cancel order

### Account
- GET /Account/Register - Registration form
- POST /Account/Register - Register user
- GET /Account/Login - Login form
- POST /Account/Login - Login user
- POST /Account/Logout - Logout user
- GET /Account/Profile - User profile
- POST /Account/Profile - Update profile

## 🐛 Troubleshooting

### Database Connection Issues
```
Error: "Cannot connect to database"
Solution: 
1. Start SQL Server LocalDB: sqllocaldb start mssqllocaldb
2. Check connection string in appsettings.json
3. Run: Update-Database
```

### NuGet Package Errors
```
Error: "Package not found"
Solution:
1. Right-click solution → Restore NuGet Packages
2. Or: dotnet restore
3. Check internet connection
```

### Port Already in Use
```
Error: "Port 5001 already in use"
Solution:
1. Edit Properties/launchSettings.json
2. Change "sslPort": 5001 to 5002
3. Restart application
```

## 📞 Support

For issues or questions:
1. Check the troubleshooting section
2. Review error messages in Output window
3. Check Application Insights logs
4. Review code comments and documentation

## 📄 License

This project is provided as-is for educational and commercial use.

## 🎯 Next Steps

1. **Deploy to Azure**
   - Create Azure SQL Database
   - Create Azure Storage Account
   - Create Azure App Service
   - Publish application

2. **Add Azure Functions**
   - Deploy order processing function
   - Set up queue storage
   - Configure notifications

3. **Enhance Features**
   - Add payment processing
   - Implement email notifications
   - Add product reviews
   - Implement wishlist

## 📝 Version History

- **v1.0.0** - Initial release with core e-commerce features
- **v1.1.0** - Added Azure Functions integration
- **v1.2.0** - Enhanced security and logging

---

**Created**: 2024
**Last Updated**: 2024
**Status**: Production Ready
