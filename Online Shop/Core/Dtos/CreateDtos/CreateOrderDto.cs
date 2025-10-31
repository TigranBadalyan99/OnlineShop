namespace Core.Dtos.CreateDtos;

public class CreateOrderDto
{
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public int UserId { get; set; }
    public List<CreateOrderItemDto>? OrderItems { get; set; }
}