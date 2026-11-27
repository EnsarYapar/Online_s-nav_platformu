using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public ExamController(
            ExamRepository examRepository,
            CourseRepository courseRepository,
            QuestionRepository questionRepository,
            IMapper mapper,
            INotyfService notyf)
        {
            _examRepository = examRepository;
            _courseRepository = courseRepository;
            _questionRepository = questionRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        private async Task PopulateCoursesAsync()
        {
            var courses = await _courseRepository.GetAllAsync();
            ViewBag.Courses = courses.Select(x => new SelectListItem
            {
                Text = $"{x.Code} - {x.Name}",
                Value = x.Id.ToString()
            }).ToList();
        }

        public async Task<IActionResult> Index()
        {
            var exams = await _examRepository.GetAllWithCourseAsync();
            var examModels = _mapper.Map<List<ExamModel>>(exams);
            return View(examModels);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Add()
        {
            await PopulateCoursesAsync();
            var model = new ExamModel
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(7),
                DurationMinutes = 45,
                PassScore = 50,
                IsActive = true
            };
            return View(model);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Add(ExamModel model)
        {
            if (model.EndDate <= model.StartDate)
            {
                ModelState.AddModelError(nameof(model.EndDate), "Bitiş tarihi başlangıç tarihinden büyük olmalıdır!");
            }

            if (!ModelState.IsValid)
            {
                await PopulateCoursesAsync();
                return View(model);
            }

            var exam = _mapper.Map<Exam>(model);
            exam.Created = DateTime.Now;
            exam.Updated = DateTime.Now;
            await _examRepository.AddAsync(exam);
            _notyf.Success("Sınav Eklendi...");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id)
        {
            var exam = await _examRepository.GetByIdAsync(id);
            if (exam == null)
            {
                _notyf.Error("Sınav Bulunamadı!");
                return RedirectToAction("Index");
            }

            await PopulateCoursesAsync();
            var examModel = _mapper.Map<ExamModel>(exam);
            return View(examModel);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Update(ExamModel model)
        {
            if (model.EndDate <= model.StartDate)
            {
                ModelState.AddModelError(nameof(model.EndDate), "Bitiş tarihi başlangıç tarihinden büyük olmalıdır!");
            }

            if (!ModelState.IsValid)
            {
                await PopulateCoursesAsync();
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
            _notyf.Success("Sınav Güncellendi...");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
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

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(ExamModel model)
        {
            if (_questionRepository.Where(q => q.ExamId == model.Id).Any())
            {
                _notyf.Error("Üzerinde Soru Kayıtlı Olan Sınav Silinemez!");
                return RedirectToAction("Index");
            }

            await _examRepository.DeleteAsync(model.Id);
            _notyf.Success("Sınav Silindi...");
            return RedirectToAction("Index");
        }
    }
}
