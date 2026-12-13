using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Online_sınav_platformu.Models;
using Online_sınav_platformu.Repositories;
using Online_sınav_platformu.ViewModels;
using System.Diagnostics;
using System.Security.Claims;

namespace Online_sınav_platformu.Controllers
{
    public class HomeController : Controller
    {
        private readonly CourseRepository _courseRepository;
        private readonly ExamRepository _examRepository;
        private readonly ExamAssignmentRepository _examAssignmentRepository;
        private readonly ExamSessionRepository _examSessionRepository;
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly SignInManager<AppUser> _signInManager;

        public HomeController(
            CourseRepository courseRepository,
            ExamRepository examRepository,
            ExamAssignmentRepository examAssignmentRepository,
            ExamSessionRepository examSessionRepository,
            IMapper mapper,
            INotyfService notyf,
            IFileProvider fileProvider,
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager,
            SignInManager<AppUser> signInManager)
        {
            _courseRepository = courseRepository;
            _examRepository = examRepository;
            _examAssignmentRepository = examAssignmentRepository;
            _examSessionRepository = examSessionRepository;
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
        }

        public async Task<IActionResult> Index(int? courseId)
        {
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
                ViewBag.Courses = new List<CourseModel>();
                ViewBag.SelectedCourseId = null;
                return View(new List<ExamModel>());
            }

            ViewBag.SelectedCourseId = courseId;

            if (User.IsInRole("Admin"))
            {
                var allCourses = await _courseRepository.Where(c => c.IsActive).OrderBy(c => c.Code).ToListAsync();
                ViewBag.Courses = _mapper.Map<List<CourseModel>>(allCourses);

                var adminQuery = _examRepository.Where(e => e.IsActive)
                    .Include(e => e.Course)
                    .Include(e => e.Questions)
                    .AsQueryable();

                if (courseId != null && courseId > 0)
                {
                    adminQuery = adminQuery.Where(e => e.CourseId == courseId.Value);
                }

                var adminExams = await adminQuery.ToListAsync();
                var adminExamModels = _mapper.Map<List<ExamModel>>(adminExams);
                for (int i = 0; i < adminExams.Count; i++)
                {
                    if (adminExams[i].Questions != null)
                    {
                        adminExamModels[i].QuestionCount = adminExams[i].Questions!.Count(q => q.IsActive);
                    }
                }
                return View(adminExamModels);
            }

            var userId = _userManager.GetUserId(User);
            var assignedExamIds = await _examAssignmentRepository
                .Where(a => a.UserId == userId)
                .Select(a => a.ExamId)
                .ToListAsync();

            var studentExams = await _examRepository.Where(e => e.IsActive && assignedExamIds.Contains(e.Id))
                .Include(e => e.Course)
                .Include(e => e.Questions)
                .ToListAsync();

            var studentCourses = studentExams
                .Where(e => e.Course != null && e.Course.IsActive)
                .Select(e => e.Course!)
                .DistinctBy(c => c.Id)
                .OrderBy(c => c.Code)
                .ToList();
            ViewBag.Courses = _mapper.Map<List<CourseModel>>(studentCourses);

            if (courseId != null && courseId > 0)
            {
                studentExams = studentExams.Where(e => e.CourseId == courseId.Value).ToList();
            }

            var userName = User.Identity.Name ?? "";
            var completedSessions = await _examSessionRepository
                .Where(s => s.StudentUserName == userName && (s.Status == "Tamamlandı" || s.Status == "Sonlandırıldı") && s.Score != null)
                .OrderByDescending(s => s.EndedAt)
                .ToListAsync();

            var completedMap = new Dictionary<int, int>();
            foreach (var s in completedSessions)
            {
                if (!completedMap.ContainsKey(s.ExamId))
                {
                    completedMap[s.ExamId] = s.Id;
                }
            }
            ViewBag.CompletedSessions = completedMap;

            var studentExamModels = _mapper.Map<List<ExamModel>>(studentExams);
            for (int i = 0; i < studentExams.Count; i++)
            {
                if (studentExams[i].Questions != null)
                {
                    studentExamModels[i].QuestionCount = studentExams[i].Questions!.Count(q => q.IsActive);
                }
            }

            return View(studentExamModels);
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByNameAsync(model.UserName);
            if (user == null)
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlı Değildir!");
                return View(model);
            }

            var signInResult = await _signInManager.PasswordSignInAsync(user, model.Password, model.KeepMe, true);
            if (signInResult.Succeeded)
            {
                var userClaims = await _userManager.GetClaimsAsync(user);
                var photoClaims = userClaims.Where(c => c.Type == "PhotoUrl").ToList();
                if (photoClaims.Count > 0)
                {
                    await _userManager.RemoveClaimsAsync(user, photoClaims);
                }
                await _userManager.AddClaimAsync(user, new Claim("PhotoUrl", user.PhotoUrl ?? "no-img.png"));
                await _signInManager.RefreshSignInAsync(user);

                if (await _userManager.IsInRoleAsync(user, "Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }
                return RedirectToAction("Index", "Home");
            }

            if (signInResult.IsLockedOut)
            {
                _notyf.Error("Kullanıcı Girişi " + user.LockoutEnd + " kadar kısıtlanmıştır!");
                return View(model);
            }

            _notyf.Error("Geçersiz Kullanıcı Adı veya Parola! Başarısız Giriş Sayısı: " + await _userManager.GetAccessFailedCountAsync(user) + "/3");
            return View(model);
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (string.IsNullOrWhiteSpace(model.Password) || string.IsNullOrWhiteSpace(model.PasswordConfirm))
            {
                _notyf.Error("Parola ve Parola Tekrar alanları zorunludur!");
                return View(model);
            }

            if (model.Password != model.PasswordConfirm)
            {
                _notyf.Error("Parola ve Parola Tekrar eşleşmiyor!");
                return View(model);
            }

            var photoUrl = "no-img.png";
            if (model.PhotoFile != null)
            {
                var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
                var filename = Guid.NewGuid().ToString() + Path.GetExtension(model.PhotoFile.FileName);
                var photoPath = Path.Combine(rootFolder.First(x => x.Name == "userPhotos").PhysicalPath!, filename);
                using var stream = new FileStream(photoPath, FileMode.Create);
                await model.PhotoFile.CopyToAsync(stream);
                photoUrl = filename;
            }

            var newUser = new AppUser
            {
                UserName = model.UserName,
                Email = model.Email,
                FullName = model.FullName,
                PhotoUrl = photoUrl
            };

            var identityResult = await _userManager.CreateAsync(newUser, model.Password);
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                    _notyf.Error(item.Description);
                }
                return View(model);
            }

            var roleExist = await _roleManager.RoleExistsAsync("Uye");
            if (!roleExist)
            {
                await _roleManager.CreateAsync(new AppRole { Name = "Uye" });
            }

            await _userManager.AddToRoleAsync(newUser, "Uye");
            _notyf.Success("Üye Kaydı Yapılmıştır. Oturum Açınız.");
            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
