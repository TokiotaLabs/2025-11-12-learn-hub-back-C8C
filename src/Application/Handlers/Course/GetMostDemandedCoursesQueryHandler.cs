using AutoMapper;
using LearnHub.Back.Application.DTOs;
using LearnHub.Back.Infrastructure;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace LearnHub.Back.Application.Handlers.Course
{
    public class GetMostDemandedCoursesQueryHandler : IRequestHandler<GetMostDemandedCoursesQuery, List<PopularCourseDto>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public GetMostDemandedCoursesQueryHandler(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<PopularCourseDto>> Handle(GetMostDemandedCoursesQuery request, CancellationToken cancellationToken)
        {
            var coursesWithDemand = await _context.Courses
                .Include(c => c.Instructor)
                .Include(c => c.Enrollments)
                .Select(c => new
                {
                    Course = c,
                    EnrollmentCount = c.Enrollments.Count(e => e.Status == "Approved")
                })
                .OrderByDescending(x => x.EnrollmentCount)
                .Take(request.TopCount)
                .ToListAsync(cancellationToken);

            var result = coursesWithDemand.Select(x =>
            {
                var dto = _mapper.Map<PopularCourseDto>(x.Course);
                dto.EnrollmentCount = x.EnrollmentCount;
                return dto;
            }).ToList();

            return result;
        }
    }
}
