using LearnHub.Back.Domain;

namespace LearnHub.Back.Application.DTOs
{
    /// <summary>
    /// Represents a course with its demand metrics
    /// </summary>
    public class PopularCourseDto
    {
        /// <summary>
        /// Unique identifier of the course
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// Name of the course
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Detailed description of the course
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Start date of the course
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// End date of the course
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Duration of the course in hours
        /// </summary>
        public int Duration { get; set; }

        /// <summary>
        /// Price of the course
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Instructor identifier
        /// </summary>
        public Guid InstructorId { get; set; }

        /// <summary>
        /// Instructor information
        /// </summary>
        public Instructor Instructor { get; set; }

        /// <summary>
        /// Category of the course
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// Modality of the course (Online, In-person, Hybrid)
        /// </summary>
        public string Modality { get; set; }

        /// <summary>
        /// Number of approved enrollments for this course
        /// </summary>
        public int EnrollmentCount { get; set; }
    }
}
