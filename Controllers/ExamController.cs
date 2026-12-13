using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Online_sınav_platformu.Hubs;
using Online_sınav_platformu.Models;
using Online_sınav_platformu.Repositories;
using Online_sınav_platformu.ViewModels;

namespace Online_sınav_platformu.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ExamController : Controller
    {
        private readonly ExamRepository _examRepository;
        private readonly CourseRepository _courseRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly ExamAssignmentRepository _examAssignmentRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IHubContext<GeneralHub> _generalHub;

        public ExamController(
            ExamRepository examRepository,
            CourseRepository courseRepository,
            QuestionRepository questionRepository,
            ExamAssignmentRepository examAssignmentRepository,
            UserManager<AppUser> userManager,
            IMapper mapper,
            INotyfService notyf,
            IHubContext<GeneralHub> generalHub)
        {
            _examRepository = examRepository;
            _courseRepository = courseRepository;
            _questionRepository = questionRepository;
            _examAssignmentRepository = examAssignmentRepository;
            _userManager = userManager;
            _mapper = mapper;
            _notyf = notyf;
            _generalHub = generalHub;
        }

        private async Task FillCoursesAsync()
        {
            var courses = await _courseRepository.GetAllAsync();
            ViewBag.Courses = courses.Select(x => new SelectListItem()
            {
                Text = x.Code + " - " + x.Name,
                Value = x.Id.ToString()
            });
        }

        public async Task<IActionResult> Index()
        {
            var exams = await _examRepository.GetAll()
                .Include(e => e.Course)
                .Include(e => e.Questions)
                .ToListAsync();

            var examModels = _mapper.Map<List<ExamModel>>(exams);
            for (int i = 0; i < exams.Count; i++)
            {
                if (exams[i].Questions != null)
                {
                    examModels[i].QuestionCount = exams[i].Questions!.Count(q => q.IsActive);
                }
            }

            return View(examModels);
        }

        public async Task<IActionResult> Add()
        {
            await FillCoursesAsync();

            var model = new ExamModel();
            model.StartDate = DateTime.Today;
            model.EndDate = DateTime.Today.AddDays(7);
            model.DurationMinutes = 45;
            model.PassScore = 50;
            model.IsActive = true;

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Add(ExamModel model)
        {
            if (model.EndDate <= model.StartDate)
            {
                ModelState.AddModelError("EndDate", "Bitiş tarihi başlangıç tarihinden büyük olmalıdır!");
            }

            if (!ModelState.IsValid)
            {
                await FillCoursesAsync();
                return View(model);
            }

            var exam = _mapper.Map<Exam>(model);
            exam.Created = DateTime.Now;
            exam.Updated = DateTime.Now;
            await _examRepository.AddAsync(exam);

            var count = _examRepository.GetAll().Count();
            await _generalHub.Clients.All.SendAsync("onExamChange", count, "Sınav eklendi: " + exam.Title);

            _notyf.Success("Sınav Eklendi...");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Update(int id)
        {
            var exam = await _examRepository.GetByIdAsync(id);
            if (exam == null)
            {
                _notyf.Error("Sınav Bulunamadı!");
                return RedirectToAction("Index");
            }

            await FillCoursesAsync();

            var examModel = _mapper.Map<ExamModel>(exam);
            return View(examModel);
        }

        [HttpPost]
        public async Task<IActionResult> Update(ExamModel model)
        {
            if (model.EndDate <= model.StartDate)
            {
                ModelState.AddModelError("EndDate", "Bitiş tarihi başlangıç tarihinden büyük olmalıdır!");
            }

            if (!ModelState.IsValid)
            {
                await FillCoursesAsync();
                return View(model);
            }

            var exam = await _examRepository.GetByIdAsync(model.Id);
            if (exam == null)
            {
                _notyf.Error("Sınav Bulunamadı!");
                return RedirectToAction("Index");
            }

            exam.Title = model.Title;
            exam.Description = model.Description;
            exam.DurationMinutes = model.DurationMinutes;
            exam.StartDate = model.StartDate;
            exam.EndDate = model.EndDate;
            exam.PassScore = model.PassScore;
            exam.CourseId = model.CourseId;
            exam.IsActive = model.IsActive;
            exam.Updated = DateTime.Now;

            await _examRepository.UpdateAsync(exam);

            var count = _examRepository.GetAll().Count();
            await _generalHub.Clients.All.SendAsync("onExamChange", count, "Sınav güncellendi: " + exam.Title);

            _notyf.Success("Sınav Güncellendi...");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var exam = await _examRepository.GetByIdAsync(id);
            if (exam == null)
            {
                _notyf.Error("Sınav Bulunamadı!");
                return RedirectToAction("Index");
            }
            var examModel = _mapper.Map<ExamModel>(exam);
            return View(examModel);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(ExamModel model)
        {
            var questions = await _questionRepository.GetAllAsync();
            if (questions.Count(q => q.ExamId == model.Id) > 0)
            {
                _notyf.Error("Üzerinde Soru Kayıtlı Olan Sınav Silinemez!");
                return RedirectToAction("Index");
            }

            var assignments = await _examAssignmentRepository.Where(a => a.ExamId == model.Id).ToListAsync();
            foreach (var item in assignments)
            {
                await _examAssignmentRepository.DeleteAsync(item.Id);
            }

            await _examRepository.DeleteAsync(model.Id);

            var count = _examRepository.GetAll().Count();
            await _generalHub.Clients.All.SendAsync("onExamChange", count, "Sınav silindi.");

            _notyf.Success("Sınav Silindi...");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Assign(int id)
        {
            var exam = await _examRepository.GetByIdAsync(id);
            if (exam == null)
            {
                _notyf.Error("Sınav Bulunamadı!");
                return RedirectToAction("Index");
            }

            ViewBag.ExamId = exam.Id;
            ViewBag.ExamTitle = exam.Title;

            var students = await _userManager.GetUsersInRoleAsync("Uye");
            var assignedUserIds = await _examAssignmentRepository
                .Where(a => a.ExamId == id)
                .Select(a => a.UserId)
                .ToListAsync();

            var list = new List<ExamAssignmentModel>();
            foreach (var student in students)
            {
                list.Add(new ExamAssignmentModel
                {
                    ExamId = exam.Id,
                    ExamTitle = exam.Title,
                    UserId = student.Id,
                    FullName = student.FullName,
                    UserName = student.UserName ?? "",
                    Email = student.Email ?? "",
                    IsAssigned = assignedUserIds.Contains(student.Id)
                });
            }

            return View(list);
        }

        public async Task<IActionResult> AssignAdd(int examId, string userId)
        {
            var exists = await _examAssignmentRepository
                .Where(a => a.ExamId == examId && a.UserId == userId)
                .AnyAsync();

            if (!exists)
            {
                var now = DateTime.Now;
                await _examAssignmentRepository.AddAsync(new ExamAssignment
                {
                    ExamId = examId,
                    UserId = userId,
                    IsActive = true,
                    Created = now,
                    Updated = now
                });
                _notyf.Success("Öğrenci sınava atandı.");
            }

            return RedirectToAction("Assign", new { id = examId });
        }

        public async Task<IActionResult> AssignDelete(int examId, string userId)
        {
            var item = await _examAssignmentRepository
                .Where(a => a.ExamId == examId && a.UserId == userId)
                .FirstOrDefaultAsync();

            if (item != null)
            {
                await _examAssignmentRepository.DeleteAsync(item.Id);
                _notyf.Success("Öğrenci ataması kaldırıldı.");
            }

            return RedirectToAction("Assign", new { id = examId });
        }
    }
}
