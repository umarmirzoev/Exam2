using System.Net;
using Microsoft.Extensions.Logging;
using AutoMapper;
using Infrastructure.Repositories;
using Application.Interfaces.Services;

public class CourseAccessService(IMapper mapper,ICourseAccessRepository CourseAccessRepository) : ICourseAccessService
{
    private readonly ICourseAccessRepository _CourseAccessRepository = CourseAccessRepository;
    private readonly IMapper _mapper = mapper;

    public async Task<Response<string>> AddCourseAccessAsync(CourseAccessInsertDto CourseAccessInsertDto)
    {
        var CourseAccess = _mapper.Map<CourseAccess>(CourseAccessInsertDto);
        return await _CourseAccessRepository.AddCourseAccessAsync(CourseAccess);
    }

    public async Task<Response<string>> SoftDeleteAsync(int CourseAccessId)
    {
        return await _CourseAccessRepository.SoftDeleteAsync(CourseAccessId);
    }

    public async Task<Response<List<CourseAccessGetDto>>> GetAllCourseAccessesAsync()
    {
        var CourseAccesss = await _CourseAccessRepository.GetAllCourseAccessesAsync();
        return _mapper.Map<Response<List<CourseAccessGetDto>>>(CourseAccesss);
    }

    public async Task<Response<CourseAccessGetDto>> GetCourseAccessByIdAsync(int CourseAccessId)
    {
        var CourseAccess = await _CourseAccessRepository.GetCourseAccessByIdAsync(CourseAccessId);
        return _mapper.Map<Response<CourseAccessGetDto>>(CourseAccess);
    }

    public async Task<Response<string>> UpdateAsync(int CourseAccessId,CourseAccessUpdateDto CourseAccessUpdateDto)
    {
        var CourseAccess = _mapper.Map<CourseAccess>(CourseAccessUpdateDto); 
        return await _CourseAccessRepository.UpdateAsync(CourseAccessId,CourseAccess);
    }
}