namespace Online_sınav_platformu.ViewModels
{
    public class TakeExamModel
    {
        public int SessionId { get; set; }
        public int ExamId { get; set; }
        public string ExamTitle { get; set; } = string.Empty;
        public string? CourseName { get; set; }
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public int PassScore { get; set; }
        public int RemainingSeconds { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? ProctorNote { get; set; }

        public List<TakeQuestionModel> Questions { get; set; } = new();
    }
}
