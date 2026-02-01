using System.Net;
using Microsoft.Extensions.Logging;
using AutoMapper;
using Application.Interfaces.Services;
using Infrastructure.Repositories;

public class UserService(IMapper mapper,IUserRepository UserRepository) : IUserService
{
    private readonly IUserRepository _UserRepository = UserRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<Response<string>> AddUserAsync(UserInsertDto UserInsertDto)
    {
        var User = _mapper.Map<User>(UserInsertDto);
        return await _UserRepository.AddUserAsync(User);
    }

    public async Task<Response<string>> DeleteAsync(int UserId)
    {
        return await _UserRepository.DeleteAsync(UserId);
    }

    public Task<Response<List<UserGetDto>>> GetAllUserAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Response<List<UserGetDto>>> GetAllUsersAsync()
    {
        var Users = await _UserRepository.GetAllUsersAsync();
        return _mapper.Map<Response<List<UserGetDto>>>(Users);
    }

    public async Task<Response<UserGetDto>> GetUserByIdAsync(int UserId)
    {
        var User = await _UserRepository.GetUserByIdAsync(UserId);
        return _mapper.Map<Response<UserGetDto>>(User);
    }

    public async Task<Response<string>> UpdateAsync(int UserId,UserUpdateDto UserUpdateDto)
    {
        var User = _mapper.Map<User>(UserUpdateDto); 
        return await _UserRepository.UpdateAsync(UserId,User);
    }
}