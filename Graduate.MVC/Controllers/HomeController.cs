using Graduate.Application.Contracts.Admin;
using Graduate.Application.Interfaces.IServices;
using Graduate.Data.Models;
using Graduate.MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Graduate.MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly IUserService _userService;
        private readonly IJobServices _jobServices;
        private readonly ITechinicanServices _technicianService;
        private readonly IReviewService _reviewService;
        private readonly IContactService _contactService;
        public HomeController(ILogger<HomeController> logger,
            SignInManager<User> signIn ,
            UserManager<User> userManager,
            IUserService userService,
            ITechinicanServices technicianService,
            IJobServices jobService,
            IReviewService reviewService,
            IContactService contactService
            )
        {
            _logger = logger;
            _signInManager = signIn;
            _userManager = userManager;
            _userService = userService;
            _technicianService = technicianService;
            _jobServices = jobService;
            _reviewService = reviewService;
            _contactService = contactService;
        }

        public IActionResult Index()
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
        public IActionResult AccessDenied()
        {
            return View();
        }
        [HttpGet]
        public IActionResult NotFound()
        {
            return View();
        }
        [HttpGet]
        public IActionResult BadRequest()
        {
            return View();
        }
        [HttpGet]
        public IActionResult InternalServerError()
        {
            return View();
        }
        [HttpGet]
        public IActionResult ServiceUnavailable()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Unauthorized()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Forbidden()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Conflict()
        {
            return View();
        }
        [HttpGet]
        public IActionResult GatewayTimeout()
        {
            return View();
        }
        [HttpGet]
        public IActionResult NotAcceptable()
        {
            return View();
        }
        [HttpGet]
        public IActionResult PreconditionFailed()
        {
            return View();
        }
        [HttpGet]
        public IActionResult UnprocessableEntity()
        {
            return View();
        }
        [HttpGet]
        public IActionResult TooManyRequests()
        {
            return View();
        }
        [HttpGet]
        public IActionResult MovedPermanently()
        {
            return View();
        }
        [HttpGet]
        public IActionResult TemporaryRedirect()
        {
            return View();
        }
        [HttpGet]
        public IActionResult PermanentRedirect()
        {
            return View();
        }
        [HttpGet]
        public IActionResult NotModified()
        {
            return View();
        }
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            var usersCount = _userService.GetTotalUsers();
            var jobsCount = _jobServices.GetTotalJobs();
            var requestsCount = _technicianService.GetTotalTechnicians(); // √Ê ÿ·»«  Õ”» „‰ÿﬁﬂ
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
            return View(viewModel);

        }
        public IActionResult AdminPanel()
        {
            return View();
        }


        [Authorize(Roles = "User, Technician, Admin, SuperAdmin")]
        public async Task<IActionResult> UserProfile()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("AccessDenied", "Home");

            var recentJobs = await _jobServices.GetAllAsync(); // Ì„ﬂ‰ﬂ  Œ’Ì’Â« Õ”» «·‰‘«ÿ
            var model = new UserProfileViewModel
            {
                Name = user.UserName,
                Email = user.Email,
                RecentActivities = recentJobs.ToList(), // ﬂ„À«·
                Roles = (await _userManager.GetRolesAsync(user)).ToList()
            };

            return View(model);


        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Contact(ContactRequest request)
        {
            if (!ModelState.IsValid)
                return View(request);

            // ﬁ„ »Õ›Ÿ «·—”«·… ›Ì ﬁ«⁄œ… «·»Ì«‰«  √Ê √—”·Â« ··»—Ìœ
            await _contactService.SaveMessageAsync(request);

            TempData["Success"] = " „ ≈—”«· —”«· ﬂ »‰Ã«Õ. ”‰ﬁÊ„ »«·—œ ﬁ—Ì»«.";
            return RedirectToAction("Contact");
        }
        public IActionResult UserList()
        {
            return View();
        }
        public IActionResult UserDetails()
        {
            return View();
        }
        public IActionResult UserEdit()
        {
            return View();
        }
        public IActionResult UserDelete()
        {
            return View();

        }
    }
}
