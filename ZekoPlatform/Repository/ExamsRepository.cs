using Microsoft.EntityFrameworkCore;
using ZekoPlatform.Models;

namespace ZekoPlatform.Repository
{
    public class ExamsRepository : IExamsRepository
    {
        private readonly DataBase dataBase;

        public ExamsRepository(DataBase dataBase)
        {
            this.dataBase = dataBase;
        }

        // Get all exams
        public IEnumerable<Exams> GetAllExams()
        {
            return dataBase.Exams
                .AsNoTracking()
                .ToList();
        }

        // Get exam by id
        public Exams? GetExamById(int id)
        {
            return dataBase.Exams
                .Include(e => e.Questions)
                    .ThenInclude(q => q.Choices)
                .FirstOrDefault(e => e.Id == id);
        }

        // Add exam
        public void AddExam(Exams exam)
        {
            dataBase.Exams.Add(exam);
        }
        public List<ExamAttempts> GetExamAttempts(int examId)
        {
            return dataBase.ExamAttempts
                .Where(a => a.ExamId == examId && a.IsSubmitted)
                .OrderByDescending(a => a.SubmittedAt)
                .ToList();
        }
        // Edit exam
        public void EditExam(Exams exam)
        {
            dataBase.Exams.Update(exam);
        }

        // Delete exam
        public void DeleteExam(int id)
        {
            var exam = GetExamById(id);

            if (exam != null)
            {
                dataBase.Exams.Remove(exam);
            }
        }

        // Save changes
        public void Save()
        {
            dataBase.SaveChanges();
        }
    }
}