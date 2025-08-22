using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Api.Data;

namespace StudentManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await db.Courses.AsNoTracking().ToListAsync());
}