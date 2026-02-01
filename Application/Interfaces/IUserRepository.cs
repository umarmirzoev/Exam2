namespace Infrastructure.Repositories
{
    
    public interface IUserRepository
    {
     Task<Response<string>> AddUserAsync(UserInsertDto userInsertDto);
    Task<Response<UserGetDto>> GetUserByIdAsync(int userId);
    Task<Response<List<UserGetDto>>> GetAllUserAsync();
    Task<Response<string>> DeleteAsync(int userId);
    Task<Response<string>> UpdateAsync(int userId,UserUpdateDto userUpdateDto);

    }
}