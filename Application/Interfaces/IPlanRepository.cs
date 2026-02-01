namespace Infrastructure.Repositories;

public interface IPlanRepository
{
    Task<Response<string>> AddPlanAsync(PlanInsertDto planInsertDto);
    Task<Response<PlanGetDto>> GetByIdAsync(int planid);
    Task<Response<List<PlanGetDto>>> GetAllAsync();
    Task<Response<string>> UpdateAsync(int id, PlanUpdateDto planUpdateDto);
    Task<Response<string>> ToggleAsync(int planId);
     Task<Response<string>> DeleteAsync(int planid);
}
