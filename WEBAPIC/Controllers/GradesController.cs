using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WEBAPIC.Models;
using WEBAPIC.Request;
using WEBAPIC.Response;

namespace WEBAPIC.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GradesController : ControllerBase
    {
        private readonly SchoolContext _context;

        public GradesController(SchoolContext context)
        {
            _context = context;
        }

        // GET ALL
        [HttpGet]
        public IEnumerable<GradeResponseGet> GetAll()
        {
            var grades = _context.Grades
                .Where(g => g.Active == true)
                .ToList();

            var response = grades.Select(g => new GradeResponseGet
            {
                Name = g.Name,
                GradeValue = g.GradeValue
            });

            return response;
        }

        // INSERT
        [HttpPost]
        public void Insert(GradeRequestInsert request)
        {
            Grade grade = new Grade
            {
                
                Name = request.Name,
                GradeValue = request.GradeValue,
                Description = "",
                Active = true
            };

            _context.Grades.Add(grade);
            _context.SaveChanges();
        }

        // UPDATE
        [HttpPut("{id}")]
        public void Update(int id, GradeRequestInsert request)
        {
            var grade = _context.Grades.Find(id);

            if (grade != null)
            {
                
                grade.Name = request.Name;
                grade.GradeValue = request.GradeValue;

                _context.SaveChanges();
            }
        }

        // DELETE LÓGICO
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var grade = _context.Grades.Find(id);

            if (grade != null)
            {
                grade.Active = false;
                _context.SaveChanges();
            }
        }
    }
}
