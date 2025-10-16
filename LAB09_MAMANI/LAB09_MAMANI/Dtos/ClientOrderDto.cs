using System.Collections.Generic;

namespace LAB09_MAMANI.Dtos;

public class ClientOrderDto
{
    public string ClientName { get; set; }
    public List<OrderDto> Orders { get; set; }
}