using Core.Models;

namespace Core.Dtos.responseDtos;

public class OrderResponseDto
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public int UserId { get; set; }
    public IEnumerable<OrderResponseDto>? OrderItems { get; set; }
    public Product Product { get; set; }
}