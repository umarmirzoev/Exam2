using Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/users")]
public class CourseAccessController(ICourseAccessService service) : ControllerBase
{
    [HttpGet]
    public async Task<Response<List<CourseAccessGetDto>>> GetAllAsync()
    {

        return await service.GetAllAsync();
    }

    [HttpGet("{id}")]
    public async Task<Response<CourseAccessGetDto>> GetByIdAsync(int id)
    {

        return await service.GetByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> AddAsync(CourseAccessInsertDto  courseAccessInsertDto)
    {

        return await service.AddCourseAccessAsync(courseAccessInsertDto);
    }

    [HttpPut("{id}")]
    public async Task<Response<string>> UpdateAsync(int id, CourseAccessUpdateDto courseAccessUpdateDto)
    {

        return await service.UpdateAsync(id, courseAccessUpdateDto);
    }

    [HttpDelete("{id}")]
    public async Task<Response<string>> DeleteAsync(int id)
    {

        return await service.DeleteAsync(id);
    }


    [HttpPatch("{id}/publish")]
    public async Task<Response<string>> PublishAsync(int id, bool isPublished)
    {

        return await service.SetPublishAsync(id, isPublished);
    }

}