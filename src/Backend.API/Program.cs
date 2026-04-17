using Backend.Infrastructure;
using Backend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services via clean architecture DI
builder.Services.AddInfrastructure(builder.Configuration);

// Controllers
builder.Services.AddControllers();

// OpenAPI / Swagger
builder.Services.AddOpenApi();

// CORS - allow all origins
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Auto-migrate database on startup and seed data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    // Seed Customers if empty
    if (!db.Customer.Any())
    {
        db.Customer.AddRange(
            new Backend.Domain.Entities.Customer { FirstName = "Alice", LastName = "Johnson", Email = "alice.johnson@example.com", Phone = "555-0101", Address = "123 Maple St", City = "Springfield", State = "IL", ZipCode = "62701", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Bob", LastName = "Smith", Email = "bob.smith@example.com", Phone = "555-0102", Address = "456 Oak Ave", City = "Shelbyville", State = "IL", ZipCode = "62565", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Carol", LastName = "Williams", Email = "carol.williams@example.com", Phone = "555-0103", Address = "789 Pine Rd", City = "Capital City", State = "IL", ZipCode = "62702", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "David", LastName = "Brown", Email = "david.brown@example.com", Phone = "555-0104", Address = "321 Elm Blvd", City = "Ogdenville", State = "OR", ZipCode = "97301", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Eve", LastName = "Davis", Email = "eve.davis@example.com", Phone = "555-0105", Address = "654 Cedar Ln", City = "North Haverbrook", State = "NY", ZipCode = "10001", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Frank", LastName = "Miller", Email = "frank.miller@example.com", Phone = "555-0106", Address = "987 Birch Dr", City = "Brockway", State = "CA", ZipCode = "90001", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Grace", LastName = "Wilson", Email = "grace.wilson@example.com", Phone = "555-0107", Address = "147 Walnut St", City = "Portland", State = "OR", ZipCode = "97201", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Henry", LastName = "Moore", Email = "henry.moore@example.com", Phone = "555-0108", Address = "258 Spruce Ave", City = "Austin", State = "TX", ZipCode = "73301", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Ivy", LastName = "Taylor", Email = "ivy.taylor@example.com", Phone = "555-0109", Address = "369 Ash Rd", City = "Denver", State = "CO", ZipCode = "80201", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Jack", LastName = "Anderson", Email = "jack.anderson@example.com", Phone = "555-0110", Address = "480 Poplar Ct", City = "Seattle", State = "WA", ZipCode = "98101", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Karen", LastName = "Thomas", Email = "karen.thomas@example.com", Phone = "555-0111", Address = "591 Willow Way", City = "Miami", State = "FL", ZipCode = "33101", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Leo", LastName = "Jackson", Email = "leo.jackson@example.com", Phone = "555-0112", Address = "602 Hickory Pl", City = "Chicago", State = "IL", ZipCode = "60601", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Mia", LastName = "White", Email = "mia.white@example.com", Phone = "555-0113", Address = "713 Chestnut Ln", City = "Boston", State = "MA", ZipCode = "02101", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Noah", LastName = "Harris", Email = "noah.harris@example.com", Phone = "555-0114", Address = "824 Magnolia Dr", City = "Phoenix", State = "AZ", ZipCode = "85001", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Olivia", LastName = "Martin", Email = "olivia.martin@example.com", Phone = "555-0115", Address = "935 Sycamore Blvd", City = "San Diego", State = "CA", ZipCode = "92101", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Paul", LastName = "Garcia", Email = "paul.garcia@example.com", Phone = "555-0116", Address = "106 Redwood St", City = "Dallas", State = "TX", ZipCode = "75201", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Quinn", LastName = "Martinez", Email = "quinn.martinez@example.com", Phone = "555-0117", Address = "217 Cypress Ave", City = "Atlanta", State = "GA", ZipCode = "30301", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Rachel", LastName = "Robinson", Email = "rachel.robinson@example.com", Phone = "555-0118", Address = "328 Juniper Rd", City = "Nashville", State = "TN", ZipCode = "37201", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Sam", LastName = "Clark", Email = "sam.clark@example.com", Phone = "555-0119", Address = "439 Dogwood Ct", City = "Minneapolis", State = "MN", ZipCode = "55401", Country = "US" },
            new Backend.Domain.Entities.Customer { FirstName = "Tina", LastName = "Lewis", Email = "tina.lewis@example.com", Phone = "555-0120", Address = "540 Hemlock Pl", City = "Las Vegas", State = "NV", ZipCode = "89101", Country = "US" }
        );
        db.SaveChanges();
    }

    // Seed Inventory if empty
    if (!db.Inventory.Any())
    {
        db.Inventory.AddRange(
            new Backend.Domain.Entities.Inventory { ProductName = "Wireless Mouse", ProductDescription = "Ergonomic wireless mouse with USB receiver", SKU = "ELEC-001", StockQuantity = 150, UnitPrice = 29.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "Mechanical Keyboard", ProductDescription = "RGB mechanical keyboard with Cherry MX switches", SKU = "ELEC-002", StockQuantity = 85, UnitPrice = 89.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "USB-C Hub", ProductDescription = "7-in-1 USB-C hub with HDMI and ethernet", SKU = "ELEC-003", StockQuantity = 200, UnitPrice = 45.00m },
            new Backend.Domain.Entities.Inventory { ProductName = "Monitor Stand", ProductDescription = "Adjustable aluminum monitor stand", SKU = "FURN-001", StockQuantity = 60, UnitPrice = 55.00m },
            new Backend.Domain.Entities.Inventory { ProductName = "Laptop Backpack", ProductDescription = "Water-resistant laptop backpack 15.6 inch", SKU = "ACCS-001", StockQuantity = 120, UnitPrice = 39.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "Webcam HD 1080p", ProductDescription = "Full HD webcam with built-in microphone", SKU = "ELEC-004", StockQuantity = 95, UnitPrice = 59.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "Desk Lamp LED", ProductDescription = "Adjustable LED desk lamp with dimmer", SKU = "FURN-002", StockQuantity = 110, UnitPrice = 34.50m },
            new Backend.Domain.Entities.Inventory { ProductName = "Noise Cancelling Headphones", ProductDescription = "Over-ear wireless noise cancelling headphones", SKU = "ELEC-005", StockQuantity = 45, UnitPrice = 199.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "Mouse Pad XL", ProductDescription = "Extended gaming mouse pad 900x400mm", SKU = "ACCS-002", StockQuantity = 300, UnitPrice = 15.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "External SSD 1TB", ProductDescription = "Portable external SSD with USB 3.2", SKU = "STOR-001", StockQuantity = 70, UnitPrice = 109.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "Ethernet Cable Cat6", ProductDescription = "Cat6 ethernet cable 10ft braided", SKU = "CABL-001", StockQuantity = 500, UnitPrice = 8.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "Power Strip Surge Protector", ProductDescription = "6-outlet surge protector with USB ports", SKU = "ELEC-006", StockQuantity = 180, UnitPrice = 24.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "Standing Desk Converter", ProductDescription = "Height adjustable standing desk converter", SKU = "FURN-003", StockQuantity = 30, UnitPrice = 249.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "Bluetooth Speaker", ProductDescription = "Portable waterproof Bluetooth speaker", SKU = "ELEC-007", StockQuantity = 140, UnitPrice = 49.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "Cable Management Kit", ProductDescription = "Desk cable organizer clips and sleeves set", SKU = "ACCS-003", StockQuantity = 220, UnitPrice = 12.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "Wireless Charger", ProductDescription = "Qi wireless charging pad 15W fast charge", SKU = "ELEC-008", StockQuantity = 160, UnitPrice = 19.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "Ergonomic Chair Cushion", ProductDescription = "Memory foam seat cushion for office chair", SKU = "FURN-004", StockQuantity = 90, UnitPrice = 42.00m },
            new Backend.Domain.Entities.Inventory { ProductName = "USB Flash Drive 128GB", ProductDescription = "High-speed USB 3.0 flash drive", SKU = "STOR-002", StockQuantity = 400, UnitPrice = 14.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "Whiteboard Markers Set", ProductDescription = "Dry erase markers 12 colors with eraser", SKU = "OFFC-001", StockQuantity = 250, UnitPrice = 9.99m },
            new Backend.Domain.Entities.Inventory { ProductName = "Laptop Cooling Pad", ProductDescription = "Laptop cooler with 5 fans and adjustable height", SKU = "ACCS-004", StockQuantity = 75, UnitPrice = 32.99m }
        );
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

// Handle 401/403 responses with friendly JSON messages
app.Use(async (context, next) =>
{
    await next();

    if (context.Response.HasStarted) return;

    if (context.Response.StatusCode == 401 && !context.Response.HasStarted)
    {
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new
        {
            message = "Unauthorized. Please login to access this resource."
        });
    }
    else if (context.Response.StatusCode == 403 && !context.Response.HasStarted)
    {
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsJsonAsync(new
        {
            message = "Access denied. Admin role is required to perform this action."
        });
    }
});

app.MapControllers();

// Root endpoint - OIDC well-known discovery
app.MapGet("/", () => Results.Redirect("/api/auth/.well-known/openid-configuration"));

// Standard OIDC discovery path
app.MapGet("/.well-known/openid-configuration", (IConfiguration config) => Results.Ok(new
{
    issuer = config["Jwt:Issuer"],
    authorization_endpoint = $"{config["Jwt:Issuer"]}/api/auth/login",
    token_endpoint = $"{config["Jwt:Issuer"]}/api/auth/login",
    token_endpoint_auth_methods_supported = new[] { "client_secret_post" },
    userinfo_endpoint = $"{config["Jwt:Issuer"]}/api/users",
    end_session_endpoint = config["OAuth:PostLogoutRedirectUri"],
    response_types_supported = new[] { "code", "token" },
    scopes_supported = new[] { "openid", "profile", "email" },
    grant_types_supported = new[] { "authorization_code", "refresh_token", "password" },
    subject_types_supported = new[] { "public" },
    id_token_signing_alg_values_supported = new[] { "HS256" },
}));

app.Run();
