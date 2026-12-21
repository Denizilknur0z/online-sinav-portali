using AutoMapper;
using ExamPortal.Models;
using ExamPortal.ViewModels;

namespace ExamPortal.Mapping
{
    // AutoMapper: all Model <-> ViewModel conversions in one place. Forms use ViewModels, so
    // a user cannot change fields that are not on the form (e.g. IsActive) - this prevents overposting.
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Dates are local time in the form and UTC in the database
            CreateMap<Exam, ExamFormViewModel>()
                .ForMember(d => d.StartAt, o => o.MapFrom(s => s.StartAt.ToLocalTime()))
                .ForMember(d => d.EndAt, o => o.MapFrom(s => s.EndAt.ToLocalTime()));
            CreateMap<ExamFormViewModel, Exam>()
                .ForMember(d => d.StartAt, o => o.MapFrom(s => s.StartAt.ToUniversalTime()))
                .ForMember(d => d.EndAt, o => o.MapFrom(s => s.EndAt.ToUniversalTime()));

            CreateMap<Exam, ExamListItemViewModel>()
                .ForMember(d => d.CourseName, o => o.MapFrom(s => s.Course.Name))
                .ForMember(d => d.QuestionCount, o => o.MapFrom(s => s.Questions.Count))
                .ForMember(d => d.TotalPoints, o => o.MapFrom(s => s.Questions.Sum(q => q.Points)))
                .ForMember(d => d.StartAt, o => o.MapFrom(s => s.StartAt.ToLocalTime()))
                .ForMember(d => d.EndAt, o => o.MapFrom(s => s.EndAt.ToLocalTime()));

            CreateMap<Question, QuestionFormViewModel>().ReverseMap();
            CreateMap<Course, CourseFormViewModel>().ReverseMap();

            // The question model sent to students has no correct answer (CorrectOption)
            CreateMap<Question, TakeQuestionViewModel>();
        }
    }
}
