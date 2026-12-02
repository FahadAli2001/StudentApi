using System.ComponentModel.DataAnnotations;

public class CreateStudentDTO
{
    [Required,MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [Required,EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Range(5,100)]
    public int Age { get; set; }
}


public class UpdateStudentDto : CreateStudentDTO {}

public class StudentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
}