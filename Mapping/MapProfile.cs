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
            CreateMap<Exam, ExamModel>().ReverseMap();
            CreateMap<Question, QuestionModel>().ReverseMap();
            CreateMap<AppUser, UserModel>().ReverseMap();
            CreateMap<AppUser, RegisterModel>().ReverseMap();
            CreateMap<ExamSession, ExamSessionModel>().ReverseMap();
        }
    }
}
