using System.Net;
using Microsoft.Extensions.Logging;
using AutoMapper;
using Infrastructure.Repositories;
using Application.Interfaces.Services;

public class PlanService(IMapper mapper,IPlanRepository PlanRepository) : IPlanService
{
    private readonly IPlanRepository _PlanRepository = PlanRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<Response<string>> AddPlanAsync(PlanInsertDto PlanInsertDto)
    {
        var Plan = _mapper.Map<Plan>(PlanInsertDto);
        return await _PlanRepository.AddPlanAsync(Plan);
    }

    public async Task<Response<string>> SoftDeleteAsync(int PlanId)
    {
        return await _PlanRepository.SoftDeleteAsync(PlanId);
    }

    public async Task<Response<List<PlanGetDto>>> GetAllPlansAsync()
    {
        var Plans = await _PlanRepository.GetAllPlansAsync();
        return _mapper.Map<Response<List<PlanGetDto>>>(Plans);
    }

    public async Task<Response<PlanGetDto>> GetPlanByIdAsync(int PlanId)
    {
        var Plan = await _PlanRepository.GetPlanByIdAsync(PlanId);
        return _mapper.Map<Response<PlanGetDto>>(Plan);
    }

    public async Task<Response<string>> UpdateAsync(int PlanId,PlanUpdateDto PlanUpdateDto)
    {
        var Plan = _mapper.Map<Plan>(PlanUpdateDto); 
        return await _PlanRepository.UpdateAsync(PlanId,Plan);
    }
}