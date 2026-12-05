using ZekoPlatform.Models;

namespace ZekoPlatform.Repository
{
    public interface IStudentRepository
    {
        IEnumerable<Exams> GetAvailableExams(string grade);

        Exams? GetExamForStudent(int examId);

        bool HasStudentAttempted(int examId, string username);
    }
}
