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

        public List<Attempt> GetList()
        {
            return _context.Attempts.Include(a => a.Exam).Include(a => a.User)
                .OrderByDescending(a => a.FinishedAt).ToList();
        }

        public List<Attempt> GetListByUserId(string userId)
        {
            return _context.Attempts.Include(a => a.Exam).Where(a => a.UserId == userId)
                .OrderByDescending(a => a.FinishedAt).ToList();
        }

        // Cevaplar, sorular ve öğrenci ile birlikte getirir (sonuç detayı için)
        public Attempt GetDetailById(int id)
        {
            return _context.Attempts.Include(a => a.Exam).Include(a => a.User)
                .Include(a => a.Answers).ThenInclude(x => x.Question)
                .FirstOrDefault(a => a.Id == id);
        }

        public bool HasAttempt(string userId, int examId)
        {
            return _context.Attempts.Any(a => a.UserId == userId && a.ExamId == examId);
        }

        // Sınavı puanlar: her soruyu doğru cevapla karşılaştırır, puanı toplar
        public Attempt Submit(string userId, Exam exam, DateTime startedAt, Dictionary<int, string> selected)
        {
            var attempt = new Attempt
            {
                ExamId = exam.Id,
                UserId = userId,
                StartedAt = startedAt,
                FinishedAt = DateTime.Now,
                Answers = new List<Answer>()
            };

            foreach (var question in exam.Questions)
            {
                selected.TryGetValue(question.Id, out string option);
                bool correct = option == question.CorrectOption;
                int earned = correct ? question.Points : 0;
                attempt.Answers.Add(new Answer
                {
                    QuestionId = question.Id,
                    SelectedOption = option,
                    IsCorrect = correct,
                    EarnedPoints = earned
                });
                attempt.Score += earned;
                attempt.TotalPoints += question.Points;
            }

            _context.Attempts.Add(attempt);
            _context.SaveChanges();
            return attempt;
        }
    }
}
