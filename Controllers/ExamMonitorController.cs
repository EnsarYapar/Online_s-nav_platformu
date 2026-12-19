using AutoMapper;
using Microsoft.AspNetCore.Authorization;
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
    public class ExamMonitorController : Controller
    {
        private readonly ExamSessionRepository _examSessionRepository;
        private readonly ExamRepository _examRepository;
        private readonly IMapper _mapper;
        private readonly IHubContext<GeneralHub> _generalHub;
        ResultModel resultModel = new ResultModel();

        public ExamMonitorController(ExamSessionRepository examSessionRepository, ExamRepository examRepository, IMapper mapper, IHubContext<GeneralHub> generalHub)
        {
            _examSessionRepository = examSessionRepository;
            _examRepository = examRepository;
            _mapper = mapper;
            _generalHub = generalHub;
        }

        private int CalculateRemainingMinutes(ExamSession session)
        {
            if (session.Exam == null) return 0;
            var end = session.EndedAt ?? DateTime.Now;
            var kalan = session.Exam.DurationMinutes - (int)(end - session.StartedAt).TotalMinutes;
            if (kalan < 0) return 0;
            return kalan;
        }

        public async Task<IActionResult> Index()
        {
            var exams = await _examRepository.GetAllAsync();
            ViewBag.Exams = exams.Select(e => new SelectListItem()
            {
                Text = e.Title,
                Value = e.Id.ToString()
            }).ToList();

            return View();
        }

        public async Task<IActionResult> ListAjax(int? examId, string? status)
        {
            var query = _examSessionRepository.GetAll()
                .Include(s => s.Exam)
                .AsQueryable();

            if (examId != null && examId > 0)
            {
                query = query.Where(s => s.ExamId == examId.Value);
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(s => s.Status == status);
            }

            var sessions = await query.OrderByDescending(s => s.LastActivityAt).ToListAsync();
            var sessionModels = _mapper.Map<List<ExamSessionModel>>(sessions);

            for (int i = 0; i < sessions.Count; i++)
            {
                sessionModels[i].RemainingMinutes = CalculateRemainingMinutes(sessions[i]);
            }

            return Json(sessionModels);
        }

        public async Task<IActionResult> GetByIdAjax(int id)
        {
            var session = await _examSessionRepository.Where(s => s.Id == id)
                .Include(s => s.Exam)
                .FirstOrDefaultAsync();

            if (session == null)
            {
                return Json(null);
            }

            var sessionModel = _mapper.Map<ExamSessionModel>(session);
            sessionModel.RemainingMinutes = CalculateRemainingMinutes(session);
            return Json(sessionModel);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateSessionAjax(int id, string? status, string? proctorNote)
        {
            var session = await _examSessionRepository.GetByIdAsync(id);
            if (session == null)
            {
                resultModel.Status = false;
                resultModel.Message = "Oturum bulunamadı!";
                return Json(resultModel);
            }

            if (status == "Uyarıldı" || status == "Sonlandırıldı")
            {
                session.Status = status;
                var prefix = "[Uyarı] ";
                if (status == "Sonlandırıldı")
                {
                    prefix = "[Sonlandırıldı] ";
                    session.EndedAt = DateTime.Now;
                    resultModel.Message = "Sınav oturumu sonlandırıldı.";
                }
                else
                {
                    resultModel.Message = "Öğrenciye uyarı iletildi.";
                }

                if (!string.IsNullOrWhiteSpace(proctorNote))
                {
                    if (string.IsNullOrWhiteSpace(session.ProctorNote))
                    {
                        session.ProctorNote = prefix + proctorNote;
                    }
                    else
                    {
                        session.ProctorNote = session.ProctorNote + " | " + prefix + proctorNote;
                    }
                }
            }
            else
            {
                session.ProctorNote = proctorNote;
                resultModel.Message = "Gözetmen notu kaydedildi.";
            }

            session.Updated = DateTime.Now;
            await _examSessionRepository.UpdateAsync(session);

            if (status == "Sonlandırıldı")
            {
                var activeCount = await _examSessionRepository
                    .Where(s => s.Status == "Devam Ediyor" || s.Status == "Uyarıldı")
                    .CountAsync();
                await _generalHub.Clients.All.SendAsync("onSessionUpdate", activeCount, session.StudentUserName + " oturumu sonlandırıldı");
            }

            resultModel.Status = true;
            return Json(resultModel);
        }
    }
}
