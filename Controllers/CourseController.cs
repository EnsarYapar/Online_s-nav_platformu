using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Online_sınav_platformu.Models;
using Online_sınav_platformu.Repositories;
using Online_sınav_platformu.ViewModels;

namespace Online_sınav_platformu.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CourseController : Controller
    {
        private readonly CourseRepository _courseRepository;
        private readonly ExamRepository _examRepository;
        private readonly INotyfService _notyf;
        private readonly IMapper _mapper;

        public CourseController(
            CourseRepository courseRepository,
            ExamRepository examRepository,
            INotyfService notyf,
            IMapper mapper)
        {
            _courseRepository = courseRepository;
            _examRepository = examRepository;
            _notyf = notyf;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseRepository.GetAllAsync();
            var courseModels = _mapper.Map<List<CourseModel>>(courses);
            return View(courseModels);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Add()
        {
            return View(new CourseModel { IsActive = true });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Add(CourseModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var course = _mapper.Map<Course>(model);
            course.Created = DateTime.Now;
            course.Updated = DateTime.Now;
            await _courseRepository.AddAsync(course);
            _notyf.Success("Ders Eklendi...");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null)
            {
                _notyf.Error("Ders Bulunamadı!");
                return RedirectToAction("Index");
            }
            var courseModel = _mapper.Map<CourseModel>(course);
            return View(courseModel);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Update(CourseModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var course = await _courseRepository.GetByIdAsync(model.Id);
            if (course == null)
            {
                _notyf.Error("Ders Bulunamadı!");
                return RedirectToAction("Index");
            }

            course.Code = model.Code;
            course.Name = model.Name;
            course.Description = model.Description;
            course.IsActive = model.IsActive;
            course.Updated = DateTime.Now;

            await _courseRepository.UpdateAsync(course);
            _notyf.Success("Ders Güncellendi...");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _courseRepository.GetByIdAsync(id);
            if (course == null)
            {
                _notyf.Error("Ders Bulunamadı!");
                return RedirectToAction("Index");
            }
            var courseModel = _mapper.Map<CourseModel>(course);
            return View(courseModel);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(CourseModel model)
        {
            if (_examRepository.Where(e => e.CourseId == model.Id).Any())
            {
                _notyf.Error("Üzerinde Sınav Kayıtlı Olan Ders Silinemez!");
                return RedirectToAction("Index");
            }

            await _courseRepository.DeleteAsync(model.Id);
            _notyf.Success("Ders Silindi...");
            return RedirectToAction("Index");
        }
    }
}
