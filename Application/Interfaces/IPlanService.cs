namespace Application.Interfaces.Services;

public interface IPlanService
{
    Task<Response<string>> AddPlanAsync(PlanInsertDto planInsertDto);
    Task<Response<PlanGetDto>> GetByIdAsync(int planid);
    Task<Response<List<PlanGetDto>>> GetAllAsync();
    Task<Response<string>> UpdateAsync(int id, PlanUpdateDto planUpdateDto);
     Task<Response<string>> DeleteAsync(int planid);
}
