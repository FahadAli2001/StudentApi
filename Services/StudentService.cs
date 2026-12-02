public class StudentService : IStudentService
{
    private readonly IStudentRepository _repo;
    public StudentService(IStudentRepository repo) => _repo = repo;

    public async Task<StudentDto?> CreateAsync(CreateStudentDTO dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await _repo.IsEmailExsist(email)) 
        {
            return null;
        }

        var student = new Student


        {
            Name = dto.Name.Trim(),
            Email = email,
            Age = dto.Age
        };

        await _repo.AddAsync(student);
        return ToDto(student);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await _repo.GetByIdAsync(id);
        if (student is null) return false;

        await _repo.DeleteAsync(student);
        return true;
    }

    public async Task<List<StudentDto>> GetAllAsync()
    {
        var students = await _repo.GetAllAsync();
        return students.Select(ToDto).ToList();
    }

    public async Task<StudentDto?> GetByIdAsync(int id)
    {
        var student = await _repo.GetByIdAsync(id);
        return student is null ? null : ToDto(student);
    }

    public async Task<bool> UpdateAsync(int id, UpdateStudentDto dto)
    {
        var student = await _repo.GetByIdAsync(id);
        if (student is null) return false;

        student.Name = dto.Name.Trim();
        student.Email = dto.Email.Trim().ToLowerInvariant();
        student.Age = dto.Age;

        await _repo.UpdateAsync(student);
        return true;
    }


    private static StudentDto ToDto(Student s) => new()
    {
        Id = s.Id,
        Name = s.Name,
        Email = s.Email,
        Age = s.Age
    };
}