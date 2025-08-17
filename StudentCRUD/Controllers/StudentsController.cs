using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentCRUD.Models;
using StudentCRUD.Services;

namespace StudentCRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public ActionResult<List<Students>> GetAll()
        {
            var student = _studentService.GetAll();
            return Ok(student);
        }

        [HttpGet("{id}")]
        public ActionResult<Students> GetById(int id)
        {
            var student = _studentService.GetById(id);
            if(student == null) return NotFound($"Students with an id{id} not found");
            return Ok(student);
        }

        [HttpPost]
        public ActionResult<Students> Add(Students newStudents)
        {
            var studentadd = _studentService.Add(newStudents);
            return CreatedAtAction(nameof(GetById), new { id = newStudents.Id }, newStudents);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var exists = _studentService.GetById(id);
            if (exists == null) return NotFound("not found");
            var dele = _studentService.Delete(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id,Students updStudents)
        {
            var exist = _studentService.GetById(id);
            if (exist == null) return NotFound("The given students not found");
            var stu = _studentService.Update(exist);
            return NoContent();

            

        }
    }
}
