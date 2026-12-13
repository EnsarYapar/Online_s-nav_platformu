using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_sınav_platformu.Models;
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
        private readonly ExamSessionRepository _examSessionRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public AdminController(
            CourseRepository courseRepository,
            ExamRepository examRepository,
            QuestionRepository questionRepository,
            ExamSessionRepository examSessionRepository,
            UserManager<AppUser> userManager,
            IMapper mapper)
        {
            _courseRepository = courseRepository;
            _examRepository = examRepository;
            _questionRepository = questionRepository;
            _examSessionRepository = examSessionRepository;
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseRepository.GetAllAsync();
            var exams = await _examRepository.GetAllAsync();
            var questions = await _questionRepository.GetAllAsync();
            var userCount = await _userManager.Users.CountAsync();
            var activeSessions = await _examSessionRepository
                .Where(s => s.Status == "Devam Ediyor" || s.Status == "Uyarıldı")
                .CountAsync();

            ViewBag.CourseCount = courses.Count;
            ViewBag.ExamCount = exams.Count;
            ViewBag.QuestionCount = questions.Count;
            ViewBag.UserCount = userCount;
            ViewBag.ActiveSessionCount = activeSessions;

            var recentExams = await _examRepository.GetAll()
                .Include(e => e.Course)
                .OrderByDescending(e => e.Created)
                .Take(5)
                .ToListAsync();

            var examModels = _mapper.Map<List<ExamModel>>(recentExams);
            return View(examModels);
        }
    }
}
