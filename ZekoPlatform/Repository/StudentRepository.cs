using Microsoft.EntityFrameworkCore;
using ZekoPlatform.Models;

namespace ZekoPlatform.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly DataBase database;
        public StudentRepository(DataBase database)
        {
            this.database = database;
        }
        public IEnumerable<Exams> GetAvailableExams(string grade)
        {
            return database.Exams
                .Include(e => e.Questions)
                .Include(e => e.ExamAttempts)
                .Where(e => e.Grade == grade)
                .ToList();
        }

        public Exams? GetExamForStudent(int examId)
        {
            return database.Exams
                .Include(e => e.Questions)
                    .ThenInclude(q => q.Choices)
                .FirstOrDefault(e => e.Id == examId);
        }

        public bool HasStudentAttempted(int examId, string username)
        {
            return database.ExamAttempts.Any(a =>
                a.ExamId == examId &&
                a.StudentUsername == username);
        }

    }
}
