using MediatR;
using LearnHub.Back.Application.DTOs;

namespace LearnHub.Back.Application.Handlers.Course
{
    public class GetMostDemandedCoursesQuery : IRequest<List<PopularCourseDto>>
    {
        /// <summary>
        /// Number of top courses to return
        /// </summary>
        public int TopCount { get; set; } = 10;
    }
}
