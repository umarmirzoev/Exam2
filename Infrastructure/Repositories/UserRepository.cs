using System.Net;
using Microsoft.Extensions.Logging;
using Dapper;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Infrastructure.Repositories;

public class UserRepository(ApplicationDBContext applicationDBContext,ILogger<UserRepository> logger) : IUserRepository
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<UserRepository> _logger = logger;

    public async Task<Response<string>> AddUserAsync(User User)
    {
        try
        {
            _context.Users.Add(User);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "User was added successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public Task<Response<string>> AddUserAsync(UserInsertDto userInsertDto)
    {
        throw new NotImplementedException();
    }

    public async Task<Response<string>> DeleteAsync(int UserId)
    {
        try
        {
            var delete = await _context.Users.FindAsync(UserId);
            _context.RemoveRange(delete);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "User was deleted successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public Task<Response<List<UserGetDto>>> GetAllUserAsync()
    {
        throw new NotImplementedException();
    }

    public async Task<Response<List<User>>> GetAllUsersAsync()
    {
        var result = await _context.Users.ToListAsync();
        return new Response<List<User>>(HttpStatusCode.OK,"ok",result);
    }

    public async Task<Response<User>> GetUserByIdAsync(int UserId)
    {
        try
        {
            var res = await _context.Users.FindAsync(UserId);
            return new Response<User>(HttpStatusCode.OK,"The data that you were searching for:",res);
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<User>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(int UserId,User User)
    {
        try
        {
            await _context.Users.FindAsync(UserId);
            _context.Update(User);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "User was updated successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public Task<Response<string>> UpdateAsync(int userId, UserUpdateDto userUpdateDto)
    {
        throw new NotImplementedException();
    }

    Task<Response<UserGetDto>> IUserRepository.GetUserByIdAsync(int userId)
    {
        throw new NotImplementedException();
    }
}