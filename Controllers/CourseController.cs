using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Online_sınav_platformu.Hubs;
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
        private readonly IHubContext<GeneralHub> _generalHub;

        public CourseController(
            CourseRepository courseRepository,
            ExamRepository examRepository,
            INotyfService notyf,
            IMapper mapper,
            IHubContext<GeneralHub> generalHub)
        {
            _courseRepository = courseRepository;
            _examRepository = examRepository;
            _notyf = notyf;
            _mapper = mapper;
            _generalHub = generalHub;
        }

        public async Task<IActionResult> Index()
        {
            var courses = await _courseRepository.GetAllAsync();
            var courseModels = _mapper.Map<List<CourseModel>>(courses);
            return View(courseModels);
        }

        public IActionResult Add()
        {
            var model = new CourseModel();
            model.IsActive = true;
            return View(model);
        }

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

            var count = _courseRepository.GetAll().Count();
            await _generalHub.Clients.All.SendAsync("onCourseChange", count, "Ders eklendi: " + course.Name);

            _notyf.Success("Ders Eklendi...");
            return RedirectToAction("Index");
        }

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

            var count = _courseRepository.GetAll().Count();
            await _generalHub.Clients.All.SendAsync("onCourseChange", count, "Ders güncellendi: " + course.Name);

            _notyf.Success("Ders Güncellendi...");
            return RedirectToAction("Index");
        }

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

        [HttpPost]
        public async Task<IActionResult> Delete(CourseModel model)
        {
            var exams = await _examRepository.GetAllAsync();
            if (exams.Count(e => e.CourseId == model.Id) > 0)
            {
                _notyf.Error("Üzerinde Sınav Kayıtlı Olan Ders Silinemez!");
                return RedirectToAction("Index");
            }

            await _courseRepository.DeleteAsync(model.Id);

            var count = _courseRepository.GetAll().Count();
            await _generalHub.Clients.All.SendAsync("onCourseChange", count, "Ders silindi.");

            _notyf.Success("Ders Silindi...");
            return RedirectToAction("Index");
        }
    }
}
