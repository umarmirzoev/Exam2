using AutoMapper;
using Infrastructure.Repositories;
using Application.Interfaces.Services;

public class CourseService( IMapper mapper,ICourseRepository courseRepository) : ICourseService
{
    private readonly ICourseRepository _courseRepository = courseRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<Response<string>> AddCourseAsync(CourseInsertDto dto)
    {
        var course = _mapper.Map<Course>(dto);
        return await _courseRepository.AddAsync(course);
    }

    public async Task<Response<string>> DeleteAsync(int courseId)
    {
        return await _courseRepository.DeleteAsync(courseId);
    }

    public async Task<Response<List<CourseGetDto>>> GetAllCoursesAsync()
    {
        var courses = await _courseRepository.GetAllAsync();
        return _mapper.Map<Response<List<CourseGetDto>>>(courses);
    }

    public async Task<Response<CourseGetDto>> GetCourseByIdAsync(int courseId)
    {
        var course = await _courseRepository.GetByIdAsync(courseId);
        return _mapper.Map<Response<CourseGetDto>>(course);
    }

    public async Task<Response<string>> UpdateAsync(int courseId, CourseUpdateDto dto)
    {
        var course = _mapper.Map<Course>(dto);
        return await _courseRepository.UpdateAsync(courseId, course);
    }

    public async Task<Response<string>> PublishAsync(int courseId)
    {
        return await _courseRepository.PublishAsync(courseId);
    }

    public Task<Response<CourseGetDto>> GetByIdAsync(int courseid)
    {
        throw new NotImplementedException();
    }

    public Task<Response<List<CourseGetDto>>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<Response<string>> PublishAsync(int courseId, bool isPublished)
    {
        throw new NotImplementedException();
    }
}
