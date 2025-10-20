using Graduate.Application.Contracts.Admin;
using Graduate.Application.Contracts.Job;
using Graduate.Application.Contracts.User;
using Graduate.Application.Interfaces.IServices;
using Graduate.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Security.Claims;

namespace Graduate.MVC.Controllers
{
    [Authorize(Roles = "Admin , SuperAdmin")]
    public class AdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly ITechinicanServices _techService;
        private readonly IJobServices _jobService;
        private readonly IReviewService _reviewService;
        private readonly IContactService _contactService;
        private readonly IPasswordHasher<User> _passwordHasher;
        private readonly UserManager<User> _userManager;

        public AdminController(
            IUserService userService,
            ITechinicanServices techService,
            IJobServices jobService,
            IReviewService reviewService,
            IContactService contactService,
            IPasswordHasher<User> passwordHasher,
            UserManager<User> userManager)
        {
            _userService = userService;
            _techService = techService;
            _jobService = jobService;
            _reviewService = reviewService;
            _contactService = contactService;
            _passwordHasher = passwordHasher;
            _userManager = userManager;
        }
        public async Task<IActionResult> Profile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _userService.GetUser(userId);

            if (user == null)
                return NotFound();

            var recentJobs = (await _jobService.GetAllAsync())
           .Take(5)
           .ToList();

            var roles = new List<string> { user.IsTechnician ? "Technician" : "User" };
            if (user.IsTechnician) roles.Add("Techinican");
            var model = new UserProfileViewModel
            {
                Id = user.Id,
                Name = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                Roles = roles.ToList(),
                RecentActivities = recentJobs.ToList(),
                AvailableActions = roles.Contains("SuperAdmin")
                    ? new List<string> { "إدارة المستخدمين", "عرض الرسائل", "إحصائيات كاملة" }
                    : new List<string> { "عرض ملفي", "تعديل بياناتي", "تغيير كلمة المرور" }
            };

            return View(model);
        }

        public async Task<IActionResult> Dashboard()
        {
            var model = new AdminDashboardViewModel
            {
                TotalUsers =  _userService.GetTotalUsers(),
                TotalTechnicians =  _techService.GetTotalTechnicians(),
                TotalJobs =  _jobService.GetTotalJobs(),
                TotalReviews =  _reviewService.GetTotalReviews(),
                MessagesCount =  (_contactService.GetAllMessagesAsync()).Result.Count()
            };

            return View(model);
        }
        public async Task<IActionResult> AllUsers()
        {
            var users = await _userService.GetUsers();
            var userResponses = users.Select(u => new UserResponse(
      u.Id,
      u.FirstName,
      u.LastName,
      u.NationalId,
      u.Email,
      u.PhoneNumber,
      u.CreatedDate,
      u.IsTechnician
  )).ToList();

            return View(userResponses);
        }
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userService.GetUser(id); 

            if (user == null)
            {
                return NotFound();
            }
            var userResponse = new UserResponse
                (user.Id,
                 user.FirstName,
                 user.LastName,
                 user.NationalId,
                 user.Email,
                 user.PhoneNumber,
                 user.CreatedDate,
                 user.IsTechnician
                );

            return View(userResponse);
        }
        public async Task<IActionResult> Technicians()
        {
            var technicians = await _techService.AllAsync();
            return View(technicians);
        }
        public async Task<IActionResult> TechnicianDetails(int id)
        {
            var technician = await _techService.GetTechnicianByIdAsync(id);

            if (technician == null)
                return NotFound();

            return View(technician);
        }

        public async Task<IActionResult> Jobs()
        {
            var jobs = await _jobService.GetAllAsync();
            return View(jobs);
        }
        public async Task<IActionResult> Reviews()
        {
            var reviews = await _reviewService.GetAllAsync();
            return View(reviews);
        }
        public async Task<IActionResult> Messages()
        {
            var messages = await _contactService.GetAllMessagesAsync();
            return View(messages);
        }
       
        public async Task<IActionResult> DeleteUser(string id)
        {
            var result = await _userService.DeleteAsync(id);
            if (result)
            {
                TempData["Success"] = "User deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to delete user.";
            }
            return RedirectToAction("Users");
        }
        public async Task<IActionResult> DeleteTechnician(int id)
        {
            var result = await _techService.DeleteAsync(id);
            if (result)
            {
                TempData["Success"] = "Technician deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to delete technician.";
            }
            return RedirectToAction("Technicians");
        }
        public async Task<IActionResult> DeleteJob(int id)
        {
            var result = await _jobService.DeleteAsync(id);
            if (result)
            {
                TempData["Success"] = "Job deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to delete job.";
            }
            return RedirectToAction("Jobs");
        }

        public async Task<IActionResult> DeleteReview(int id)
        {
            var result = await _reviewService.DeleteAsync(id);
            if (result)
            {
                TempData["Success"] = "Review deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to delete review.";
            }
            return RedirectToAction("Reviews");
        }
        
        public async Task<IActionResult> ToggleTechnicianStatus(int id)
        {
            var result = await _techService.TogglePublishStatusAsync(id);
            if (result)
            {
                TempData["Success"] = "Technician status updated successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to update technician status.";
            }
            return RedirectToAction("Technicians");
        }
        public async Task<IActionResult> ToggleJobStatus(int id , JobRequest job)
        {
            var result = await _jobService.UpdateAsync(id , job);
            if (result != null)
            {
                TempData["Success"] = "Job status updated successfully.";
            }
            else
            {
                TempData["Error"] = "Failed to update job status.";
            }

            return RedirectToAction("Jobs");
        }      
        public async Task<IActionResult> SearchUsers(string name)
        {
            var users = await _userService.FindUsersByNameAsync(name);
            return View("Users", users);
        }
        public async Task<IActionResult> SearchTechnicians(string name)
        {
            var technicians = await _techService.SearchByNameAsync(name);
            return View("Technicians", technicians);
        }
        public async Task<IActionResult> SearchJobs(string name)
        {
            var jobs = await _jobService.SearchByNameAsync(name);
            return View("Jobs", jobs);
        }
       

    }
}
