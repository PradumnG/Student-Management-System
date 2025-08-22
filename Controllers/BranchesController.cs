using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Api.Data;

namespace StudentManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BranchesController(ApplicationDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int? courseId)
    {
        var query = db.Branches.AsNoTracking().AsQueryable();
        if (courseId.HasValue) query = query.Where(b => b.CourseId == courseId);
        return Ok(await query.ToListAsync());
    }
}
