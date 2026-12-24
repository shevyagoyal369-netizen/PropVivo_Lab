
using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }
    public int Age { get; set; }
    public double GPA { get; set; }

    public Student(int id, string name, string department, int age, double gpa)
    {
        Id = id;
        Name = name;
        Department = department;
        Age = age;
        GPA = gpa;
    }
}

class CourseEnrollment
{
    public int StudentId { get; set; }
    public string CourseName { get; set; }

    public CourseEnrollment(int studentId, string courseName)
    {
        StudentId = studentId;
        CourseName = courseName;
    }
}

class Program
{
    private List<Student> students;

    public Program()
    {
        students = GetStudents();
    }

    public List<Student> GetStudents()
    {
        return new List<Student>
        {
            new(1, "Aarav", "CS", 20, 8.9),
            new(2, "Priya", "CS", 21, 9.4),
            new(3, "Rohan", "ECE", 22, 7.2),
            new(4, "Ananya", "MECH", 20, 8.1),
            new(5, "Vikram", "CS", 23, 6.5),
            new(6, "Neha", "ECE", 21, 8.9),
            new(7, "Kabir", "MECH", 22, 7.8)
        };
    }

    public List<CourseEnrollment> GetCourseEnrollments()
    {
        return new List<CourseEnrollment>
        {
            new(1, "Data Structures"),
            new(1, "Operating Systems"),
            new(2, "AI & ML"),
            new(3, "Digital Circuits"),
            new(6, "Embedded Systems")
        };
    }

    /// Test summary
    /// </summary>
    /// Query 7
    /// <param name="firstNumber">Any number</param>
    /// <returns>List of students</returns>
    public List<Student> Pagination()
    {
        return students
            .OrderByDescending(s => s.GPA)
            .Skip(1)
            .Take(2)
            .ToList();
    }

    /// Test summary
    /// </summary>
    /// Query 8
    /// <param name="firstNumber">Any number</param>
    /// <returns>List of students</returns>
    public Student? SafeSingleItemRetrieval()
    {
        return students.FirstOrDefault(
            s => s.Department == "CIVIL"
        );
    }

    /// <summary>
    /// Query 9 - SingleOrDefault
    /// </summary>
    /// <returns></returns>
    public Student? UniqueIdLookup()
    {
        return students.SingleOrDefault(s => s.Id == 2);
    }

    /// Test summary
    /// </summary>
    /// Query 10
    /// <param name="firstNumber">Any number</param>
    /// <returns>List of students</returns>
    public (bool hasLowGpa, bool isAllAreAdults) CheckingConditions()
    {
        bool hasLowGpa = students.Any(s => s.GPA < 7.0);

        bool isAllAreAdults = students.All(s => s.Age >= 18);

        return (hasLowGpa, isAllAreAdults);
    }

    /// <summary>
    /// Query 11 - Basic Aggregations (Count, Average, Max, Min)
    /// </summary>
    /// <returns>Tuple values</returns>
    public (int totalCsStudents, double averageGpa, double highestGpa) BasicAggrigations()
    {
        int csCount = students.Count(s => s.Department == "CS");
        double avgGpa = students.Average(s => s.GPA);
        double highestGpa = students.Max(s => s.GPA);

        return (csCount, avgGpa, highestGpa);
    }

    /// <summary>
    /// Query 12 - Remove Duplicates (Distinct / DistinctBy)
    /// Goal: List all unique departments offered.
    /// </summary>
    public List<string> RemoveDuplicates()
    {
        return [.. students.Select(s => s.Department).Distinct()];
        // Or in modern .NET: 
        // return students.DistinctBy(s => s.Department);       
    }

    /// <summary>
    /// Query 13 - Grouping Data (GroupBy)
    /// Goal: Group students by department and calculate the average GPA per department.
    /// </summary>
    /// <returns></returns>
    public List<StudentGroupingData> GroupingData()
    {
        return [.. students.GroupBy(s => s.Department)
                           .Select(group => new StudentGroupingData(
                                group.Key,
                                group.Count(),
                                Convert.ToDecimal(Math.Round(group.Average(s => s.GPA), 2))
                           ))];
    }

      
    //Query 14 - Inner Join
    // global declaration
    public record StudentCourse(string StudentName, string CourseName);

    // Method
    public List<StudentCourse> InnerJoin()
    {
        // return students.Join(
        //         enrollments,
        //         student => student.Id,
        //         enrollment => enrollment.StudentId,
        //         (student, enrollment) => new
        //         {
        //             student.Name,
        //             enrollment.CourseName
        //         }).ToList();

        return [.. students.Join(
                enrollments,
                student => student.Id,
                enrollment => enrollment.StudentId,
                (student, enrollment) => new StudentCourse(student.Name, enrollment.CourseName))];
    }

    /// <summary>
    /// Query 15 - Flattening Nested Collections (SelectMany)
    /// </summary>
    /// <returns>List of unique string</returns>
    public List<string> FlattingNestedCollections()
    {
        var studentSkills = new List<(string Name, List<string> Skills)>
        {
            ("Aarav", new() { "C#", "SQL" }),
            ("Priya", new() { "Python", "C#", "Docker" })
        };

        // Flattens List<List<string>> into IEnumerable<string> -> ["C#", "SQL", "Python", "Docker"]
        return [.. studentSkills.SelectMany(s => s.Skills).Distinct()];
    }


    static void Main()
    {
        Program obj = new Program();

        // Query 7
        Console.WriteLine("Query 7 - Pagination");

        var paginatedStudents = obj.Pagination();

        foreach (var student in paginatedStudents)
        {
            Console.WriteLine($"{student.Name} - {student.GPA}");
        }

        // Query 8
        Console.WriteLine("\nQuery 8 - FirstOrDefault");

        var safeStudent = obj.SafeSingleItemRetrieval();

        Console.WriteLine(safeStudent?.Name ?? "Student not found");

        // Query 9
        Console.WriteLine("\nQuery 9 - SingleOrDefault");

        var uniqueStudent = obj.UniqueIdLookup();

        Console.WriteLine(uniqueStudent?.Name ?? "Student not found");

        // Query 10
        Console.WriteLine("\nQuery 10 - Any and All");

        var result = obj.CheckingConditions();

        Console.WriteLine($"Has Low GPA: {result.hasLowGpa}");
        Console.WriteLine($"All Are Adults: {result.isAllAreAdults}");

        //Query 11
         //var basic = obj BasicAggrigations();

        //Query 12

        //Query 13
        static void Main()
        {
            Program obj = new Program();

            var result = obj.GroupingData();

            foreach (var item in result)
            {
                Console.WriteLine($"Department: {item.Department}");
                Console.WriteLine($"Total Students: {item.TotalStudents}");
                Console.WriteLine($"Average GPA: {item.AverageGPA}");
                Console.WriteLine("-------------------------");
            }
        }
        //Query 14

    }
}
