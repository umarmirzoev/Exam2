namespace Infrastructure.Repositories;

public interface ICourseRepository
{
    Task<Response<string>> AddCourseAsync(CourseInsertDto courseInsertDto);
    Task<Response<CourseAccessGetDto>> GetByIdAsync(int courseid);
    Task<Response<List<CourseAccessGetDto>>> GetAllAsync();
    Task<Response<string>> UpdateAsync(int courseid, CourseUpdateDto courseUpdateDto);
    Task<Response<string>> PublishAsync(int courseId, bool IsPublished);
    Task<Response<string>> DeleteAsync(int courseid);
 
}
