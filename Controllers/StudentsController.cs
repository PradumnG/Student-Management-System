using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Api.Data;
using StudentManagement.Api.Dtos;
using StudentManagement.Api.Models;

namespace StudentManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController(ApplicationDbContext db) : ControllerBase
{
    // GET: api/students?search=ram&courseId=1&branchId=2
    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentReadDto>>> GetAll(
        [FromQuery] string? search, [FromQuery] int? courseId, [FromQuery] int? branchId)
    {
        var q = db.Students
            .Include(s => s.Course)
            .Include(s => s.Branch)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim().ToLower();
            q = q.Where(s => s.FirstName.ToLower().Contains(search)
                          || s.LastName.ToLower().Contains(search)
                          || s.Email.ToLower().Contains(search));
        }
        if (courseId.HasValue) q = q.Where(s => s.CourseId == courseId);
        if (branchId.HasValue) q = q.Where(s => s.BranchId == branchId);

        var list = await q
            .OrderBy(s => s.AdmissionId)
            .Select(s => new StudentReadDto(
                s.AdmissionId, s.FirstName, s.LastName,
                s.CourseId, s.Course!.CourseName,
                s.BranchId, s.Branch!.BranchName,
                s.Year, s.ContactNo, s.Email, s.DOB, s.Address,
                s.MotherName, s.FatherName, s.ParentContactNo))
            .ToListAsync();

        return Ok(list);
    }

    // GET: api/students/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentReadDto>> GetById(int id)
    {
        var s = await db.Students
            .Include(x => x.Course).Include(x => x.Branch)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.AdmissionId == id);

        if (s is null) return NotFound();

        return new StudentReadDto(
            s.AdmissionId, s.FirstName, s.LastName,
            s.CourseId, s.Course!.CourseName,
            s.BranchId, s.Branch!.BranchName,
            s.Year, s.ContactNo, s.Email, s.DOB, s.Address,
            s.MotherName, s.FatherName, s.ParentContactNo);
    }

    // POST: api/students
    [HttpPost]
    public async Task<ActionResult<StudentReadDto>> Create(StudentCreateDto dto)
    {
        // Unique email check
        if (await db.Students.AnyAsync(x => x.Email == dto.Email))
            return ValidationProblem("Email already exists.");

        // Validate FK existence
        if (!await db.Courses.AnyAsync(c => c.CourseId == dto.CourseId))
            return ValidationProblem("Invalid CourseId.");
        if (!await db.Branches.AnyAsync(b => b.BranchId == dto.BranchId))
            return ValidationProblem("Invalid BranchId.");

        var s = new Student
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            CourseId = dto.CourseId,
            BranchId = dto.BranchId,
            Year = dto.Year,
            ContactNo = dto.ContactNo,
            Email = dto.Email.Trim(),
            DOB = dto.DOB.Date,
            Address = dto.Address.Trim(),
            MotherName = dto.MotherName.Trim(),
            FatherName = dto.FatherName.Trim(),
            ParentContactNo = dto.ParentContactNo
        };

        TryValidateModel(s);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        db.Students.Add(s);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = s.AdmissionId }, new StudentReadDto(
            s.AdmissionId, s.FirstName, s.LastName,
            s.CourseId, (await db.Courses.FindAsync(s.CourseId))!.CourseName,
            s.BranchId, (await db.Branches.FindAsync(s.BranchId))!.BranchName,
            s.Year, s.ContactNo, s.Email, s.DOB, s.Address,
            s.MotherName, s.FatherName, s.ParentContactNo));
    }

    // PUT: api/students/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, StudentUpdateDto dto)
    {
        var s = await db.Students.FindAsync(id);
        if (s is null) return NotFound();

        if (await db.Students.AnyAsync(x => x.Email == dto.Email && x.AdmissionId != id))
            return ValidationProblem("Email already exists.");

        if (!await db.Courses.AnyAsync(c => c.CourseId == dto.CourseId))
            return ValidationProblem("Invalid CourseId.");
        if (!await db.Branches.AnyAsync(b => b.BranchId == dto.BranchId))
            return ValidationProblem("Invalid BranchId.");

        s.FirstName = dto.FirstName.Trim();
        s.LastName = dto.LastName.Trim();
        s.CourseId = dto.CourseId;
        s.BranchId = dto.BranchId;
        s.Year = dto.Year;
        s.ContactNo = dto.ContactNo;
        s.Email = dto.Email.Trim();
        s.DOB = dto.DOB.Date;
        s.Address = dto.Address.Trim();
        s.MotherName = dto.MotherName.Trim();
        s.FatherName = dto.FatherName.Trim();
        s.ParentContactNo = dto.ParentContactNo;

        TryValidateModel(s);
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        await db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/students/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var s = await db.Students.FindAsync(id);
        if (s is null) return NotFound();

        db.Students.Remove(s);
        await db.SaveChangesAsync();
        return NoContent();
    }
}