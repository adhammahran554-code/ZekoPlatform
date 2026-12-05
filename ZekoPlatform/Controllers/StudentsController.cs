
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZekoPlatform.Models;
using ZekoPlatform.Repository;
using ZekoPlatform.ViewModels;

[Authorize]
public class StudentsController : Controller
{
    private readonly IStudentRepository _studentRepository;
    private readonly UserManager<Accounts> _userManager;
    private readonly DataBase _context;

    public StudentsController(
        IStudentRepository studentRepository,
        UserManager<Accounts> userManager,
        DataBase context)
    {
        _studentRepository = studentRepository;
        _userManager = userManager;
        _context = context;
    }

    // Show exams for the student's grade
    public async Task<IActionResult> Index()
    {
        var currentStudent = await _userManager.GetUserAsync(User);

        if (currentStudent == null)
            return Challenge();

        var exams = _studentRepository
            .GetAvailableExams(currentStudent.Grade);

        return View(exams);
    }

    // Start exam
    [HttpGet]
    public async Task<IActionResult> StartExam(int id)
    {
        var student = await _userManager.GetUserAsync(User);

        if (student == null)
            return Challenge();

        var exam = await _context.Exams
            .Include(e => e.Questions)
                .ThenInclude(q => q.Choices)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (exam == null)
            return NotFound();

        // Check student's grade
        if (exam.Grade != student.Grade)
            return Forbid();

        // Check exam time
        var now = DateTime.Now;

        if (now < exam.Start || now > exam.End)
            return BadRequest("This exam is not available now.");

        var username = await _userManager.GetUserNameAsync(student);

        // Check if student already attempted this exam
        var existingAttempt = await _context.ExamAttempts
            .AnyAsync(a =>
                a.ExamId == exam.Id &&
                a.StudentUsername == username);

        if (existingAttempt)
            return BadRequest("You have already attempted this exam.");

        // Create a new attempt
        var attempt = new ExamAttempts
        {
            ExamId = exam.Id,
            StudentUsername = username!,

            StudentName = student.name,
            ExamName = exam.Name,
            Grade = student.Grade,

            StartedAt = DateTime.Now,
            IsSubmitted = false,
            Degree = 0
        };

        _context.ExamAttempts.Add(attempt);

        await _context.SaveChangesAsync();

        // Prepare exam view model
        var model = new SolveExamViewModel
        {
            AttemptId = attempt.Id,
            ExamName = exam.Name,
            Grade = exam.Grade,

            RemainingSeconds = Math.Max(
         0,
         (int)Math.Ceiling((exam.End - DateTime.Now).TotalSeconds)
     ),

            Questions = exam.Questions
         .OrderBy(q => q.Order)
         .Select(q => new SolveQuestionViewModel
         {
             Id = q.Id,
             QuestionText = q.QuestionText,

             Choices = q.Choices.Select(c => new SolveChoiceViewModel
             {
                 Id = c.Id,
                 ChoiceText = c.ChoiceText
             }).ToList()
         }).ToList()
        };

        return View(model);
    }

    // Submit exam

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SubmitExam(SubmitExamViewModel model)
    {
        var student = await _userManager.GetUserAsync(User);

        if (student == null)
            return Challenge();

        var username = await _userManager.GetUserNameAsync(student);

        var attempt = await _context.ExamAttempts
            .Include(a => a.Exam)
                .ThenInclude(e => e!.Questions)
                    .ThenInclude(q => q.Choices)
            .Include(a => a.StudentAnswers)
            .FirstOrDefaultAsync(a =>
                a.Id == model.AttemptId &&
                a.StudentUsername == username);

        if (attempt == null)
            return NotFound();

        var exam = attempt.Exam!;

        // If already submitted, show the saved result.
        if (!attempt.IsSubmitted)
        {
            var now = DateTime.Now;

            if (now > exam.End)
            {
                // Allow automatic submission after the deadline.
                // Do not accept submissions before the exam starts.
            }
            else if (now < exam.Start)
            {
                return BadRequest("The exam has not started yet.");
            }

            if (student.Grade != exam.Grade)
                return Forbid();

            var questions = exam.Questions.ToList();

            var submittedAnswers = model.Answers
                ?? new List<StudentAnswerInputViewModel>();

            // Reject answers for questions outside this exam
            // and duplicate question entries.
            if (submittedAnswers.Any(a =>
                    !questions.Any(q => q.Id == a.QuestionId)) ||
                submittedAnswers
                    .GroupBy(a => a.QuestionId)
                    .Any(g => g.Count() > 1))
            {
                return BadRequest("Invalid exam answers.");
            }

            int totalDegree = 0;

            foreach (var question in questions)
            {
                var answer = submittedAnswers
                    .FirstOrDefault(a => a.QuestionId == question.Id);

                var selectedChoice = answer?.ChoiceId == null
                    ? null
                    : question.Choices.FirstOrDefault(c =>
                        c.Id == answer.ChoiceId.Value);

                // A selected choice must belong to this question.
                if (answer?.ChoiceId != null && selectedChoice == null)
                    return BadRequest("Invalid choice.");

                bool isCorrect =
                    selectedChoice != null && selectedChoice.IsCorrect;

                int earnedDegree =
                    isCorrect ? question.Degree : 0;

                totalDegree += earnedDegree;

                _context.StudentAnswers.Add(new StudentAnswers
                {
                    ExamAttemptId = attempt.Id,
                    QuestionId = question.Id,
                    ChoiceId = selectedChoice?.Id,
                    IsCorrect = isCorrect,
                    EarnedDegree = earnedDegree
                });
            }

            attempt.Degree = totalDegree;
            attempt.IsSubmitted = true;
            attempt.SubmittedAt = now;

            await _context.SaveChangesAsync();
        }

        // Build the result for the SAME StartExam view.
        var savedAnswers = await _context.StudentAnswers
            .Where(a => a.ExamAttemptId == attempt.Id)
            .ToListAsync();

        var resultModel = new SolveExamViewModel
        {
            AttemptId = attempt.Id,
            ExamName = exam.Name,
            Grade = attempt.Grade,
            IsSubmitted = true,
            Degree = attempt.Degree,

            TotalDegree = exam.Questions.Sum(q => q.Degree),

            Questions = exam.Questions
                .OrderBy(q => q.Order)
                .Select(q =>
                {
                    var savedAnswer = savedAnswers
                        .FirstOrDefault(a => a.QuestionId == q.Id);

                    return new SolveQuestionViewModel
                    {
                        Id = q.Id,
                        QuestionText = q.QuestionText,
                        Degree = q.Degree,
                        EarnedDegree = savedAnswer?.EarnedDegree ?? 0,

                        Choices = q.Choices.Select(c =>
                            new SolveChoiceViewModel
                            {
                                Id = c.Id,
                                ChoiceText = c.ChoiceText,
                                IsCorrect = c.IsCorrect,
                                IsSelected =
                                    savedAnswer?.ChoiceId == c.Id
                            }).ToList()
                    };
                }).ToList()
        };

        return View("StartExam", resultModel);
    }

}
