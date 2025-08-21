// See https://aka.ms/new-console-template for more information
using Student_Grade_Management_System;
using Student_Grade_Management_System.model;


StudentInfo.AddStudent(new StudentInfo
{
    StudentName = "Ibenne John Chidozie",
    ID = "S001"
});

StudentInfo.AddStudent(new StudentInfo
{
    StudentName = "Ibenne Ifeanyi",
    ID = "S002"
});

StudentInfo.AddStudent(new StudentInfo
{
    StudentName = "Ibenne Blessing",
    ID = "S003"
});

StudentInfo.AddStudent(new StudentInfo
{
    StudentName = "Samuel Joe",
    ID = "S004"
});

StudentInfo.logList();
StudentInfo.AddGrade(13, "S001");
StudentInfo.AddGrade(35, "S001");
StudentInfo.AddGrade(28, "S001");
StudentInfo.AddGrade(70, "S001");
StudentInfo.AverageGrade("S001");