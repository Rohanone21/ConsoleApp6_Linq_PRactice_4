using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6_Linq_PRactice_4
{
    internal class Program
    {

           static void BasicQueries(List<Student>students)
        {
            var namesMethod = students.Select(n => n.Name);
            Console.WriteLine("All Name" +" "+ string.Join(",",namesMethod));
            Console.WriteLine(" ");
            var namesquery=from s in students select s.Name;
            Console.WriteLine("All Name" + " " + string.Join(",",namesquery));
            Console.WriteLine(" ");
            var multipledata = students.Select(n => new { n.Name, n.Grade });
            foreach(var info in multipledata)
            {
                Console.WriteLine($"{info.Name}:{info.Grade}");
            }

        }


        static void FilteringQueries(List<Student> students)
        {
            var CSDept = students.Where(d => d.Department == "CS");
            foreach(var i in CSDept)
            {
                Console.WriteLine($"{i.Name}:{i.Department}");
            }
            var TopStudent = from s in students where s.Grade >= 85 select s;
            foreach(var k in TopStudent)
            {
                Console.WriteLine($"{k.Name},{k.Grade}");
            }
  var youngTopStudents= students.Where(s=>s.Age<22&&s.Grade>80).Select(s=> new { s.Name, s.Grade });
            foreach(var k in youngTopStudents)
            {
                Console.WriteLine($"{k.Name} {k.Grade}");
            }

        }
        
        static void SortingQueries(List<Student> students)
        {
            var StudentByGrade = students.OrderBy(s => s.Grade);
            foreach(var k in StudentByGrade)
            {
                Console.WriteLine($"{k.Name}:{k.Grade}");
            }
            var DescendingGrade = students.OrderByDescending(s => s.Grade);
            foreach (var k in DescendingGrade)
            {
                Console.WriteLine($"{k.Name}:{k.Grade}");
            }

            var StudentDeptGrade=students.OrderBy(d=>d.Department).ThenByDescending(s=>s.Grade);
            foreach(var k in StudentByGrade)
            {
                Console.WriteLine($"{k.Name}:{k.Department},{k.Grade}");
            }

            var sortedQuery = from s in students orderby s.Department ascending, s.Grade descending select s;
            foreach(var k in sortedQuery)
            {
                Console.WriteLine($"{k.Name}:{k.Department},{k.Grade}");
            }


        }
        static void GroupingQueries(List<Student> students)
        {
            var studentsbydept = students.GroupBy(s => s.Department);
            foreach(var group in studentsbydept)
            {
                Console.WriteLine("Department :"+" "+group.Key);
                foreach(var k in group)
                {
                    Console.WriteLine($"Student:{k.Name}");
                }
            }
            var DepartmentStats = students.GroupBy(s => s.Department).Select(g => new
            {
                Department = g.Key,
                count = g.Count(),
               AverageGrade = g.Average(s => s.Grade),
               MaxGrade=g.Max(s=>s.Grade),
            });
            foreach(var k in DepartmentStats)
            {
                Console.WriteLine($"{k.Department},{k.count},{k.AverageGrade},{k.MaxGrade}");
            }



        }

        static void SetOperations()
        {
            var list1 = new List<int> { 1, 2, 3, 4, 5 };
            var list2 = new List<int> { 3, 4, 5, 6, 7 };

            var distinctlist = list1.Concat(list2).Distinct();
            Console.WriteLine("Distinct: " + string.Join(", ", distinctlist));

            var unionlist = list1.Union(list2);
            Console.WriteLine("union"+string.Join(",",unionlist));

            var intersectlist=list1.Intersect(list2);
            Console.WriteLine("Intersect"+string.Join(",",intersectlist));
        }

        static void JoinQueries(List<Student> students, List<Course> courses)
        {
            var StudentCourse = students.Join(courses,
                student=> student.Department,
                course=>course.Department,
                (student,course)=>new {student.Name,student.Department,course.CourseName});

            foreach(var student in StudentCourse)
            {
                Console.WriteLine(student.Name,student.Department,student.CourseName);
            }

        }
        static void ElementOperations(List<Student> students)
        {
            var FirstStudent = students.First();
            Console.WriteLine("First Student:"+" "+FirstStudent.Name);
            var FirstMathStudent = students.FirstOrDefault(s=>s.Department=="Math");
            Console.WriteLine("First Math Student:"+" "+(FirstMathStudent==null?"No Student Found":FirstMathStudent.Name));
            var studentGradesingle=students.Single(s => s.Grade == 95);
            Console.WriteLine("Single Student with Grade 95:"+" "+studentGradesingle.Name);
            var lastStudent = students.Last();
            Console.WriteLine("Last Student:"+" "+lastStudent.Name);

            var thirdStudent=students.ElementAt(2);
            Console.WriteLine("Third Student:"+" "+thirdStudent.Name);

        }
        static void AggregationQueries(List<Student> students)
        {
                       var totalStudents = students.Count();
            Console.WriteLine("Total Students:"+" "+totalStudents);
            var averageGrade = students.Average(s => s.Grade);
            Console.WriteLine("Average Grade:"+" "+averageGrade);
            var maxGrade = students.Max(s => s.Grade);
            Console.WriteLine("Max Grade:"+" "+maxGrade);
            var minGrade = students.Min(s => s.Grade);
            Console.WriteLine("Min Grade:"+" "+minGrade);
            var sumGrades = students.Sum(s => s.Grade);
            Console.WriteLine("Sum of Grades:"+" "+sumGrades);

            var maxs=students.Max(s => s.Grade);
            var TopStudents=students.First(s=>s.Grade==maxs);
            Console.WriteLine("Top Student:"+" "+TopStudents.Name+" "+TopStudents.Grade);

        }
        static void ConversionOperations(List<Student> students)
        {
             var studentlist=students.Where(s=>s.Age>20).ToList();
            Console.WriteLine(studentlist.Count);

            var studentarray = students.Select(s => s.Name).ToArray();
            Console.WriteLine("Student names array: "+string.Join(",",studentarray));

            var studentDict = students.ToDictionary(s => s.Id, s => s.Name);
            foreach(var k in studentDict)
            {
                Console.WriteLine($"ID:{k.Key}:{k.Value}"); 
            }


        }
        static void PartitioningQueries(List<Student> students)
        {
            var top3Students = students.OrderByDescending(s => s.Grade).Take(3);
              
            foreach(var k in top3Students)
            {
                Console.WriteLine($"Student:{k.Name},{k.Grade}");
            }

            var allbutFirst2Grade = students.OrderByDescending(s => s.Grade).Skip(2);
            foreach(var k in allbutFirst2Grade)
            {
                Console.WriteLine($"Student:{k.Name},{k.Grade}");
            }
            var takeWhileYoung = students.OrderBy(s => s.Age).TakeWhile(s => s.Age < 22);
            foreach(var k in takeWhileYoung)
            {
                Console.WriteLine($"Student:{k.Name},{k.Age}");
            }   

            var skipwhileAge=students.OrderBy(s=>s.Age).SkipWhile(s=>s.Age < 22);
            foreach(var k in skipwhileAge)
            {
                Console.WriteLine($"Student:{k.Name},{k.Age}");
            }

        }

        static void Main(string[] args)
        {
            var students = new List<Student>
            {
               new Student{Id = 1, Name = "Alice", Age = 20, Grade = 85, Department = "CS" },
                new Student { Id = 2, Name = "Bob", Age = 22, Grade = 75, Department = "EE" },
            new Student { Id = 3, Name = "Charlie", Age = 21, Grade = 90, Department = "CS" },
            new Student { Id = 4, Name = "Diana", Age = 23, Grade = 80, Department = "ME" },
            new Student { Id = 5, Name = "Eve", Age = 20, Grade = 95, Department = "CS" }
            };
            var courses = new List<Course>
            {
              new Course { CourseId = 101, CourseName = "Programming", Department = "CS" },
            new Course { CourseId = 102, CourseName = "Electronics", Department = "EE" },
            new Course { CourseId = 103, CourseName = "Mechanics", Department = "ME" }
            };

            BasicQueries(students);
            FilteringQueries(students);
            SortingQueries(students);
            GroupingQueries(students);
            JoinQueries(students, courses);
            AggregationQueries(students);
            ElementOperations(students);
            SetOperations();
            ConversionOperations(students);
            PartitioningQueries(students);
        }

    }
}
