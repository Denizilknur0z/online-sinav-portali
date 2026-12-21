using ExamPortal.Data;
using ExamPortal.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamPortal.Repositories
{
    public class CourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // if teacherId is set, only that teacher's courses are returned
        public PagedList<Course> GetList(string teacherId = null, string search = null, int page = 1)
        {
            var query = _context.Courses.Include(c => c.Teacher).Include(c => c.Enrollments).AsQueryable();
            if (teacherId != null)
            {
                query = query.Where(c => c.TeacherId == teacherId);
            }
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c => c.Name.Contains(search) || c.Code.Contains(search));
            }
            return PagedList<Course>.Create(query.OrderBy(c => c.IsArchived).ThenBy(c => c.Code), page);
        }

        // All active courses of a teacher (not paged): used for drop-down lists
        public List<Course> GetActiveByTeacher(string teacherId)
        {
            return _context.Courses.Where(c => c.TeacherId == teacherId && !c.IsArchived).OrderBy(c => c.Code).ToList();
        }

        public Course GetById(int id)
        {
            return _context.Courses.Include(c => c.Teacher).FirstOrDefault(c => c.Id == id);
        }

        public bool CodeExists(string code, int exceptId)
        {
            return _context.Courses.Any(c => c.Code == code && c.Id != exceptId);
        }

        public void Add(Course model)
        {
            _context.Courses.Add(model);
            _context.SaveChanges();
        }

        public void Update(Course model)
        {
            // the model was loaded and updated in the controller (tracked), so saving is enough
            _context.SaveChanges();
        }

        // A course is archived instead of deleted (keeps the exam history)
        public void ToggleArchive(int id)
        {
            var course = _context.Courses.Find(id);
            if (course != null)
            {
                course.IsArchived = !course.IsArchived;
                _context.SaveChanges();
            }
        }

        public List<ApplicationUser> GetStudents(int courseId)
        {
            return _context.CourseEnrollments.Where(e => e.CourseId == courseId)
                .Select(e => e.Student).OrderBy(s => s.FullName).ToList();
        }

        public void AddStudent(int courseId, string studentId)
        {
            if (!_context.CourseEnrollments.Any(e => e.CourseId == courseId && e.StudentId == studentId))
            {
                _context.CourseEnrollments.Add(new CourseEnrollment { CourseId = courseId, StudentId = studentId });
                _context.SaveChanges();
            }
        }

        public void RemoveStudent(int courseId, string studentId)
        {
            var enrollment = _context.CourseEnrollments.FirstOrDefault(e => e.CourseId == courseId && e.StudentId == studentId);
            if (enrollment != null)
            {
                _context.CourseEnrollments.Remove(enrollment);
                _context.SaveChanges();
            }
        }
    }
}
