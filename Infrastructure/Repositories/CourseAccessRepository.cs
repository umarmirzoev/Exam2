using System.Net;
using Microsoft.Extensions.Logging;
using Dapper;
using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Infrastructure.Repositories;

public class CourseAccessRepository(ApplicationDBContext applicationDBContext,ILogger<CourseAccessRepository> logger) : ICourseAccessRepository
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<CourseAccessRepository> _logger = logger;

    public async Task<Response<string>>  AddCourseAccessAsync(CourseAccess CourseAccess)
    {
        try
        {
            _context.CourseAccesses.Add(CourseAccess);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "CourseAccess was added successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> DeleteAsync(int CourseAccessId)
    {
        try
        {
            var delete = await _context.CourseAccesses.FindAsync(CourseAccessId);
            delete.IsActive = false;
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "CourseAccess was soft deleted successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<List<CourseAccess>>> GetAllAsync()
    {
        var result = await _context.CourseAccesses.ToListAsync();
        return new Response<List<CourseAccess>>(HttpStatusCode.OK,"ok",result);
    }

    public async Task<Response<CourseAccess>> GetByIdAsync(int CourseAccessId)
    {
        try
        {
            var res = await _context.CourseAccesses.FindAsync(CourseAccessId);
            return new Response<CourseAccess>(HttpStatusCode.OK,"The data that you were searching for:",res);
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<CourseAccess>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<string>> UpdateAsync(int CourseAccessId,CourseAccess CourseAccess)
    {
        try
        {
            await _context.CourseAccesses.FindAsync(CourseAccessId);
            _context.Update(CourseAccess);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "CourseAccess was updated successfully");
        }
        catch(Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }


}