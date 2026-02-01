namespace Application.Interfaces.Services;

public interface ICourseService
{
    Task<Response<string>> AddCourseAsync(CourseInsertDto courseInsertDto);
    Task<Response<CourseGetDto>> GetByIdAsync(int courseid);
    Task<Response<List<CourseGetDto>>> GetAllAsync();
    Task<Response<string>> UpdateAsync(int courseid, CourseUpdateDto courseUpdateDto);
    Task<Response<string>> PublishAsync(int courseId, bool isPublished);
    Task<Response<string>> DeleteAsync(int courseid);
 
}