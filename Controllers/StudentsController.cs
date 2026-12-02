using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly IStudentService _service;
    public StudentsController(IStudentService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _service.GetByIdAsync(id);
        if (student is null) return NotFound($"Student {id} not found.");
        return Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateStudentDTO dto)
    {
        var student = await _service.CreateAsync(dto);
        if (student is null) return Conflict(new { error = "Email already exists." });
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateStudentDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        if (!updated) return NotFound($"Student {id} not found.");
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound($"Student {id} not found.");
        return NoContent();
    }
}