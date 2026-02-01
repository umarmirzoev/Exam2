using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController(IUserService service) : ControllerBase
{
    [HttpGet]
    public async Task<Response<List<UserGetDto>>> GetAllAsync()
    {

        return await service.GetAllUserAsync();
    }

    [HttpGet("{id}")]
    public async Task<Response<UserGetDto>> GetByIdAsync(int id)
    {

        return await service.GetUserByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(UserInsertDto dto)
    {

        return await service.AddUserAsync(dto);
    }

    [HttpPut("{id}")]
    public async Task<Response<string>> UpdateAsync(int id, UserUpdateDto dto)
    {

        return await service.UpdateAsync(id, dto);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteAsync(int id)
    {

        return await service.DeleteAsync(id);
    }
}
