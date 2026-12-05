using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ZekoPlatform.Models;
using ZekoPlatform.Repository;
using ZekoPlatform.ViewModels;


namespace ZekoPlatform.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class ExamsController : Controller
    {
        private readonly IExamsRepository examsRepository;

        public ExamsController(IExamsRepository examsRepository)
        {
            this.examsRepository = examsRepository;
        }

        // GET: Exams
        public IActionResult Index()
        {
            var exams = examsRepository.GetAllExams();
            return View(exams);
        }

        // GET: Exams/Details/5
        public IActionResult Details(int id)
        {
            var exam = examsRepository.GetExamById(id);

            if (exam == null)
                return NotFound();

            return View(exam);
        }

        // GET: Exams/Create
        public IActionResult createExam()
        {
            return View(new CreateExamViewModel());
        }

        // POST: Exams/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateExamViewModel model)
        {
            if (model.End <= model.Start)
            {
                ModelState.AddModelError(
                    nameof(model.End),
                    "End time must be after start time."
                );
            }

            if (model.Questions.Count != model.NumberOfQuestions)
            {
                ModelState.AddModelError(
                    nameof(model.NumberOfQuestions),
                    "Number of questions must match the added questions."
                );
            }

            foreach (var question in model.Questions)
            {
                if (question.Choices.Count != 4 ||
                    question.Choices.Any(string.IsNullOrWhiteSpace))
                {
                    ModelState.AddModelError(
                        nameof(model.Questions),
                        "Every question must have four choices."
                    );
                    break;
                }

                if (question.CorrectChoiceIndex < 0 ||
                    question.CorrectChoiceIndex > 3)
                {
                    ModelState.AddModelError(
                        nameof(model.Questions),
                        "Select one correct answer for every question."
                    );
                    break;
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            var exam = new Exams
            {
                Name = model.Name,
                Grade = model.Grade,
                NumberOfQuestions = model.NumberOfQuestions,
                Start = model.Start,
                End = model.End,
                TeacherUsername = User.Identity?.Name ?? "",

                Questions = model.Questions.Select((q, index) =>
                    new Questions
                    {
                        QuestionText = q.QuestionText,
                        Degree = q.Degree,
                        Order = index + 1,

                        Choices = q.Choices.Select((choice, choiceIndex) =>
                            new Choices
                            {
                                ChoiceText = choice,
                                IsCorrect = choiceIndex == q.CorrectChoiceIndex
                            }).ToList()

                    }).ToList()
            };

            examsRepository.AddExam(exam);
            examsRepository.Save();

            return RedirectToAction(nameof(Index));
        }




        [HttpGet]
        public IActionResult Edit(int id)
        {
            var exam = examsRepository.GetExamById(id);

            if (exam == null)
            {
                return NotFound();
            }

            var model = new CreateExamViewModel
            {
                Id = exam.Id,
                Name = exam.Name,
                Grade = exam.Grade,
                NumberOfQuestions = exam.NumberOfQuestions,
                Start = exam.Start,
                End = exam.End,

                Questions = exam.Questions.Select(q => new CreateQuestionViewModel
                {
                    QuestionText = q.QuestionText,
                    Degree = q.Degree,

                    Choices = q.Choices
                        .OrderBy(c => c.Id)
                        .Select(c => c.ChoiceText)
                        .ToList(),

                    CorrectChoiceIndex = q.Choices
                        .OrderBy(c => c.Id)
                        .ToList()
                        .FindIndex(c => c.IsCorrect)
                }).ToList()
            };

            return View(model);
        }

        // POST: Exams/Edit/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(int id, CreateExamViewModel model)
        {
            if (id != model.Id)
                return BadRequest();

            var existingExam = examsRepository.GetExamById(id);

            if (existingExam == null)
                return NotFound();

            // Validate exam dates
            if (model.End <= model.Start)
            {
                ModelState.AddModelError(
                    nameof(model.End),
                    "End time must be after start time."
                );
            }

            // Validate questions
            if (model.Questions == null || !model.Questions.Any())
            {
                ModelState.AddModelError(
                    nameof(model.Questions),
                    "The exam must contain at least one question."
                );
            }
            else
            {
                for (int i = 0; i < model.Questions.Count; i++)
                {
                    var question = model.Questions[i];

                    if (string.IsNullOrWhiteSpace(question.QuestionText))
                    {
                        ModelState.AddModelError(
                            $"Questions[{i}].QuestionText",
                            "Question text is required."
                        );
                    }

                    if (question.Choices == null ||
                        question.Choices.Count != 4 ||
                        question.Choices.Any(string.IsNullOrWhiteSpace))
                    {
                        ModelState.AddModelError(
                            $"Questions[{i}].Choices",
                            "Each question must have four choices."
                        );
                    }

                    if (question.CorrectChoiceIndex < 0 ||
                        question.CorrectChoiceIndex > 3)
                    {
                        ModelState.AddModelError(
                            $"Questions[{i}].CorrectChoiceIndex",
                            "Select the correct answer."
                        );
                    }
                }
            }

            if (!ModelState.IsValid)
                return View("Edit", model);

            // Update exam information
            existingExam.Name = model.Name;
            existingExam.Grade = model.Grade;
            existingExam.NumberOfQuestions = model.Questions.Count;
            existingExam.Start = model.Start;
            existingExam.End = model.End;

            examsRepository.EditExam(existingExam);
            examsRepository.Save();

            return RedirectToAction(nameof(Index));
        }


        // GET: Exams/Delete/5
        public IActionResult Delete(int id)
        {
            var exam = examsRepository.GetExamById(id);

            if (exam == null)
                return NotFound();

            return View(exam);
        }

        // POST: Exams/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var exam = examsRepository.GetExamById(id);

            if (exam == null)
                return NotFound();

            examsRepository.DeleteExam(id);
            examsRepository.Save();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Results(int id)
        {
            var exam = examsRepository.GetExamById(id);

            if (exam == null)
                return NotFound();

            var attempts = examsRepository.GetExamAttempts(id);

            ViewBag.ExamName = exam.Name;
            ViewBag.TotalDegree = exam.NumberOfQuestions;

            return View(attempts);
        }
    }
}