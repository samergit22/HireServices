using Graduate.Application.Contracts.Job;
using Graduate.Application.Interfaces.IServices;
using Graduate.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graduate.MVC.Controllers
{
    public class JobsController : Controller
    {

        private readonly IJobServices _jobService;

        public JobsController(IJobServices jobService)
        {
            _jobService = jobService;
        }

        // عرض قائمة الوظائف
        public IActionResult Index()
        {
            var jobs = _jobService.GetAllAsync();
            return View(jobs);
        }

        // عرض تفاصيل وظيفة معينة
        public IActionResult Details(int id)
        {
            var job = _jobService.GetAsync(id);
            if (job == null)
            {
                return NotFound();
            }
            return View(job);
        }

        // عرض نموذج إضافة وظيفة
        [Authorize(Roles = "Admin,SuperAdmin")]
        public IActionResult Create()
        {
            return View();
        }

        // إضافة وظيفة
        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Create(JobRequest job)
        {
            if (ModelState.IsValid)
            {
                await _jobService.AddAsync(job);
                return RedirectToAction(nameof(Index));
            }
            return View(job);
        }

        // عرض نموذج تعديل وظيفة
        [Authorize(Roles = "Admin,SuperAdmin")]
        public IActionResult Edit(int id)
        {
            var job = _jobService.GetAsync(id);
            if (job == null)
            {
                return NotFound();
            }
            return View(job);
        }

        // تعديل وظيفة
        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Edit(int id , JobRequest job)
        {
           
            if (ModelState.IsValid)
            {
                var updatedJob = await _jobService.UpdateAsync(id, job);
                return RedirectToAction(nameof(Index));
            }
            return View(job);
        }

        // حذف وظيفة
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            var job = _jobService.GetAsync(id);
            if (job == null)
            {
                return NotFound();
            }

            await _jobService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
