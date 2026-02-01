namespace Infrastructure.Repositories;

public interface ICourseAccessRepository
{
    Task<Response<string>> AddCourseAccessAsync(CourseAccessInsertDto courseaccessInsertDto);
    Task<Response<string>> DeleteAsync(int courseaccessid);
    Task<Response<List<CourseGetDto>>> GetAllAsync();
    Task<Response<CourseAccessGetDto>> GetByIdAsync(int courseid);
    Task<Response<string>> UpdateAsync(int courseaccessid, CourseAccessUpdateDto courseaccessUpdateDto);
}

