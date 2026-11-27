using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Online_sınav_platformu.Models;
using Online_sınav_platformu.Repositories;
using Online_sınav_platformu.ViewModels;
using System.Security.Claims;

namespace Online_sınav_platformu.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;

        public UserController(
            UserRepository userRepository,
            IMapper mapper,
            IConfiguration config,
            INotyfService notyf,
            IFileProvider fileProvider)
        {
            _userRepository = userRepository;
            _mapper = mapper;
            _config = config;
            _notyf = notyf;
            _fileProvider = fileProvider;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var users = await _userRepository.GetAllAsync();
            var userModels = _mapper.Map<List<UserModel>>(users);
            return View(userModels);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Add()
        {
            return View(new UserModel { IsActive = true, Role = "Uye" });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Add(UserModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError(nameof(model.Password), "Parola Giriniz!");
            }

            if (!ModelState.IsValid)
            {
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

            var salt = _config.GetValue<string>("AppSettings:MD5Salt");
            var now = DateTime.Now;
            var user = new User
            {
                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                Password = _userRepository.MD5Hash(model.Password!, salt),
                Role = model.Role,
                PhotoUrl = "no-img.png",
                IsActive = model.IsActive,
                Created = now,
                Updated = now
            };

            await _userRepository.AddAsync(user);
            _notyf.Success("Üye Eklendi...");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                _notyf.Error("Üye Bulunamadı!");
                return RedirectToAction("Index");
            }
            var userModel = _mapper.Map<UserModel>(user);
            userModel.Password = string.Empty;
            return View(userModel);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Update(UserModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null)
            {
                _notyf.Error("Üye Bulunamadı!");
                return RedirectToAction("Index");
            }

            if (_userRepository.Where(s => s.UserName == model.UserName && s.Id != model.Id).Any())
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");
                return View(model);
            }

            if (_userRepository.Where(s => s.Email == model.Email && s.Id != model.Id).Any())
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
                return View(model);
            }

            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.Role = model.Role;
            user.IsActive = model.IsActive;
            user.Updated = DateTime.Now;

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                var salt = _config.GetValue<string>("AppSettings:MD5Salt");
                user.Password = _userRepository.MD5Hash(model.Password, salt);
            }

            await _userRepository.UpdateAsync(user);
            _notyf.Success("Üye Güncellendi...");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                _notyf.Error("Üye Bulunamadı!");
                return RedirectToAction("Index");
            }
            var userModel = _mapper.Map<UserModel>(user);
            return View(userModel);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Delete(UserModel model)
        {
            var user = await _userRepository.GetByIdAsync(model.Id);
            if (user == null)
            {
                _notyf.Error("Üye Bulunamadı!");
                return RedirectToAction("Index");
            }

            if (user.Role == "Admin")
            {
                _notyf.Error("Yönetici Üye Silinemez!");
                return RedirectToAction("Index");
            }

            await _userRepository.DeleteAsync(model.Id);
            _notyf.Success("Üye Silindi...");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Profile()
        {
            var userIdStr = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            User? user = null;
            if (int.TryParse(userIdStr, out var userId))
            {
                user = await _userRepository.GetByIdAsync(userId);
            }

            if (user == null)
            {
                var userName = User.Claims.FirstOrDefault(c => c.Type == "UserName")?.Value;
                user = await _userRepository.Where(s => s.UserName == userName).FirstOrDefaultAsync();
            }

            if (user == null)
            {
                return RedirectToAction("Logout", "Home");
            }

            var userModel = _mapper.Map<RegisterModel>(user);
            userModel.Password = string.Empty;
            userModel.PasswordConfirm = string.Empty;
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(RegisterModel model)
        {
            var userIdStr = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            User? user = null;
            if (int.TryParse(userIdStr, out var userId))
            {
                user = await _userRepository.GetByIdAsync(userId);
            }

            if (user == null)
            {
                return RedirectToAction("Logout", "Home");
            }

            model.PhotoUrl = user.PhotoUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!string.IsNullOrWhiteSpace(model.Password) || !string.IsNullOrWhiteSpace(model.PasswordConfirm))
            {
                if (model.Password != model.PasswordConfirm)
                {
                    _notyf.Error("Parola Tekrarı Tutarsız!");
                    return View(model);
                }
            }

            if (_userRepository.Where(s => s.UserName == model.UserName && s.Id != user.Id).Any())
            {
                _notyf.Error("Girilen Kullanıcı Adı Kayıtlıdır!");
                return View(model);
            }

            if (_userRepository.Where(s => s.Email == model.Email && s.Id != user.Id).Any())
            {
                _notyf.Error("Girilen E-Posta Adresi Kayıtlıdır!");
                return View(model);
            }

            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Email = model.Email;
            user.Updated = DateTime.Now;

            if (model.PhotoFile != null)
            {
                var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
                var userPhotosDir = rootFolder.First(x => x.Name == "userPhotos").PhysicalPath!;
                var filename = Guid.NewGuid().ToString() + Path.GetExtension(model.PhotoFile.FileName);
                var photoPath = Path.Combine(userPhotosDir, filename);
                using var stream = new FileStream(photoPath, FileMode.Create);
                await model.PhotoFile.CopyToAsync(stream);
                user.PhotoUrl = filename;
            }

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                var salt = _config.GetValue<string>("AppSettings:MD5Salt");
                user.Password = _userRepository.MD5Hash(model.Password, salt);
            }

            await _userRepository.UpdateAsync(user);

            // Refresh authentication cookie claims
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
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            _notyf.Success("Kullanıcı Bilgileri Güncellendi.");
            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
