using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/users")]
public class CourseController(ICourseService service) : ControllerBase
{
    [HttpGet]
    public async Task<Response<List<CourseGetDto>>> GetAllAsync()
    {

        return await service.GetAllAsync();
    }

    [HttpGet("{id}")]
    public async Task<Response<CourseGetDto>> GetByIdAsync(int id)
    {

        return await service.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(CourseInsertDto courseInsertDto)
    {

        return await service.AddCourseAsync(courseInsertDto);
    }

    [HttpPut("{id}")]
    public async Task<Response<string>> UpdateAsync(int id, CourseUpdateDto courseUpdateDto)
    {

        return await service.UpdateAsync(id, courseUpdateDto);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteAsync(int id)
    {

        return await service.DeleteAsync(id);
    }

    [HttpPatch("{id}/publish")]
    public async Task<Response<string>> PublishAsync(int id, bool isPublished)
    {

        return await service.PublishAsync(id, isPublished);
    }
 
}