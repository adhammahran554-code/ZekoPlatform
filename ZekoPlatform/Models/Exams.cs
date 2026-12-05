using System.ComponentModel.DataAnnotations;

namespace ZekoPlatform.Models
{
    public class Exams
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Grade { get; set; } = string.Empty;

        [Required]
        public string TeacherUsername { get; set; } = string.Empty;

        [Range(1, 1000)]
        public int NumberOfQuestions { get; set; }

        [Required]
        public DateTime Start { get; set; }

        [Required]
        public DateTime End { get; set; }

        public ICollection<Questions> Questions { get; set; }
            = new List<Questions>();

        public ICollection<ExamAttempts> ExamAttempts { get; set; }
            = new List<ExamAttempts>();
    }
}