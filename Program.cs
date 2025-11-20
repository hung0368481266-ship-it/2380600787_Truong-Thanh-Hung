using System;
using System.Collections.Generic;
using System.Linq;

namespace Sinhvien
{
    class Student
    {
        public string StudentID { get; set; }
        public string FullName { get; set; }
        public float AverageScore { get; set; }
        public string Faculty { get; set; }
        public int Age { get; set; } 
        public Student() { }
        public Student(string studentID, string fullName, float averageScore, string faculty, int age)
        {
            StudentID = studentID;
            FullName = fullName;
            AverageScore = averageScore;
            Faculty = faculty;
            Age = age;
        }
        public void Input()
        {
            Console.Write("Nhap MSSV: ");
            StudentID = Console.ReadLine();
            Console.Write("Nhap Ho ten: ");
            FullName = Console.ReadLine();
            Console.Write("Nhap Diem TB: ");
            AverageScore = float.Parse(Console.ReadLine());
            Console.Write("Nhap Khoa: ");
            Faculty = Console.ReadLine();
            Console.Write("Nhap Tuoi: ");
            Age = int.Parse(Console.ReadLine());
        }
        public void Show()
        {
            Console.WriteLine($"MSSV: {StudentID}, Ho ten: {FullName}, Khoa: {Faculty}, Diem TB: {AverageScore}, Tuoi: {Age}");
        }
        public bool IsPassed() => AverageScore >= 5;
    }
    class Program
    {
        static void Main(string[] args)
        {
            List<Student> studentList = new List<Student>();
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("=== MENU ===");
                Console.WriteLine("1. Them sinh vien");
                Console.WriteLine("2. Hien thi danh sach sinh vien");
                Console.WriteLine("3. Hien thi sinh vien dat (Diem >= 5)");
                Console.WriteLine("4. Sap xep danh sach theo diem giam dan");
                Console.WriteLine("5. Tim sinh vien theo ten");
                Console.WriteLine("6. Tim sinh vien tuoi 15-18");
                Console.WriteLine("7. Tim sinh vien bat dau bang chu A");
                Console.WriteLine("0. Thoat");
                Console.Write("Chon chuc nang (0-7): ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        AddStudent(studentList);
                        break;
                    case "2":
                        DisplayStudentList(studentList);
                        break;
                    case "3":
                        DisplayPassedStudents(studentList);
                        break;
                    case "4":
                        SortByScoreDescending(studentList);
                        break;
                    case "5":
                        SearchByName(studentList);
                        break;
                    case "6":
                        SearchByAge(studentList);
                        break;
                    case "7":
                        SearchByNameStartA(studentList);
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Ket thuc chuong trinh.");
                        break;
                    default:
                        Console.WriteLine("Lua chon khong hop le. Vui long chon lai.");
                        break;
                }
                Console.WriteLine();
            }
        }
        static void AddStudent(List<Student> studentList)
        {
            Console.WriteLine("=== Nhap thong tin sinh vien ===");
            Student student = new Student();
            student.Input();
            studentList.Add(student);
            Console.WriteLine("Them sinh vien thanh cong!");
        }
        static void DisplayStudentList(List<Student> studentList)
        {
            Console.WriteLine("=== Danh sach sinh vien ===");
            foreach (var student in studentList)
                student.Show();
        }
        static void DisplayPassedStudents(List<Student> studentList)
        {
            Console.WriteLine("=== Sinh vien dat (Diem >= 5) ===");
            var passed = studentList.Where(s => s.IsPassed());
            foreach (var student in passed)
                student.Show();
        }
        static void SortByScoreDescending(List<Student> studentList)
        {
            Console.WriteLine("=== Sap xep danh sach theo diem giam dan ===");
            var sorted = studentList.OrderByDescending(s => s.AverageScore);
            foreach (var student in sorted)
                student.Show();
        }
        static void SearchByName(List<Student> studentList)
        {
            Console.Write("Nhap ten sinh vien can tim: ");
            string name = Console.ReadLine().ToLower();
            var results = studentList.Where(s => s.FullName.ToLower().Contains(name));
            DisplayResults(results);
        }
        static void SearchByAge(List<Student> studentList)
        {
            var results = studentList.Where(s => s.Age >= 15 && s.Age <= 18);
            Console.WriteLine("=== Sinh vien tuoi 15-18 ===");
            DisplayResults(results);
        }
        static void SearchByNameStartA(List<Student> studentList)
        {
            var results = studentList.Where(s => s.FullName.StartsWith("A", StringComparison.OrdinalIgnoreCase));
            Console.WriteLine("=== Sinh vien bat dau bang chu A ===");
            DisplayResults(results);
        }
        static void DisplayResults(IEnumerable<Student> results)
        {
            if (!results.Any())
                Console.WriteLine("Khong tim thay sinh vien nao.");
            else
            {
                foreach (var student in results)
                    student.Show();
            }
        }
    }
}
