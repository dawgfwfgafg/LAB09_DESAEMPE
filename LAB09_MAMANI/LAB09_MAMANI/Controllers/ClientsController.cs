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
public class ClientsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ClientsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("clientorders")]
    public async Task<IEnumerable<ClientOrderDto>> GetClientOrders()
    {
        var clientOrders = await _context.Clients
            .AsNoTracking()
            .Select(client => new ClientOrderDto
            {
                ClientName = client.Name,
                Orders = client.Orders
                    .Select(order => new OrderDto
                    {
                        OrderId = order.OrderId,
                        OrderDate = order.OrderDate
                    })
                    .ToList()
            })
            .ToListAsync();

        return clientOrders;
    }
}



