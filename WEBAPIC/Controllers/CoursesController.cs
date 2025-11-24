using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WEBAPIC.Models;
using WEBAPIC.Request;
using WEBAPIC.Response;

namespace WEBAPIC.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly SchoolContext _context;

        public CoursesController(SchoolContext context)
        {
            _context = context;
        }

        // GET ALL
        [HttpGet]
        public IEnumerable<CourseResponse> GetAll()
        {
            var courses = _context.Courses
                .Where(c => c.Active == true)
                .ToList();

            var response = courses.Select(c => new CourseResponse
            {
                Id = c.CourseID,
                Name = c.Name,
                Credit = c.Credit
            });

            return response;
        }

        // INSERT
        [HttpPost]
        public void Insert(CourseRequestInsert request)
        {
            Course course = new Course
            {
                Name = request.Name,
                Credit = request.Credit,
                Active = true
            };

            _context.Courses.Add(course);
            _context.SaveChanges();
        }

        // UPDATE
        [HttpPut]
        public void Update(int id, CourseRequestInsert request)
        {
            var course = _context.Courses.Find(id);

            if (course != null)
            {
                course.Name = request.Name;
                course.Credit = request.Credit;

                _context.SaveChanges();
            }
        }

        // DELETE LÓGICO
        [HttpDelete]
        public void Delete(int id)
        {
            var course = _context.Courses.Find(id);

            if (course != null)
            {
                course.Active = false;
                _context.SaveChanges();
            }
        }
    }
}
