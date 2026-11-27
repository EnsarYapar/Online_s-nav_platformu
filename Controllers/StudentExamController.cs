using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;

        public StudentExamController(
            ExamRepository examRepository,
            QuestionRepository questionRepository,
            ExamSessionRepository examSessionRepository,
            IMapper mapper,
            INotyfService notyf)
        {
            _examRepository = examRepository;
            _questionRepository = questionRepository;
            _examSessionRepository = examSessionRepository;
            _mapper = mapper;
            _notyf = notyf;
        }

        private string GetCurrentUserName()
        {
            return User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value
                   ?? User.Identity?.Name
                   ?? string.Empty;
        }

        public async Task<IActionResult> Start(int id)
        {
            var exam = await _examRepository
                .Where(e => e.Id == id)
                .Include(e => e.Course)
                .FirstOrDefaultAsync();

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

            var questions = await _questionRepository
                .Where(q => q.ExamId == id && q.IsActive)
                .OrderBy(q => q.Id)
                .ToListAsync();

            if (questions.Count == 0)
            {
                _notyf.Error("Bu sınavda aktif soru bulunmamaktadır!");
                return RedirectToAction("Index", "Home");
            }

            var studentUserName = GetCurrentUserName();
            var studentFullName = User.Identity?.Name ?? studentUserName;

            var session = await _examSessionRepository
                .Where(s => s.ExamId == id
                            && s.StudentUserName == studentUserName
                            && (s.Status == "Devam Ediyor" || s.Status == "Uyarıldı"))
                .OrderByDescending(s => s.StartedAt)
                .FirstOrDefaultAsync();

            if (session == null)
            {
                session = new ExamSession
                {
                    ExamId = id,
                    StudentUserName = studentUserName,
                    StudentFullName = studentFullName,
                    StartedAt = now,
                    LastActivityAt = now,
                    TotalQuestions = questions.Count,
                    AnsweredCount = 0,
                    TabSwitchCount = 0,
                    Status = "Devam Ediyor",
                    IsActive = true,
                    Created = now,
                    Updated = now
                };
                await _examSessionRepository.AddAsync(session);
            }

            var remainingSeconds = (int)(session.StartedAt.AddMinutes(exam.DurationMinutes) - now).TotalSeconds;
            if (remainingSeconds <= 0 || session.Status == "Sonlandırıldı")
            {
                var maxScore = questions.Sum(q => q.Points);
                session.Score ??= 0;
                session.MaxScore ??= maxScore;
                session.CorrectCount ??= 0;
                session.WrongCount ??= 0;
                session.IsPassed ??= session.Score >= exam.PassScore;
                session.EndedAt ??= now;
                session.LastActivityAt = now;
                session.Status = session.Status == "Sonlandırıldı" ? "Sonlandırıldı" : "Tamamlandı";
                session.Updated = now;
                await _examSessionRepository.UpdateAsync(session);

                _notyf.Warning(session.Status == "Sonlandırıldı"
                    ? "Sınav oturumunuz gözetmen tarafından sonlandırılmıştır."
                    : "Sınav süreniz dolduğu için oturumunuz tamamlandı.");

                return RedirectToAction("Result", new { id = session.Id });
            }

            var model = new TakeExamModel
            {
                SessionId = session.Id,
                ExamId = exam.Id,
                ExamTitle = exam.Title,
                CourseName = exam.Course?.Name,
                Description = exam.Description,
                DurationMinutes = exam.DurationMinutes,
                PassScore = exam.PassScore,
                RemainingSeconds = remainingSeconds,
                Status = session.Status,
                ProctorNote = session.ProctorNote,
                Questions = questions.Select(q => new TakeQuestionModel
                {
                    Id = q.Id,
                    QuestionText = q.QuestionText,
                    OptionA = q.OptionA,
                    OptionB = q.OptionB,
                    OptionC = q.OptionC,
                    OptionD = q.OptionD,
                    Points = q.Points
                }).ToList()
            };

            return View("Take", model);
        }

        [HttpPost]
        public async Task<IActionResult> HeartbeatAjax(int sessionId, int answeredCount, bool tabSwitched)
        {
            var studentUserName = GetCurrentUserName();
            var session = await _examSessionRepository.GetByIdWithExamAsync(sessionId);

            if (session == null || session.StudentUserName != studentUserName)
            {
                return Json(new
                {
                    status = "Yetkisiz",
                    proctorNote = string.Empty,
                    terminated = true,
                    remainingSeconds = 0
                });
            }

            var now = DateTime.Now;
            if (session.Status != "Tamamlandı" && session.Status != "Sonlandırıldı")
            {
                session.AnsweredCount = Math.Clamp(answeredCount, 0, session.TotalQuestions);
                session.LastActivityAt = now;
                if (tabSwitched)
                {
                    session.TabSwitchCount++;
                }
                session.Updated = now;
                await _examSessionRepository.UpdateAsync(session);
            }

            var remainingSeconds = session.Exam != null
                ? Math.Max(0, (int)(session.StartedAt.AddMinutes(session.Exam.DurationMinutes) - now).TotalSeconds)
                : 0;

            return Json(new
            {
                status = session.Status,
                proctorNote = session.ProctorNote,
                terminated = session.Status == "Sonlandırıldı",
                remainingSeconds
            });
        }

        [HttpPost]
        public async Task<IActionResult> Submit(SubmitExamModel model)
        {
            var studentUserName = GetCurrentUserName();
            var session = await _examSessionRepository.GetByIdWithExamAsync(model.SessionId);

            if (session == null || session.StudentUserName != studentUserName)
            {
                _notyf.Error("Geçersiz sınav oturumu!");
                return RedirectToAction("Index", "Home");
            }

            if (session.Status == "Tamamlandı" && session.Score.HasValue)
            {
                return RedirectToAction("Result", new { id = session.Id });
            }

            var questions = await _questionRepository
                .Where(q => q.ExamId == session.ExamId && q.IsActive)
                .ToListAsync();

            var score = 0;
            var maxScore = 0;
            var correctCount = 0;
            var wrongCount = 0;
            var answeredCount = 0;

            foreach (var q in questions)
            {
                maxScore += q.Points;
                if (model.Answers != null &&
                    model.Answers.TryGetValue(q.Id, out var selected) &&
                    !string.IsNullOrWhiteSpace(selected))
                {
                    answeredCount++;
                    if (string.Equals(selected.Trim(), q.CorrectOption, StringComparison.OrdinalIgnoreCase))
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
            var passScore = session.Exam?.PassScore ?? 0;

            session.Score = score;
            session.MaxScore = maxScore;
            session.CorrectCount = correctCount;
            session.WrongCount = wrongCount;
            session.AnsweredCount = answeredCount;
            session.TotalQuestions = questions.Count;
            session.IsPassed = score >= passScore;
            session.EndedAt ??= now;
            session.LastActivityAt = now;
            session.Status = session.Status == "Sonlandırıldı" ? "Sonlandırıldı" : "Tamamlandı";
            session.Updated = now;

            await _examSessionRepository.UpdateAsync(session);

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
            var session = await _examSessionRepository.GetByIdWithExamAsync(id);
            if (session == null)
            {
                _notyf.Error("Sınav sonucu bulunamadı!");
                return RedirectToAction("Index", "Home");
            }

            var currentUserName = GetCurrentUserName();
            if (session.StudentUserName != currentUserName && !User.IsInRole("Admin"))
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            var sessionModel = _mapper.Map<ExamSessionModel>(session);
            return View(sessionModel);
        }
    }
}
