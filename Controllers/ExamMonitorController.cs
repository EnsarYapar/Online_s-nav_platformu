using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Online_sınav_platformu.Repositories;
using Online_sınav_platformu.ViewModels;

namespace Online_sınav_platformu.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ExamMonitorController : Controller
    {
        private readonly ExamSessionRepository _examSessionRepository;
        private readonly ExamRepository _examRepository;
        private readonly IMapper _mapper;

        public ExamMonitorController(
            ExamSessionRepository examSessionRepository,
            ExamRepository examRepository,
            IMapper mapper)
        {
            _examSessionRepository = examSessionRepository;
            _examRepository = examRepository;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var exams = await _examRepository.GetAllAsync();
            ViewBag.Exams = exams.Select(e => new SelectListItem
            {
                Text = e.Title,
                Value = e.Id.ToString()
            }).ToList();

            return View();
        }

        public async Task<IActionResult> ListAjax(int? examId, string? status)
        {
            var sessions = await _examSessionRepository.GetAllWithExamAsync(examId, status);
            var sessionModels = _mapper.Map<List<ExamSessionModel>>(sessions);
            return Json(sessionModels);
        }

        public async Task<IActionResult> GetByIdAjax(int id)
        {
            var session = await _examSessionRepository.GetByIdWithExamAsync(id);
            if (session == null)
            {
                return Json(null);
            }
            var sessionModel = _mapper.Map<ExamSessionModel>(session);
            return Json(sessionModel);
        }

        [HttpPost]
        public async Task<IActionResult> WarnStudentAjax(int id, string? proctorNote)
        {
            var result = new ResultModel();
            var session = await _examSessionRepository.GetByIdAsync(id);
            if (session == null)
            {
                result.Status = false;
                result.Message = "Oturum bulunamadı!";
                return Json(result);
            }

            session.Status = "Uyarıldı";
            if (!string.IsNullOrWhiteSpace(proctorNote))
            {
                session.ProctorNote = string.IsNullOrWhiteSpace(session.ProctorNote)
                    ? $"[Uyarı] {proctorNote}"
                    : $"{session.ProctorNote} | [Uyarı] {proctorNote}";
            }
            session.Updated = DateTime.Now;

            await _examSessionRepository.UpdateAsync(session);
            result.Status = true;
            result.Message = "Öğrenciye uyarı iletildi ve durum 'Uyarıldı' olarak güncellendi.";
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> TerminateSessionAjax(int id, string? proctorNote)
        {
            var result = new ResultModel();
            var session = await _examSessionRepository.GetByIdAsync(id);
            if (session == null)
            {
                result.Status = false;
                result.Message = "Oturum bulunamadı!";
                return Json(result);
            }

            session.Status = "Sonlandırıldı";
            session.EndedAt = DateTime.Now;
            if (!string.IsNullOrWhiteSpace(proctorNote))
            {
                session.ProctorNote = string.IsNullOrWhiteSpace(session.ProctorNote)
                    ? $"[Sonlandırıldı] {proctorNote}"
                    : $"{session.ProctorNote} | [Sonlandırıldı] {proctorNote}";
            }
            session.Updated = DateTime.Now;

            await _examSessionRepository.UpdateAsync(session);
            result.Status = true;
            result.Message = "Sınav oturumu sonlandırıldı.";
            return Json(result);
        }

        [HttpPost]
        public async Task<IActionResult> SaveNoteAjax(int id, string? proctorNote)
        {
            var result = new ResultModel();
            var session = await _examSessionRepository.GetByIdAsync(id);
            if (session == null)
            {
                result.Status = false;
                result.Message = "Oturum bulunamadı!";
                return Json(result);
            }

            session.ProctorNote = proctorNote;
            session.Updated = DateTime.Now;

            await _examSessionRepository.UpdateAsync(session);
            result.Status = true;
            result.Message = "Gözetmen notu kaydedildi.";
            return Json(result);
        }
    }
}
