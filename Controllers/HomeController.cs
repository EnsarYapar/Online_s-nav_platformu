using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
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
        private readonly ILogger<HomeController> _logger;
        private readonly CourseRepository _courseRepository;
        private readonly ExamRepository _examRepository;
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;

        public HomeController(
            ILogger<HomeController> logger,
            CourseRepository courseRepository,
            ExamRepository examRepository,
            IMapper mapper,
            UserRepository userRepository,
            IConfiguration config,
            INotyfService notyf,
            IFileProvider fileProvider)
        {
            _logger = logger;
            _courseRepository = courseRepository;
            _examRepository = examRepository;
            _mapper = mapper;
            _userRepository = userRepository;
            _config = config;
            _notyf = notyf;
            _fileProvider = fileProvider;
        }

        public async Task<IActionResult> Index(int? courseId)
        {
            var activeCourses = await _courseRepository.Where(c => c.IsActive).OrderBy(c => c.Code).ToListAsync();
            ViewBag.Courses = _mapper.Map<List<CourseModel>>(activeCourses);
            ViewBag.SelectedCourseId = courseId;

            var exams = await _examRepository.GetAllWithCourseAsync();
            var activeExams = exams.Where(e => e.IsActive);
            if (courseId.HasValue && courseId.Value > 0)
            {
                activeExams = activeExams.Where(e => e.CourseId == courseId.Value);
            }

            var examModels = _mapper.Map<List<ExamModel>>(activeExams.ToList());
            return View(examModels);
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

            var salt = _config.GetValue<string>("AppSettings:MD5Salt");
            var hashedPass = _userRepository.MD5Hash(model.Password, salt);
            var user = _userRepository
                .Where(s => s.UserName == model.UserName && s.Password == hashedPass)
                .SingleOrDefault();

            if (user == null || !user.IsActive)
            {
                _notyf.Error("Kullanıcı Adı veya Parola Geçersizdir!");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserName", user.UserName),
                new Claim("PhotoUrl", user.PhotoUrl),
                new Claim("Email", user.Email)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            var properties = new AuthenticationProperties
            {
                AllowRefresh = true,
                IsPersistent = model.KeepMe
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, properties);

            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }

            return RedirectToAction("Index", "Home");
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

            if (_userRepository.Where(s => s.UserName == model.UserName).Any())
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");
                return View(model);
            }

            if (_userRepository.Where(s => s.Email == model.Email).Any())
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
                return View(model);
            }

            var photoUrl = "no-img.png";
            if (model.PhotoFile != null)
            {
                var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
                var userPhotosDir = rootFolder.First(x => x.Name == "userPhotos").PhysicalPath!;
                var filename = Guid.NewGuid().ToString() + Path.GetExtension(model.PhotoFile.FileName);
                var photoPath = Path.Combine(userPhotosDir, filename);
                using var stream = new FileStream(photoPath, FileMode.Create);
                await model.PhotoFile.CopyToAsync(stream);
                photoUrl = filename;
            }

            var salt = _config.GetValue<string>("AppSettings:MD5Salt");
            var now = DateTime.Now;
            var user = new User
            {
                FullName = model.FullName,
                UserName = model.UserName,
                Password = _userRepository.MD5Hash(model.Password, salt),
                Email = model.Email,
                PhotoUrl = photoUrl,
                Role = "Uye",
                IsActive = true,
                Created = now,
                Updated = now
            };

            await _userRepository.AddAsync(user);
            _notyf.Success("Üye Kaydı Yapılmıştır. Oturum Açınız.");

            return RedirectToAction("Login");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

        public IActionResult Privacy()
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
