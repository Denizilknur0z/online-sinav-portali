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

        public List<Exam> GetList()
        {
            return _context.Exams.Include(e => e.Questions).OrderByDescending(e => e.Id).ToList();
        }

        public List<Exam> GetActiveList()
        {
            return _context.Exams.Include(e => e.Questions).Where(e => e.IsActive).OrderByDescending(e => e.Id).ToList();
        }

        public Exam GetById(int id)
        {
            return _context.Exams.Include(e => e.Questions).FirstOrDefault(e => e.Id == id);
        }

        public void Add(Exam model)
        {
            model.CreatedAt = DateTime.Now;
            _context.Exams.Add(model);
            _context.SaveChanges();
        }

        public void Update(Exam model)
        {
            var exam = _context.Exams.Find(model.Id);
            if (exam != null)
            {
                exam.Title = model.Title;
                exam.Description = model.Description;
                exam.DurationMinutes = model.DurationMinutes;
                exam.IsActive = model.IsActive;
                _context.SaveChanges();
            }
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

        // AJAX ile aktif/pasif değiştirir, yeni durumu döndürür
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
    }
}
