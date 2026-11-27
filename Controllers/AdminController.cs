using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_sınav_platformu.Repositories;
using Online_sınav_platformu.ViewModels;

namespace Online_sınav_platformu.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly CourseRepository _courseRepository;
        private readonly ExamRepository _examRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;

        public AdminController(
            CourseRepository courseRepository,
            ExamRepository examRepository,
            QuestionRepository questionRepository,
            UserRepository userRepository,
            IMapper mapper)
        {
            _courseRepository = courseRepository;
            _examRepository = examRepository;
            _questionRepository = questionRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseRepository.GetAllAsync();
            var exams = await _examRepository.GetAllWithCourseAsync();
            var questions = await _questionRepository.GetAllAsync();
            var users = await _userRepository.GetAllAsync();

            ViewBag.CourseCount = courses.Count;
            ViewBag.ExamCount = exams.Count;
            ViewBag.QuestionCount = questions.Count;
            ViewBag.UserCount = users.Count;

            var recentExams = exams.OrderByDescending(e => e.Created).Take(5).ToList();
            var examModels = _mapper.Map<List<ExamModel>>(recentExams);

            return View(examModels);
        }
    }
}
