namespace Application.Interfaces.Services;

public interface IUserService
{
    Task<Response<string>> AddUserAsync(UserInsertDto userInsertDto);
    Task<Response<UserGetDto>> GetUserByIdAsync(int userId);
    Task<Response<List<UserGetDto>>> GetAllUserAsync();
    Task<Response<string>> UpdateAsync(int userId, UserUpdateDto userUpdateDto);
    Task<Response<string>> DeleteAsync(int userId);
}
