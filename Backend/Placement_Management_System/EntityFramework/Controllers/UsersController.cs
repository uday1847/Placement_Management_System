using EntityFramework.Models;
//using Microsoft.AspNetCore.Components.Web.Virtualization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace EntityFramework.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly PlacementDbContext _placementDbContext;
        public UsersController(PlacementDbContext placementDbContext) {
            _placementDbContext = placementDbContext;
            
        }
        //public IActionResult Index()
        //{
        //    return Ok("success");
        //}

        [HttpGet("GetAllUser")]
        public IActionResult GetAllUser()
        {

            var users = _placementDbContext.Users.ToList();
            Console.WriteLine("GetAll User Mothod  Executed" + users);
            return Ok(users);
        }


        [HttpGet("GetUser/{id:int}")]
        public async Task<IActionResult> GetUser(int id) {

            var users = await _placementDbContext.Users.FirstOrDefaultAsync(u => u.UserId == id);

            if (users == null)
                return NotFound(new { message = "User Not Found" });

            return Ok(users);
        }



        [HttpPost("AddStudent/")]
        public async Task<IActionResult> AddUser([FromBody] Student student)
        {


            //var user = new User
            //{
            //    Name = student.User.Name,
            //    Email = student.User.Email,
            //    PasswordHash = student.User.PasswordHash,
            //    Role = "Student"
            //};

            //await _placementDbContext.Users.AddAsync(user);
            //await _placementDbContext.SaveChangesAsync();

            //student.UserId = user.UserId;

            var existedUser = _placementDbContext.Users.FirstOrDefaultAsync(u => u.UserId == student.UserId && u.Role == "Student");
            if (existedUser == null)
            {
                return NotFound(new { message1 = "User id not Found..!", message = "Please First Create User and then Create Student " });
            }
                        

            await _placementDbContext.Students.AddAsync(student);
            var result = await _placementDbContext.SaveChangesAsync();

            if (result > 0)
            {
                return Ok(new { student, messager = "Student And User Created successfully" });
            }

            return BadRequest(new { result, message = "Something want to wrong" });
        }

        [HttpPost("AddUser/")]
        public async Task<IActionResult> AddUser(User user)
        {

            if(!ModelState.IsValid)
                 return BadRequest(ModelState);

            if( await _placementDbContext.Users.AnyAsync(u => u.Email == user.Email))
                 return BadRequest("Email Allready Existed..!");

            if (user.Role == "Student")
                return BadRequest("Please Execute addStudent Method..!");

            var result = await _placementDbContext.Users.AddAsync(user);
            await _placementDbContext.SaveChangesAsync();


            return Ok(new {user,message= "User Created Successfully..!"});

        }


        

        [HttpPut("UpdateUser/")]
        public async Task<IActionResult> updateUser([FromBody] User user)
        {
            if (user == null)
                return BadRequest("Invalide User Data");

            var existingUser = await _placementDbContext.Users.FirstOrDefaultAsync(u => u.UserId == user.UserId);

            if(existingUser == null)
                  return NotFound("User id Not Found");

            existingUser.Email = user.Email;
            existingUser.Role = user.Role;
            existingUser.Name = user.Name;
            existingUser.PasswordHash = user.PasswordHash;

            await _placementDbContext.SaveChangesAsync();

            return Ok(new { message = "User updated successfully", existingUser });
        }
    }
}
