namespace Core.Dtos.UpdateDtos;

public class UpdateUserDto
{
    public int Id { get; set; }  
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
}