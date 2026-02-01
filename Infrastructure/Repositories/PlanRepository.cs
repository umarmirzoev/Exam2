using System.Net;
using Microsoft.Extensions.Logging;
using Dapper;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Infrastructure.Repositories;

public class PlanRepository(ApplicationDBContext applicationDBContext,ILogger<PlanRepository> logger) : IPlanRepository
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<PlanRepository> _logger = logger;

    public async Task<Response<string>> AddPlanAsync(Plan Plan)
    {
        try
        {
            _context.Plans.Add(Plan);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Plan was added successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> SoftDeleteAsync(int PlanId)
    {
        try
        {
            var delete = await _context.Plans.FindAsync(PlanId);
            delete.IsActive = false;
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Plan was soft deleted successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<List<Plan>>> GetAllPlansAsync()
    {
        var result = await _context.Plans.ToListAsync();
        return new Response<List<Plan>>(HttpStatusCode.OK,"ok",result);
    }

    public async Task<Response<Plan>> GetPlanByIdAsync(int PlanId)
    {
        try
        {
            var res = await _context.Plans.FindAsync(PlanId);
            return new Response<Plan>(HttpStatusCode.OK,"The data that you were searching for:",res);
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<Plan>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(int PlanId,Plan Plan)
    {
        try
        {
            await _context.Plans.FindAsync(PlanId);
            _context.Update(Plan);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Plan was updated successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }


}