using System.ComponentModel.DataAnnotations;

namespace ZekoPlatform.Models
{
    public class ExamAttempts
    {
        public int Id { get; set; }

        [Required]
        public int ExamId { get; set; }

        [Required]
        public string StudentUsername { get; set; } = string.Empty;

        public int Degree { get; set; }

        public DateTime StartedAt { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public bool IsSubmitted { get; set; }

        public Exams? Exam { get; set; }
        public string StudentName { get; set; } = "";
        public string ExamName { get; set; } = "";
        public string Grade { get; set; } = "";
        public ICollection<StudentAnswers> StudentAnswers { get; set; }
            = new List<StudentAnswers>();
    }
}