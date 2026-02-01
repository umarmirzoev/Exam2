namespace Application.Interfaces.Services;

public interface ICourseAccessService
{
    Task<Response<string>> AddCourseAccessAsync(CourseAccessInsertDto courseaccessInsertDto);
    Task<Response<string>> DeleteAsync(int courseaccessid);
    Task<Response<List<CourseAccessGetDto>>> GetAllAsync();
    Task<Response<CourseAccessGetDto>> GetByIdAsync(int courseid);
    Task<Response<string>> SetPublishAsync(int id, bool isPublished);
    Task<Response<string>> UpdateAsync(int courseaccessid, CourseAccessUpdateDto courseaccessUpdateDto);
}

