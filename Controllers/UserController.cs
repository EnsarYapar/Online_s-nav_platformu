using AspNetCoreHero.ToastNotification.Abstractions;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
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
        private readonly IMapper _mapper;
        private readonly INotyfService _notyf;
        private readonly IFileProvider _fileProvider;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ExamAssignmentRepository _examAssignmentRepository;

        public UserController(
            IMapper mapper,
            INotyfService notyf,
            IFileProvider fileProvider,
            UserManager<AppUser> userManager,
            RoleManager<AppRole> roleManager,
            SignInManager<AppUser> signInManager,
            ExamAssignmentRepository examAssignmentRepository)
        {
            _mapper = mapper;
            _notyf = notyf;
            _fileProvider = fileProvider;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
            _examAssignmentRepository = examAssignmentRepository;
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var userModels = _mapper.Map<List<UserModel>>(users);
            return View(userModels);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Add()
        {
            return View(new UserModel());
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Add(UserModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Password))
            {
                ModelState.AddModelError("Password", "Parola Giriniz!");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new AppUser
            {
                FullName = model.FullName,
                UserName = model.UserName,
                Email = model.Email,
                PhotoUrl = "no-img.png"
            };

            var identityResult = await _userManager.CreateAsync(user, model.Password!);
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                    _notyf.Error(item.Description);
                }
                return View(model);
            }

            if (!await _roleManager.RoleExistsAsync("Uye"))
            {
                await _roleManager.CreateAsync(new AppRole { Name = "Uye" });
            }

            await _userManager.AddToRoleAsync(user, "Uye");
            _notyf.Success("Üye Eklendi");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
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
        public async Task<IActionResult> Update(UserModel model)
        {
            if (!ModelState.IsValid || string.IsNullOrEmpty(model.Id))
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                _notyf.Error("Üye Bulunamadı!");
                return RedirectToAction("Index");
            }

            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Email = model.Email;

            var identityResult = await _userManager.UpdateAsync(user);
            if (!identityResult.Succeeded)
            {
                foreach (var item in identityResult.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                    _notyf.Error(item.Description);
                }
                return View(model);
            }

            _notyf.Success("Üye Güncellendi");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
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
            if (string.IsNullOrEmpty(model.Id))
            {
                return RedirectToAction("Index");
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                _notyf.Error("Üye Bulunamadı!");
                return RedirectToAction("Index");
            }

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                _notyf.Error("Yönetici Üye Silinemez!");
                return RedirectToAction("Index");
            }

            var assignments = await _examAssignmentRepository.Where(a => a.UserId == user.Id).ToListAsync();
            foreach (var item in assignments)
            {
                await _examAssignmentRepository.DeleteAsync(item.Id);
            }

            await _userManager.DeleteAsync(user);
            _notyf.Success("Üye Silindi");
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UserRole(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                _notyf.Error("Üye Bulunamadı!");
                return RedirectToAction("Index");
            }

            ViewBag.UserFullName = user.FullName;
            var roles = await _roleManager.Roles.ToListAsync();
            var userRoleModels = new List<UserRoleModel>();
            foreach (var role in roles)
            {
                var userRoleModel = new UserRoleModel
                {
                    UserId = id,
                    RoleId = role.Id,
                    RoleName = role.Name ?? "",
                    IsInRole = await _userManager.IsInRoleAsync(user, role.Name ?? "")
                };
                userRoleModels.Add(userRoleModel);
            }

            return View(userRoleModels);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UserRoleAdd(string id, string userId)
        {
            var role = await _roleManager.FindByIdAsync(id);
            var user = await _userManager.FindByIdAsync(userId);
            if (role != null && user != null && role.Name != null)
            {
                await _userManager.AddToRoleAsync(user, role.Name);
                _notyf.Success("Yetki Eklendi");
            }

            return RedirectToAction("UserRole", new { id = userId });
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UserRoleDelete(string id, string userId)
        {
            var role = await _roleManager.FindByIdAsync(id);
            var user = await _userManager.FindByIdAsync(userId);
            if (role == null || user == null || role.Name == null)
            {
                return RedirectToAction("Index");
            }

            var currentUserId = _userManager.GetUserId(User);
            if (user.Id == currentUserId && role.Name == "Admin")
            {
                _notyf.Error("Aktif oturumdaki yöneticinin Admin yetkisi kaldırılamaz!");
                return RedirectToAction("UserRole", new { id = userId });
            }

            await _userManager.RemoveFromRoleAsync(user, role.Name);
            _notyf.Success("Yetki Kaldırıldı");
            return RedirectToAction("UserRole", new { id = userId });
        }

        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Logout", "Home");
            }

            var userModel = _mapper.Map<RegisterModel>(user);
            userModel.Password = "";
            userModel.PasswordConfirm = "";
            return View(userModel);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(RegisterModel model)
        {
            var user = await _userManager.GetUserAsync(User);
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

            user.FullName = model.FullName;
            user.UserName = model.UserName;
            user.Email = model.Email;

            if (model.PhotoFile != null)
            {
                var rootFolder = _fileProvider.GetDirectoryContents("wwwroot");
                var filename = Guid.NewGuid().ToString() + Path.GetExtension(model.PhotoFile.FileName);
                var photoPath = Path.Combine(rootFolder.First(x => x.Name == "userPhotos").PhysicalPath!, filename);
                using var stream = new FileStream(photoPath, FileMode.Create);
                await model.PhotoFile.CopyToAsync(stream);
                user.PhotoUrl = filename;
            }

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                foreach (var item in updateResult.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                    _notyf.Error(item.Description);
                }
                return View(model);
            }

            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passResult = await _userManager.ResetPasswordAsync(user, token, model.Password);
                if (!passResult.Succeeded)
                {
                    foreach (var item in passResult.Errors)
                    {
                        ModelState.AddModelError("", item.Description);
                        _notyf.Error(item.Description);
                    }
                    return View(model);
                }
            }

            var userClaims = await _userManager.GetClaimsAsync(user);
            var photoClaims = userClaims.Where(c => c.Type == "PhotoUrl").ToList();
            if (photoClaims.Count > 0)
            {
                await _userManager.RemoveClaimsAsync(user, photoClaims);
            }
            await _userManager.AddClaimAsync(user, new Claim("PhotoUrl", user.PhotoUrl ?? "no-img.png"));
            await _signInManager.RefreshSignInAsync(user);

            _notyf.Success("Kullanıcı Bilgileri Güncellendi");
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction("Index", "Admin");
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
