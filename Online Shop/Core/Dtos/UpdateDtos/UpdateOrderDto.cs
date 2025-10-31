namespace Core.Dtos.UpdateDtos;

public class UpdateOrderDto
{
    public int Id { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public int UserId { get; set; }
    public List<UpdateOrderItemDto>? OrderItems { get; set; }
}