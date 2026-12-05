using System.ComponentModel.DataAnnotations;

namespace ZekoPlatform.Models
{
    public class Questions
    {
        public int Id { get; set; }

        [Required]
        public int ExamId { get; set; }

        [Required]
        public string QuestionText { get; set; } = string.Empty;

        [Range(1, 100)]
        public int Degree { get; set; }

        public int Order { get; set; }

        public Exams? Exam { get; set; }

        public ICollection<Choices> Choices { get; set; }
            = new List<Choices>();
    }
}


