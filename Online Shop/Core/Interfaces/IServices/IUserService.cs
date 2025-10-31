using Core.Dtos.CreateDtos;
using Core.Dtos.UpdateDtos;
using Core.Models;

namespace Core.Interfaces.IServices;

// public interface IUserService
// {
//     Task<IEnumerable<User>> GetAllAsync();
//     Task<User?> GetByIdAsync(int id);
//     Task AddAsync(User user);
//     Task UpdateAsync(User user);
//     Task DeleteAsync(int id);
// }

public interface IUserService
{
    Task<IEnumerable<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User> CreateAsync(CreateUserDto dto); 
    Task<bool> UpdateAsync(int id, UpdateUserDto dto);
    Task<bool> DeleteAsync(int id);
}