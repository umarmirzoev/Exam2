using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/users")]
public class SubscriptionController(ISubscriptionSercvice service) : ControllerBase
{
    [HttpGet]
    public async Task<Response<List<SubscriptionGetDto>>> GetAllAsync()
    {

        return await service. GetAllSubscriptionAsync();
    }

    [HttpGet("{id}")]
    public async Task<Response<SubscriptionGetDto>> GetByIdAsync(int id)
    {

        return await service. GetSubscriptionByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(SubscriptionInsertDto subscriptionInsertDto)
    {

        return await service.AddSubscriptionAsync(subscriptionInsertDto);
    }

    [HttpPut("{id}")]
    public async Task<Response<string>> UpdateAsync(int id, SubscriptionUpdateDto subscriptionUpdateDto)
    {

        return await service.UpdateAsync(id, subscriptionUpdateDto);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteAsync(int id)
    {

        return await service.DeleteAsync(id);
    }
}
