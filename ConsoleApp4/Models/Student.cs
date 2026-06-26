namespace ConsoleApp4.Models;

internal class Student
{
    private DateOnly birthdate;
    private int groupid;

    public string Name { get; set; }

    public string Surname { get; set; }

    public DateOnly BirthDate { 
        get => birthdate;
        set
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            if (value > today.AddYears(-18) || value < today.AddYears(-50))
            {
                Console.WriteLine("Age must be between 18 and 50");
            }
            else
            {
                birthdate = value;
            }
        } 
    }

    public Guid StudentId { get; set; }

    public int GroupId { 
        get => groupid;
        set
        {
            if(value < 0)
            {
                Console.WriteLine("Group ID cannot be negative");
            }
            else
            {
                groupid = value;
            }
        }
    }

    public Student(
        string name,
        string surname,
        DateOnly birthDate,
        int groupId)
    {
        Name = name;
        Surname = surname;
        BirthDate = birthDate;
        GroupId = groupId;
        StudentId = Guid.NewGuid();
    }

    public void PrintStudentInfo()
    {
        Console.WriteLine($"Student ID: {StudentId}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Surname: {Surname}");
        Console.WriteLine($"Birth Date: {BirthDate}");
        Console.WriteLine($"Group ID: {GroupId}");
    }
}
