using EntityFramework.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.Threading.Tasks;

namespace EntityFramework.Controllers
{

    [Route("api/AppController/[Controller]")]
    [ApiController]
    public class AppController : Controller
    {
        private readonly PlacementDbContext _placementDbContext;

        public AppController(PlacementDbContext placementDbContext)
        {
            _placementDbContext = placementDbContext;
        }


        [HttpGet("GetCompnay/")]
        public IActionResult getCompany()
        {
            var company = _placementDbContext.Companies.ToList();

            return Ok(company);
        }

        [HttpGet("GetApplication/")]
        public IActionResult getApplication()
        {
           var applications = _placementDbContext.Applications.ToList();
            return Ok(applications);
        }


        [HttpGet("GetJobs/")]
        public IActionResult getJobs()
        {
            var jobs = _placementDbContext.Jobs.ToList();
            return Ok(jobs);
        }


        [HttpGet("PlacementDrife/")]
        public IActionResult getPlacementDrife()
        {
            var placementDrive = _placementDbContext.PlacementDrives.ToList();
            return Ok(placementDrive);
        }


        [HttpGet("ShortlistedStudent/")]
        public IActionResult getSortlistedStudent()
        {
            var sortlistedStudenet =  _placementDbContext.ShortlistedStudents.ToList();
            return Ok(sortlistedStudenet);
        }










        [HttpGet("GetJobs/{id:int}")]
        public IActionResult getJobs(int id)
        {
            var jobs = _placementDbContext.Jobs.Find(id);
            return Ok(jobs);
        }



        [HttpPost("Apply/")]
        public async Task<IActionResult> Apply(Application apply)
        {


            var student = _placementDbContext.Students.FirstOrDefault(s => s.StudentId == apply.StudentId);
            if (student == null)
                return BadRequest(new { message = "Student not found" });


            var job = _placementDbContext.Jobs.FirstOrDefault(j => j.JobId == apply.JobId);

            if (job == null)
                return BadRequest(new { message = "Job not found"});

            if (job.IsActive != true)
                return BadRequest(new { message = "Job is not Active now..!" });

            var allreadyApplied = await _placementDbContext.Applications.AnyAsync(a => a.StudentId == apply.StudentId);

            if (allreadyApplied)
                return BadRequest(new { msg = "You already applied..!" });


            apply.AppliedDate = DateTime.Now;
            apply.Status = "Applied";


            await _placementDbContext.Applications.AddAsync(apply);
            await _placementDbContext.SaveChangesAsync();
            return Ok(new { message = "Successfully Applied..", msg = apply });
        }

    }
}
