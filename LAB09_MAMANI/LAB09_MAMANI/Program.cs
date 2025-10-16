using LAB09_MAMANI.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "LAB09_MAMANI API", Version = "v1" });
});

// Configurar DbContext con InMemory para pruebas
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TestDb"));

var app = builder.Build();

// Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Semilla de datos
SeedData(app);

app.Run();

void SeedData(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!context.Clients.Any())
    {
        // Productos
        var product1 = new Product { Name = "Producto 1", Price = 10.5m };
        var product2 = new Product { Name = "Producto 2", Price = 25.0m };

        // Órdenes con detalles
        var order1 = new Order
        {
            OrderDate = DateTime.Now.AddDays(-10),
            OrderDetails = new List<OrderDetail>
            {
                new OrderDetail { Product = product1, Quantity = 2 },
                new OrderDetail { Product = product2, Quantity = 1 }
            }
        };

        var order2 = new Order
        {
            OrderDate = DateTime.Now.AddDays(-5),
            OrderDetails = new List<OrderDetail>
            {
                new OrderDetail { Product = product2, Quantity = 3 }
            }
        };

        // Clientes con órdenes
        var client1 = new Client
        {
            Name = "Cliente A",
            Orders = new List<Order> { order1, order2 }
        };

        var client2 = new Client
        {
            Name = "Cliente B",
            Orders = new List<Order>
            {
                new Order
                {
                    OrderDate = DateTime.Now.AddDays(-3),
                    OrderDetails = new List<OrderDetail>
                    {
                        new OrderDetail { Product = product1, Quantity = 1 }
                    }
                }
            }
        };

        context.Clients.AddRange(client1, client2);
        context.SaveChanges();
    }
}
