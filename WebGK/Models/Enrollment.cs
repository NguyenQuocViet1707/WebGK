namespace WebGK.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        public string UserId { get; set; }
        public int CourseId { get; set; }

        public DateTime EnrollDate { get; set; }

        public Course? Course { get; set; }
    }
}
