using NewsWeb.Api.Models;

namespace NewsWeb.Api.Services;
public interface IUserService
{
    Task<User?> RegisterAsync(UserInputRequest input);
    Task<string?> LoginAsync(UserInputRequest input);    
}
