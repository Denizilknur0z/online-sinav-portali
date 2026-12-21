using ExamPortal.Data;
using ExamPortal.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamPortal.Repositories
{
    public class ExamRepository
    {
        private readonly ApplicationDbContext _context;

        public ExamRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // if teacherId is set, only exams of that teacher's courses are returned
        public PagedList<Exam> GetList(string teacherId = null, string search = null, int page = 1)
        {
            var query = _context.Exams.Include(e => e.Course).Include(e => e.Questions).AsQueryable();
            if (teacherId != null)
            {
                query = query.Where(e => e.Course.TeacherId == teacherId);
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(e => e.Title.Contains(search) || e.Course.Name.Contains(search));
            }
            return PagedList<Exam>.Create(query.OrderByDescending(e => e.Id), page);
        }

        // Published exams assigned to the student
        public List<Exam> GetAssignedList(string studentId)
        {
            return _context.Exams.Include(e => e.Course).Include(e => e.Questions)
                .Where(e => e.IsActive && e.Assignments.Any(a => a.StudentId == studentId))
                .OrderBy(e => e.StartAt).ToList();
        }

        public Exam GetById(int id)
        {
            return _context.Exams.Include(e => e.Course).Include(e => e.Questions).FirstOrDefault(e => e.Id == id);
        }

        public bool HasAttempts(int examId)
        {
            return _context.Attempts.Any(a => a.ExamId == examId);
        }

        public bool IsAssigned(int examId, string studentId)
        {
            return _context.ExamAssignments.Any(a => a.ExamId == examId && a.StudentId == studentId);
        }

        public void Add(Exam model)
        {
            model.CreatedAt = DateTime.UtcNow;
            _context.Exams.Add(model);
            _context.SaveChanges();
        }

        // Copies an exam with its questions. The copy is an unpublished draft with no assignments or results.
        public Exam Copy(Exam source, string titleSuffix)
        {
            var copy = new Exam
            {
                CourseId = source.CourseId,
                Title = source.Title + titleSuffix,
                Description = source.Description,
                ExamType = source.ExamType,
                StartAt = source.StartAt,
                EndAt = source.EndAt,
                DurationMinutes = source.DurationMinutes,
                PassScore = source.PassScore,
                ShuffleOptions = source.ShuffleOptions,
                ShuffleQuestions = source.ShuffleQuestions,
                ShowCorrectAnswers = source.ShowCorrectAnswers,
                IsActive = false,
                ResultsPublished = false,
                CreatedAt = DateTime.UtcNow,
                Questions = source.Questions.Select(q => new Question
                {
                    Text = q.Text, OptionA = q.OptionA, OptionB = q.OptionB, OptionC = q.OptionC, OptionD = q.OptionD,
                    CorrectOption = q.CorrectOption, Points = q.Points
                }).ToList()
            };
            _context.Exams.Add(copy);
            _context.SaveChanges();
            return copy;
        }

        public void Update(Exam model)
        {
            // the model was loaded and updated in the controller (tracked), so saving is enough
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var exam = _context.Exams.Find(id);
            if (exam != null)
            {
                _context.Exams.Remove(exam);
                _context.SaveChanges();
            }
        }

        // AJAX: published / draft
        public bool? ToggleActive(int id)
        {
            var exam = _context.Exams.Find(id);
            if (exam == null)
            {
                return null;
            }
            exam.IsActive = !exam.IsActive;
            _context.SaveChanges();
            return exam.IsActive;
        }

        // AJAX: publish / hide the results for students
        public bool? ToggleResultsPublished(int id)
        {
            var exam = _context.Exams.Find(id);
            if (exam == null)
            {
                return null;
            }
            exam.ResultsPublished = !exam.ResultsPublished;
            _context.SaveChanges();
            return exam.ResultsPublished;
        }

        public List<string> GetAssignedStudentIds(int examId)
        {
            return _context.ExamAssignments.Where(a => a.ExamId == examId).Select(a => a.StudentId).ToList();
        }

        // Replaces the assignments with the given student list
        public void SetAssignments(int examId, List<string> studentIds)
        {
            var old = _context.ExamAssignments.Where(a => a.ExamId == examId).ToList();
            _context.ExamAssignments.RemoveRange(old.Where(a => !studentIds.Contains(a.StudentId)));
            foreach (var id in studentIds.Where(id => !old.Any(a => a.StudentId == id)))
            {
                _context.ExamAssignments.Add(new ExamAssignment { ExamId = examId, StudentId = id });
            }
            _context.SaveChanges();
        }
    }
}
