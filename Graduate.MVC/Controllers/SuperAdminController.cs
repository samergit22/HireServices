using Graduate.Application.Contracts.Admin;
using Graduate.Application.Contracts.Job;
using Graduate.Application.Contracts.Techinican;
using Graduate.Application.Contracts.User;
using Graduate.Application.Interfaces.IServices;
using Graduate.Data.Models;
using Graduate.Info.Services;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Graduate.MVC.Controllers
{
    public class SuperAdminController : Controller
    {
        private readonly UserRoleService _userRoleService;
        private readonly IUserService _userService;
        private readonly ITechinicanServices _technicianService;
        private readonly UserManager<User> _userManager;
        private readonly IJobServices _jobService;
        private readonly IReviewService _reviewService;
        private readonly IAdminManagementService _adminManagementService;
        private readonly IContactService _contactService;


        public SuperAdminController(UserRoleService userRoleService
            , IUserService userService,
            ITechinicanServices technicianService,
            UserManager<User> userManager,
            IJobServices jobService,
            IReviewService reviewService,
            IAdminManagementService adminManagementService,
            IContactService contactService
            )
            
        {
            _userRoleService = userRoleService;
            _userService = userService;
            _technicianService = technicianService;
            _jobService = jobService;
            _reviewService = reviewService;
            _userManager = userManager;
            _adminManagementService = adminManagementService;
            _contactService = contactService;
           
        }

        [Authorize(Roles = "Admin, SuperAdmin")]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            var usersCount = _userService.GetTotalUsers();
            var jobsCount = _jobService.GetTotalJobs();
            var requestsCount = _technicianService.GetTotalTechnicians(); 
            var reviewsCount = _reviewService.GetTotalReviews();
            var techniciansCount = _technicianService.GetTotalTechnicians();

            var viewModel = new ReportsViewModel
            {
                TotalUsers = usersCount,
                TotalJobs = jobsCount,
                TotalRequests = requestsCount,
                TotalReviews = reviewsCount,
                TotalTechnicians = techniciansCount
            };

            if (_userRoleService.IsSuperAdmin())
            {
                return View("Dashboard" , viewModel);
            }
            else if (_userRoleService.IsAdmin())
            {
                return View("AdminPanel" , viewModel);
            }
            else if (_userRoleService.IsUser())
            {
                return RedirectToAction("Profile", "User");
            }
            else
            {
                return RedirectToAction("AccessDenied", "Home");
            }

        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> AdminList()
        {
            var users = _userManager.Users.ToList();
            var userRoles = new Dictionary<string, IList<string>>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userRoles[user.Id] = roles;
            }

            ViewBag.UserRoles = userRoles;
            return View(users);
        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> PromoteToAdmin(string userId)
        {
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    TempData["Error"] = "User not found";
                    return RedirectToAction("AdminList");
                }

                var result = await _userManager.AddToRoleAsync(user, "Admin");
                if (result.Succeeded)
                {
                    TempData["Success"] = "User promoted to Admin successfully.";
                }
                else
                {
                    TempData["Error"] = "Failed to promote user to Admin.";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("AdminList");
        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> DemoteToUser(string userId)
        {
            try
            {
                await _adminManagementService.DemoteAdminToUserAsync(userId);
                return RedirectToAction("AdminList");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("AdminList");
            }
        }

        [Authorize(Roles = "SuperAdmin")]
        public IActionResult ViewReports()
        {
            var usersCount =  _userService.GetTotalUsers();
            var jobsCount =  _jobService.GetTotalJobs();
            var requestsCount =  _technicianService.GetTotalTechnicians();
            var reviewsCount =  _reviewService.GetTotalReviews();
            var techniciansCount = _technicianService.GetTotalTechnicians();

            var viewModel = new ReportsViewModel
            {
                TotalUsers = usersCount,
                TotalJobs = jobsCount,
                TotalRequests = requestsCount,
                TotalReviews = reviewsCount,
                TotalTechnicians = techniciansCount

            };

            return View(viewModel);

        }
        public IActionResult ActivityMonitor()
        {
            return View();
        }
 
        [HttpPost]
        public async Task<IActionResult> AcceptTechnicianData(int id)
        {
            var pendingTechs = await _adminManagementService.AcceptTechnicianAsync(id);
            if (!pendingTechs)
                return NotFound();
            TempData["Success"] = "تم قبول الفني بنجاح.";
            return RedirectToAction("PendingTechnicians");
        }
        public async Task<IActionResult> PendingTechnicians()
        {
            var pendingTechs = await _adminManagementService.GetPendingTechniciansAsync();
            return View(pendingTechs);
        }
        [HttpPost]
        public async Task<IActionResult> RejectTechnicianData(int id)
        {
            var result = await _adminManagementService.RejectTechnicianAsync(id);
            if (!result)
                return NotFound();

            TempData["Success"] = "تم رفض الفني بنجاح.";
            return RedirectToAction("PendingTechnicians");
        }
        public async Task<IActionResult> AllUsers()
        {
            var users = await _userManager.Users.ToListAsync();
            var userResponses = users.Adapt<List<UserResponse>>();
            return View(userResponses);
        }
        public async Task<IActionResult> AllTechnicians()
        {
            var technicians = await _technicianService.AllAsync();
            return View(technicians);

        }
        public async Task<IActionResult> TechnicianDetails(string id)
        {
            var technician = await _technicianService.GetTechnicianByUserIdAsync(id);
            if (technician == null)
                return NotFound();
            return View(technician);
        }

        public async Task<IActionResult> TechnicianEdit(string id)
        {
            var technician = await _technicianService.GetTechnicianByUserIdAsync(id);
            if (technician == null) return NotFound();
            return View(technician);
        }

        [HttpPost]
        public async Task<IActionResult> TechnicianEdit(int id, TechinicanRequest technicianRequest)
        {
            if (ModelState.IsValid)
            {
                var updatedTechnician = await _technicianService.UpdateAsync(id, technicianRequest);
                if (updatedTechnician == null) return NotFound();
                TempData["Success"] = "تم تحديث الفني بنجاح";
                return RedirectToAction(nameof(AllTechnicians));
            }
            return View(technicianRequest);
        }

        public IActionResult Settings()
        {
            return View();
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> ManageJobs()
        {
            var jobs = await _jobService.GetAllAsync();
            return View(jobs);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult CreateJob()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> CreateJob(JobRequest jobRequest)
        {
            if (ModelState.IsValid)
            {
                await _jobService.AddAsync(jobRequest);
                TempData["Success"] = "تمت إضافة الوظيفة بنجاح";
                return RedirectToAction(nameof(ManageJobs));
            }
            return View(jobRequest);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> EditJob(int id)
        {
            var job = await _jobService.GetAsync(id);
            if (job == null) return NotFound();
            return View(job);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> EditJob(int id, JobRequest jobRequest)
        {
            if (ModelState.IsValid)
            {
                var updatedJob = await _jobService.UpdateAsync(id, jobRequest);
                if (updatedJob == null) return NotFound();

                TempData["Success"] = "تم تحديث الوظيفة بنجاح";
                return RedirectToAction(nameof(ManageJobs));
            }
            return View(jobRequest);
        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> DeleteJob(int id)
        {
            var result = await _jobService.DeleteAsync(id);
            if (result)
                TempData["Success"] = "تم حذف الوظيفة بنجاح";
            else
                TempData["Error"] = "فشل في حذف الوظيفة";

            return RedirectToAction(nameof(ManageJobs));
        }

        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> ViewMessages()
        {
            var messages = await _contactService.GetAllMessagesAsync();
            return View(messages);
        }

    }
}
