using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Course { get; set; }
}

class Group
{
    private List<Student> _students = new List<Student>();
    public List<Student> Students
    {
        get => _students;
        set => _students = value ?? new List<Student>();
    }

    public (int count, double avgCourse) GetStatistics()
    {
        int count = Students.Count;
        double avg = Students.Average(s => s.Course);
        return (count, avg);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Group group = new Group();
        group.Students.Add(new Student { Course = 1 });
        group.Students.Add(new Student { Course = 3 });

        var stats = group.GetStatistics();
        Console.WriteLine($"Количество: {stats.count}, Средний курс: {stats.avgCourse}");
    }
}
