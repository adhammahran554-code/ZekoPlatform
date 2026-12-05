using System.ComponentModel.DataAnnotations;

namespace ZekoPlatform.Models
{
    public class StudentAnswers
    {
        public int Id { get; set; }

        [Required]
        public int ExamAttemptId { get; set; }

        [Required]
        public int QuestionId { get; set; }

        public int? ChoiceId { get; set; }

        public bool IsCorrect { get; set; }

        public int EarnedDegree { get; set; }

        public ExamAttempts? ExamAttempt { get; set; }

        public Questions? Question { get; set; }

        public Choices? Choice { get; set; }
    }
}