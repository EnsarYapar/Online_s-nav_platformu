using AutoMapper;
using Online_sınav_platformu.Models;
using Online_sınav_platformu.ViewModels;

namespace Online_sınav_platformu.Mapping
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Course, CourseModel>().ReverseMap();
            CreateMap<Exam, ExamModel>()
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course != null ? src.Course.Name : null))
                .ForMember(dest => dest.QuestionCount, opt => opt.MapFrom(src => src.Questions != null ? src.Questions.Count(q => q.IsActive) : 0))
                .ReverseMap()
                .ForMember(dest => dest.Course, opt => opt.Ignore())
                .ForMember(dest => dest.Questions, opt => opt.Ignore());
            CreateMap<Question, QuestionModel>()
                .ForMember(dest => dest.ExamTitle, opt => opt.MapFrom(src => src.Exam != null ? src.Exam.Title : null))
                .ReverseMap()
                .ForMember(dest => dest.Exam, opt => opt.Ignore());
            CreateMap<User, UserModel>().ReverseMap();
            CreateMap<User, RegisterModel>().ReverseMap();
            CreateMap<ExamSession, ExamSessionModel>()
                .ForMember(dest => dest.ExamTitle, opt => opt.MapFrom(src => src.Exam != null ? src.Exam.Title : null))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Exam != null && src.Exam.Course != null ? src.Exam.Course.Name : null))
                .ForMember(dest => dest.ExamDurationMinutes, opt => opt.MapFrom(src => src.Exam != null ? src.Exam.DurationMinutes : 0))
                .ForMember(dest => dest.ExamPassScore, opt => opt.MapFrom(src => src.Exam != null ? src.Exam.PassScore : 0))
                .ForMember(dest => dest.RemainingMinutes, opt => opt.MapFrom(src =>
                    src.Exam != null
                        ? Math.Max(0, src.Exam.DurationMinutes - (int)((src.EndedAt ?? DateTime.Now) - src.StartedAt).TotalMinutes)
                        : 0))
                .ReverseMap()
                .ForMember(dest => dest.Exam, opt => opt.Ignore());
        }
    }
}
