using ExamPortal.Data;
using ExamPortal.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamPortal.Repositories
{
    public class AttemptRepository
    {
        private readonly ApplicationDbContext _context;

        public AttemptRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Attempt> GetListByExamId(int examId)
        {
            return _context.Attempts.Include(a => a.User).Where(a => a.ExamId == examId)
                .OrderBy(a => a.User.FullName).ToList();
        }

        public List<Attempt> GetListByUserId(string userId)
        {
            return _context.Attempts.Where(a => a.UserId == userId).ToList();
        }

        public Attempt GetByUserAndExam(string userId, int examId)
        {
            return _context.Attempts.FirstOrDefault(a => a.UserId == userId && a.ExamId == examId);
        }

        // Loads the attempt together with answers, questions, exam and student
        public Attempt GetDetailById(int id)
        {
            return _context.Attempts.Include(a => a.Exam).ThenInclude(e => e.Course)
                .Include(a => a.User)
                .Include(a => a.Answers).ThenInclude(x => x.Question)
                .FirstOrDefault(a => a.Id == id);
        }

        public Attempt GetById(int id)
        {
            return _context.Attempts.Include(a => a.Answers).FirstOrDefault(a => a.Id == id);
        }

        // The server creates the attempt. Personal deadline: the earlier of duration end and exam close.
        // (ExamId, UserId) is unique, so a double click cannot create a second attempt.
        public Attempt Start(Exam exam, string userId)
        {
            var now = DateTime.UtcNow;
            var deadline = now.AddMinutes(exam.DurationMinutes);
            if (exam.EndAt < deadline)
            {
                deadline = exam.EndAt;
            }

            var attempt = new Attempt { ExamId = exam.Id, UserId = userId, StartedAt = now, DeadlineAt = deadline };
            _context.Attempts.Add(attempt);
            try
            {
                _context.SaveChanges();
                return attempt;
            }
            catch (DbUpdateException)
            {
                // Another request created it at the same time: return that one
                _context.Entry(attempt).State = EntityState.Detached;
                return GetByUserAndExam(userId, exam.Id);
            }
        }

        // AJAX autosave: adds or updates the answer
        public void SaveAnswer(Attempt attempt, int questionId, string option)
        {
            var answer = attempt.Answers.FirstOrDefault(a => a.QuestionId == questionId);
            if (answer == null)
            {
                answer = new Answer { AttemptId = attempt.Id, QuestionId = questionId };
                _context.Answers.Add(answer);
            }
            answer.SelectedOption = option;
            _context.SaveChanges();
        }

        // Finishes and grades the attempt. Does nothing if already finished (double submit creates no second result).
        public void Finish(Attempt attempt, Exam exam)
        {
            if (attempt.SubmittedAt != null)
            {
                return;
            }

            attempt.Score = 0;
            attempt.TotalPoints = 0;
            foreach (var question in exam.Questions)
            {
                var answer = attempt.Answers.FirstOrDefault(a => a.QuestionId == question.Id);
                if (answer == null)
                {
                    answer = new Answer { AttemptId = attempt.Id, QuestionId = question.Id };
                    _context.Answers.Add(answer);
                }
                answer.IsCorrect = answer.SelectedOption != null && answer.SelectedOption == question.CorrectOption;
                answer.EarnedPoints = answer.IsCorrect ? question.Points : 0;
                attempt.Score += answer.EarnedPoints;
                attempt.TotalPoints += question.Points;
            }
            attempt.Passed = attempt.TotalPoints > 0 && attempt.Score * 100 >= exam.PassScore * attempt.TotalPoints;
            attempt.SubmittedAt = DateTime.UtcNow;

            try
            {
                _context.SaveChanges();
            }
            catch (DbUpdateException)
            {
                // Concurrent second finish request: the result was already written
            }
        }
    }
}
