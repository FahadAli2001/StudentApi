using Microsoft.EntityFrameworkCore;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _db;
    public StudentRepository(AppDbContext db) => _db = db;

    public async Task DeleteAsync(Student student)
    {
        _db.Students.Remove(student);
        await _db.SaveChangesAsync();
    }

    public async Task<Student> AddAsync(Student student)
    {
        _db.Students.Add(student);
        await _db.SaveChangesAsync();
        return student;
    }

    public async Task<List<Student>> GetAllAsync()
    {
        return await _db.Students.AsNoTracking().ToListAsync();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        return await _db.Students.FindAsync(id);
    }

    public async Task<bool> IsEmailExsist(string email)
    {
        return await _db.Students.AnyAsync(s => s.Email == email);
    }

    public async Task UpdateAsync(Student student)
    {
        _db.Students.Update(student);
        await _db.SaveChangesAsync();
    }
}