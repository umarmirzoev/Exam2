using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Repositories;

public class CourseRepository( ApplicationDBContext applicationDBContext,ILogger<CourseRepository> logger) : ICourseRepository
{
    private readonly ApplicationDBContext _context = applicationDBContext;
    private readonly ILogger<CourseRepository> _logger = logger;

    public async Task<Response<string>> AddAsync(Course course)
    {
        try
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return new Response<string>(HttpStatusCode.OK, "Course was added successfully");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public Task<Response<string>> AddCourseAsync(CourseInsertDto courseInsertDto)
    {
        throw new NotImplementedException();
    }

    public async Task<Response<string>> DeleteAsync(int courseId)
    {
        try
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
                return new Response<string>(HttpStatusCode.NotFound, "Course not found");

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Course was deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public async Task<Response<List<Course>>> GetAllAsync()
    {
        var result = await _context.Courses.ToListAsync();
        return new Response<List<Course>>(HttpStatusCode.OK, "ok", result);
    }

    public async Task<Response<Course>> GetByIdAsync(int courseId)
    {
        try
        {
            var course = await _context.Courses.FindAsync(courseId);
            return new Response<Course>(
                HttpStatusCode.OK,
                "The data that you were searching for:",
                course
            );
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<Course>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

    public Task<Response<string>> PublishAsync(int courseId, bool IsPublished)
    {
        throw new NotImplementedException();
    }

    public async Task<Response<string>> UpdateAsync(int courseId, CourseUpdateDto courseUpdateDto)
    {
        try
        {
            var existing = await _context.Courses.FindAsync(courseId);
            if (existing == null)
                return new Response<string>(HttpStatusCode.NotFound, "Course not found");

            _context.Entry(existing).CurrentValues.SetValues(course);
            await _context.SaveChangesAsync();

            return new Response<string>(HttpStatusCode.OK, "Course was updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex.Message);
            return new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error");
        }
    }

}
