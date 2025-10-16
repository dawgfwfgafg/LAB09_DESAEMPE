using LAB09_MAMANI.Data;
using LAB09_MAMANI.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LAB09_MAMANI.Controllers;

[ApiController]
[Route("[controller]")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public OrdersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("details")]
    public async Task<IEnumerable<OrderDetailsDto>> GetOrdersWithDetails()
    {
        var ordersWithDetails = await _context.Orders
            .Include(order => order.OrderDetails)
            .ThenInclude(od => od.Product)
            .AsNoTracking()
            .Select(order => new OrderDetailsDto
            {
                OrderId = order.OrderId,
                OrderDate = order.OrderDate,
                Products = order.OrderDetails
                    .Select(od => new ProductDto
                    {
                        ProductName = od.Product.Name,
                        Quantity = od.Quantity,
                        Price = od.Product.Price
                    }).ToList()
            }).ToListAsync();

        return ordersWithDetails;
    }
}