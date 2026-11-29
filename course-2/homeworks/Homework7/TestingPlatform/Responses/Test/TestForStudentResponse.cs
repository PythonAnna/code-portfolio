using TestingPlatform.Domain.Enum;

namespace TestingPlatform.API.Responses.Test
{
    public class TestForStudentResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public TestType Type { get; set; }
        public DateTime PublishedAt { get; set; }
        public DateTime Deadline { get; set; }
        public int? DurationMinutes { get; set; }
    }
}
