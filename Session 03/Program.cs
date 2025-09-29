using Microsoft.EntityFrameworkCore;
using Session_03.Contexts;
using Session_03.Models;

namespace Session_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using CompanyG03DbContext dbContext = new CompanyG03DbContext();

            //dbContext.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.TrackAll;

            #region Add
            //Student student = new Student()
            //{
            //    FName = "Mohamed",
            //    LName = "Tarek",
            //    Age = 21,
            //    Address = "Cairo"
            //};

            //dbContext.Students.Add(student);
            //dbContext.SaveChanges();

            //var dept = new Department
            //{
            //    Name = "Computer Science",
            //    HiringDate = DateTime.Now
            //};
            //dbContext.Departments.Add(dept);
            //dbContext.SaveChanges();

            //var topic = new Topic
            //{
            //    Name = "Programming"
            //};
            //dbContext.Topics.Add(topic);
            //dbContext.SaveChanges();

            //var course = new Course
            //{
            //    Name = "C# Fundamentals",
            //    Duration = 5,
            //    Top_ID = 1
            //};
            //dbContext.Courses.Add(course);
            //dbContext.SaveChanges();

            //var instructor = new Instructor
            //{
            //    Name = "Dr. Ahmed",
            //    Salary = 12000,
            //    Address = "Giza",
            //    HourRateBouns = 250
            //};
            //dbContext.Instructors.Add(instructor);
            //dbContext.SaveChanges();

            //var studCourse = new Stud_Course
            //{
            //    StdId = 3,
            //    CrsId = 1,
            //    Grade = 95
            //};
            //dbContext.Student_Courses.Add(studCourse);
            //dbContext.SaveChanges();

            //var courseInst = new Course_Inst
            //{
            //    inst_ID = 12,
            //    Course_ID = 1,
            //    evaluate = 10
            //};
            //dbContext.Course_Insts.Add(courseInst);
            //dbContext.SaveChanges();



            #endregion

            #region Select
            //var student = dbContext.Students.AsNoTracking().Where(s => s.ID == 3).FirstOrDefault();

            //if (student != null)
            //{
            //    Console.WriteLine($"ID       : {student.ID}");
            //    Console.WriteLine($"Name     : {student.FName} {student.LName}");
            //    Console.WriteLine($"Age      : {student.Age}");
            //    Console.WriteLine($"Address  : {student.Address}");
            //    Console.WriteLine($"Dept ID  : {student.Dep_Id}");
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}


            #endregion

            #region Update
            //var std = dbContext.Students.FirstOrDefault(s => s.ID == 3);
            //if (std != null)
            //{
            //    std.FName = "Mido";
            //    dbContext.SaveChanges();
            //}


            #endregion

            #region Delete
            //var topic = dbContext.Topics.FirstOrDefault(t => t.Id == 3);
            //if (topic != null)
            //{
            //    dbContext.Remove(topic);
            //    dbContext.SaveChanges();
            //}

            #endregion

            #region LazyLoading
            //var studentLazy = dbContext.Students.FirstOrDefault(s => s.ID == 3);

            //if (studentLazy != null)
            //{
            //    Console.WriteLine($"ID    : {studentLazy.ID}");
            //    Console.WriteLine($"Name  : {studentLazy.FName} {studentLazy.LName}");
            //    Console.WriteLine($"Dept  : {studentLazy.StudentDepartment?.Name}");

            //    Console.WriteLine("Courses:");
            //    foreach (var sc in studentLazy.StudentsCourses)
            //    {
            //        Console.WriteLine($"- {sc.Course?.Name}, Grade: {sc.Grade}");
            //    }

            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}

            #endregion

            #region Eager Loading
            //var studentEager = dbContext.Students
            //    .Include(s => s.StudentDepartment)                  
            //    .Include(s => s.StudentsCourses)
            //    .ThenInclude(sc => sc.Course)                   
            //    .ThenInclude(c => c.Topics)                  
            //    .FirstOrDefault(s => s.ID == 3);

            //if (studentEager != null)
            //{
            //    Console.WriteLine($"ID    : {studentEager.ID}");
            //    Console.WriteLine($"Name  : {studentEager.FName} {studentEager.LName}");
            //    Console.WriteLine($"Dept  : {studentEager.StudentDepartment?.Name}");

            //    Console.WriteLine("Courses:");
            //    foreach (var sc in studentEager.StudentsCourses)
            //    {
            //        Console.WriteLine($"- {sc.Course?.Name}, Grade: {sc.Grade}");
            //        Console.WriteLine($"- Topic: {sc.Course?.Topics?.Name}");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}

            //var instructorEager = dbContext.Instructors
            //                               .Include(i => i.InstructorDepartment)
            //                               .Include(i => i.InstructorsCourses)
            //                               .ThenInclude(ic => ic.Courses)                     
            //                               .ThenInclude(c => c.Topics)            
            //                               .FirstOrDefault(i => i.Ins_Id == 12);

            //if (instructorEager != null)
            //{
            //    Console.WriteLine($"ID        : {instructorEager.Ins_Id}");
            //    Console.WriteLine($"Name      : {instructorEager.Name}");
            //    Console.WriteLine($"Salary    : {instructorEager.Salary}");
            //    Console.WriteLine($"Department: {instructorEager.InstructorDepartment?.Name}");

            //    Console.WriteLine("Courses:");
            //    foreach (var ic in instructorEager.InstructorsCourses)
            //    {
            //        Console.WriteLine($"- {ic.Courses?.Name}, Evaluation: {ic.evaluate}");
            //        Console.WriteLine($"Topic: {ic.Courses?.Topics?.Name}");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Not Found");
            //}

            #endregion

        }
    }
}
