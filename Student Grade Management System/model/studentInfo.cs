using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Student_Grade_Management_System.model
{
    public class StudentInfo
    {
        public string? StudentName { get; set; }
        public string? ID { get; set; }

        public List<int> Grade { get; set; } = [];

        static List<StudentInfo> studentInfos = [];

        public StudentInfo() { }

        static public void AddStudent(StudentInfo student)
        {
            if (student.StudentName != null && student.ID != null)
            {
                studentInfos.Add(student);
            }
        }

        static public void logList()
        {
            Console.WriteLine(studentInfos.Count);
        }

        static public void AddGrade(int grade, string ID)
        {
            if (ID != null)
            {
                var data = studentInfos.Where(v => v.ID == ID).ToArray();
                data?[0]?.Grade.Add(grade);
            }
        }

        static public void AverageGrade(string ID)
        {
            if (ID != null)
            {
                float? averageScore = 0;
                int? score = 0;
                var data = studentInfos.Where(v => v.ID == ID).ToList();
                var countList = data?[0]?.Grade.Count;
                for (int i = 0; i < countList; i++)
                {
                    score += (data?[0]?.Grade[i]);
                }
                averageScore = score / countList;
                Console.WriteLine(averageScore);
            }
        }
    }
}