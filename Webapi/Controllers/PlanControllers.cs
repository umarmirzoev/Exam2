using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/users")]
public class PlanController(IPlanService service) : ControllerBase
{
    [HttpGet]
    public async Task<Response<List<PlanGetDto>>> GetAllAsync()
    {

        return await service.GetAllAsync();
    }

    [HttpGet("{id}")]
    public async Task<Response<PlanGetDto>> GetByIdAsync(int id)
    {

        return await service.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(PlanInsertDto planInsertDto)
    {

        return await service.AddPlanAsync(planInsertDto);
    }

    [HttpPut("{id}")]
    public async Task<Response<string>> UpdateAsync(int id, PlanUpdateDto planUpdateDto)
    {

        return await service.UpdateAsync(id, planUpdateDto);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteAsync(int id)
    {

        return await service.DeleteAsync(id);
    }
}
