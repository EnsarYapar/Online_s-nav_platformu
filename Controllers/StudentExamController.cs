using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Online_sınav_platformu.Hubs;
using Online_sınav_platformu.Models;
using Online_sınav_platformu.Repositories;
using Online_sınav_platformu.ViewModels;

namespace Online_sınav_platformu.Controllers
{
    [Authorize]
    public class StudentExamController : Controller
    {
        private readonly ExamRepository _examRepository;
        private readonly QuestionRepository _questionRepository;
        private readonly ExamSessionRepository _examSessionRepository;
        private readonly ExamAssignmentRepository _examAssignmentRepository;
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IHubContext<GeneralHub> _generalHub;

        public StudentExamController(ExamRepository examRepository, QuestionRepository questionRepository, ExamSessionRepository examSessionRepository, ExamAssignmentRepository examAssignmentRepository, UserManager<AppUser> userManager, IMapper mapper, INotyfService notyf, IHubContext<GeneralHub> generalHub)
        {
            _examRepository = examRepository;
            _questionRepository = questionRepository;
            _examSessionRepository = examSessionRepository;
            _examAssignmentRepository = examAssignmentRepository;
            _userManager = userManager;
            _mapper = mapper;
            _notyf = notyf;
            _generalHub = generalHub;
        }

        private async Task BroadcastSessionUpdateAsync(string message)
        {
            var activeCount = await _examSessionRepository
                .Where(s => s.Status == "Devam Ediyor" || s.Status == "Uyarıldı")
                .CountAsync();
            await _generalHub.Clients.All.SendAsync("onSessionUpdate", activeCount, message);
        }

        private async Task FinalizeSessionAsync(ExamSession session, Exam exam, List<Question> questions, Dictionary<int, string>? answers)
        {
            var score = 0;
            var maxScore = 0;
            var correctCount = 0;
            var wrongCount = 0;
            var answeredCount = 0;

            foreach (var q in questions)
            {
                maxScore += q.Points;
                if (answers != null && answers.ContainsKey(q.Id) && !string.IsNullOrWhiteSpace(answers[q.Id]))
                {
                    answeredCount++;
                    if (answers[q.Id].Trim().ToUpper() == q.CorrectOption.ToUpper())
                    {
                        correctCount++;
                        score += q.Points;
                    }
                    else
                    {
                        wrongCount++;
                    }
                }
            }

            var now = DateTime.Now;
            session.Score = score;
            session.MaxScore = maxScore;
            session.CorrectCount = correctCount;
            session.WrongCount = wrongCount;
            session.AnsweredCount = answeredCount;
            session.TotalQuestions = questions.Count;
            session.IsPassed = score >= exam.PassScore;
            if (session.EndedAt == null) session.EndedAt = now;
            session.LastActivityAt = now;
            if (session.Status != "Sonlandırıldı") session.Status = "Tamamlandı";
            session.Updated = now;

            await _examSessionRepository.UpdateAsync(session);
        }

        public async Task<IActionResult> Start(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Home");
            }

            if (!User.IsInRole("Admin"))
            {
                var isAssigned = await _examAssignmentRepository
                    .Where(a => a.ExamId == id && a.UserId == user.Id)
                    .AnyAsync();
                if (!isAssigned)
                {
                    _notyf.Error("Bu sınav size atanmamıştır!");
                    return RedirectToAction("Index", "Home");
                }
            }

            var exam = await _examRepository.Where(e => e.Id == id).Include(e => e.Course).FirstOrDefaultAsync();
            if (exam == null || !exam.IsActive)
            {
                _notyf.Error("Sınav bulunamadı veya aktif değil!");
                return RedirectToAction("Index", "Home");
            }

            var now = DateTime.Now;
            if (now < exam.StartDate || now > exam.EndDate)
            {
                _notyf.Error("Bu sınav şu anda erişilebilir tarih aralığında değildir!");
                return RedirectToAction("Index", "Home");
            }

            var questions = await _questionRepository.Where(q => q.ExamId == id && q.IsActive).OrderBy(q => q.Id).ToListAsync();
            if (questions.Count == 0)
            {
                _notyf.Error("Bu sınavda aktif soru bulunmamaktadır!");
                return RedirectToAction("Index", "Home");
            }

            var studentUserName = user.UserName ?? "";
            var session = await _examSessionRepository
                .Where(s => s.ExamId == id && s.StudentUserName == studentUserName && (s.Status == "Devam Ediyor" || s.Status == "Uyarıldı"))
                .OrderByDescending(s => s.StartedAt)
                .FirstOrDefaultAsync();

            if (session == null)
            {
                session = new ExamSession();
                session.ExamId = id;
                session.StudentUserName = studentUserName;
                session.StudentFullName = user.FullName;
                session.StartedAt = now;
                session.LastActivityAt = now;
                session.TotalQuestions = questions.Count;
                session.Status = "Devam Ediyor";
                session.IsActive = true;
                session.Created = now;
                session.Updated = now;
                await _examSessionRepository.AddAsync(session);
                await BroadcastSessionUpdateAsync(studentUserName + " sınava başladı");
            }

            var remainingSeconds = (int)(session.StartedAt.AddMinutes(exam.DurationMinutes) - now).TotalSeconds;
            if (remainingSeconds <= 0 || session.Status == "Sonlandırıldı")
            {
                await FinalizeSessionAsync(session, exam, questions, null);
                await BroadcastSessionUpdateAsync(studentUserName + " oturumu tamamlandı");
                if (session.Status == "Sonlandırıldı")
                {
                    _notyf.Warning("Sınav oturumunuz gözetmen tarafından sonlandırılmıştır.");
                }
                else
                {
                    _notyf.Warning("Sınav süreniz dolduğu için oturumunuz tamamlandı.");
                }
                return RedirectToAction("Result", new { id = session.Id });
            }

            var model = new TakeExamModel();
            model.SessionId = session.Id;
            model.ExamId = exam.Id;
            model.ExamTitle = exam.Title;
            model.CourseName = exam.Course != null ? exam.Course.Name : "";
            model.RemainingSeconds = remainingSeconds;
            model.Status = session.Status;
            model.ProctorNote = session.ProctorNote;
            model.Questions = _mapper.Map<List<QuestionModel>>(questions);

            return View("Take", model);
        }

        [HttpPost]
        public async Task<IActionResult> HeartbeatAjax(int sessionId, int answeredCount, bool tabSwitched)
        {
            var currentUserName = User.Identity?.Name ?? "";
            var session = await _examSessionRepository.Where(s => s.Id == sessionId).Include(s => s.Exam).FirstOrDefaultAsync();
            if (session == null || session.StudentUserName != currentUserName)
            {
                return Json(new { status = "Yetkisiz", proctorNote = "", terminated = true, remainingSeconds = 0 });
            }

            var now = DateTime.Now;
            if (session.Status != "Tamamlandı" && session.Status != "Sonlandırıldı")
            {
                if (answeredCount < 0) answeredCount = 0;
                if (answeredCount > session.TotalQuestions) answeredCount = session.TotalQuestions;
                session.AnsweredCount = answeredCount;
                session.LastActivityAt = now;
                if (tabSwitched) session.TabSwitchCount++;
                session.Updated = now;
                await _examSessionRepository.UpdateAsync(session);

                if (tabSwitched)
                {
                    await BroadcastSessionUpdateAsync(session.StudentUserName + " sekme değiştirdi");
                }
            }

            var remainingSeconds = 0;
            if (session.Exam != null)
            {
                remainingSeconds = (int)(session.StartedAt.AddMinutes(session.Exam.DurationMinutes) - now).TotalSeconds;
                if (remainingSeconds < 0) remainingSeconds = 0;
            }

            return Json(new
            {
                status = session.Status,
                proctorNote = session.ProctorNote,
                terminated = session.Status == "Sonlandırıldı",
                remainingSeconds = remainingSeconds
            });
        }

        [HttpPost]
        public async Task<IActionResult> Submit(int sessionId, Dictionary<int, string> answers)
        {
            var currentUserName = User.Identity?.Name ?? "";
            var session = await _examSessionRepository.Where(s => s.Id == sessionId).Include(s => s.Exam).FirstOrDefaultAsync();
            if (session == null || session.StudentUserName != currentUserName || session.Exam == null)
            {
                _notyf.Error("Geçersiz sınav oturumu!");
                return RedirectToAction("Index", "Home");
            }

            if (session.Status == "Tamamlandı" && session.Score.HasValue)
            {
                return RedirectToAction("Result", new { id = session.Id });
            }

            var questions = await _questionRepository.Where(q => q.ExamId == session.ExamId && q.IsActive).ToListAsync();
            await FinalizeSessionAsync(session, session.Exam, questions, answers);
            await BroadcastSessionUpdateAsync(session.StudentUserName + " sınavı tamamladı");

            if (session.Status == "Sonlandırıldı")
            {
                _notyf.Warning("Sınav oturumunuz gözetmen tarafından sonlandırıldığı için mevcut cevaplarınız değerlendirildi.");
            }
            else
            {
                _notyf.Success("Sınavınız başarıyla tamamlandı ve değerlendirildi.");
            }

            return RedirectToAction("Result", new { id = session.Id });
        }

        public async Task<IActionResult> Result(int id)
        {
            var session = await _examSessionRepository.Where(s => s.Id == id)
                .Include(s => s.Exam)
                .ThenInclude(e => e!.Course)
                .FirstOrDefaultAsync();

            if (session == null)
            {
                _notyf.Error("Sınav sonucu bulunamadı!");
                return RedirectToAction("Index", "Home");
            }

            var currentUserName = User.Identity?.Name ?? "";
            if (session.StudentUserName != currentUserName && !User.IsInRole("Admin"))
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            var sessionModel = _mapper.Map<ExamSessionModel>(session);
            if (session.Exam != null && session.Exam.Course != null)
            {
                sessionModel.CourseName = session.Exam.Course.Name;
            }

            return View(sessionModel);
        }

        public async Task<IActionResult> MyResults()
        {
            var userName = User.Identity?.Name ?? "";
            var sessions = await _examSessionRepository
                .Where(s => s.StudentUserName == userName)
                .Include(s => s.Exam)
                .ThenInclude(e => e!.Course)
                .OrderByDescending(s => s.StartedAt)
                .ToListAsync();

            var models = _mapper.Map<List<ExamSessionModel>>(sessions);
            for (int i = 0; i < sessions.Count; i++)
            {
                if (sessions[i].Exam != null && sessions[i].Exam!.Course != null)
                {
                    models[i].CourseName = sessions[i].Exam!.Course!.Name;
                }
            }

            return View(models);
        }
    }
}
