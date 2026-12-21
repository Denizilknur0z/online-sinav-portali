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
            var question = _context.Questions.Find(model.Id);
            if (question != null)
            {
                question.Text = model.Text;
                question.OptionA = model.OptionA;
                question.OptionB = model.OptionB;
                question.OptionC = model.OptionC;
                question.OptionD = model.OptionD;
                question.CorrectOption = model.CorrectOption;
                question.Points = model.Points;
                _context.SaveChanges();
            }
        }

        public void Delete(int id)
        {
            var question = _context.Questions.Find(id);
            if (question != null)
            {
                // Bu soruya verilmiş cevaplar da silinir (veritabanı kısıtı için)
                _context.Answers.RemoveRange(_context.Answers.Where(a => a.QuestionId == id));
                _context.Questions.Remove(question);
                _context.SaveChanges();
            }
        }
    }
}
