using ZekoPlatform.Models;

namespace ZekoPlatform.Repository
{
    public interface IExamsRepository
    {
        // Get all exams
        IEnumerable<Exams> GetAllExams();

        // Get exam by id
        Exams? GetExamById(int id);
        List<ExamAttempts> GetExamAttempts(int examId);
        // Add new exam
        void AddExam(Exams exam);

        // Edit existing exam
        void EditExam(Exams exam);

        // Delete exam
        void DeleteExam(int id);

        // Save changes
        void Save();
    }
}