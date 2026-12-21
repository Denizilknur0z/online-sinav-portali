using ExamPortal.Data;
using ExamPortal.Models;

namespace ExamPortal.Repositories
{
    public class QuestionRepository
    {
        private readonly ApplicationDbContext _context;

        public QuestionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Question> GetListByExamId(int examId)
        {
            return _context.Questions.Where(q => q.ExamId == examId).OrderBy(q => q.Id).ToList();
        }

        public Question GetById(int id)
        {
            return _context.Questions.Find(id);
        }

        public void Add(Question model)
        {
            _context.Questions.Add(model);
            _context.SaveChanges();
        }

        public void Update(Question model)
        {
            // the model was loaded and updated in the controller (tracked), so saving is enough
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var question = _context.Questions.Find(id);
            if (question != null)
            {
                _context.Questions.Remove(question);
                _context.SaveChanges();
            }
        }
    }
}
