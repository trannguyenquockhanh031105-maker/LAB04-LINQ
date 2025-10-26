using System;
using System.Collections.Generic;
using System.Linq;

namespace LAB04_LINQ
{
    // Định nghĩa lớp Student
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 1️⃣ Tạo danh sách học sinh
            List<Student> students = new List<Student>()
            {
                new Student { Id = 1, Name = "An", Age = 16 },
                new Student { Id = 2, Name = "Bình", Age = 17 },
                new Student { Id = 3, Name = "Anh", Age = 15 },
                new Student { Id = 4, Name = "Dũng", Age = 19 },
                new Student { Id = 5, Name = "Lan", Age = 18 }
            };

            // a. In toàn bộ danh sách học sinh
            Console.WriteLine("a. Danh sách toàn bộ học sinh:");
            foreach (var s in students)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            // b. Học sinh có tuổi từ 15 đến 18
            Console.WriteLine("\n b. Học sinh có tuổi từ 15 đến 18:");
            var hsTu15Den18 = from s in students
                              where s.Age >= 15 && s.Age <= 18
                              select s;
            foreach (var s in hsTu15Den18)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            // c. Học sinh có tên bắt đầu bằng "A"
            Console.WriteLine("\n c. Học sinh có tên bắt đầu bằng chữ 'A':");
            var hsTenA = from s in students
                         where s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase)
                         select s;
            foreach (var s in hsTenA)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            // d. Tính tổng tuổi của tất cả học sinh
            var tongTuoi = students.Sum(s => s.Age);
            Console.WriteLine($"\n d. Tổng tuổi của tất cả học sinh: {tongTuoi}");

            // e. Học sinh có tuổi lớn nhất
            var maxAge = students.Max(s => s.Age);
            var hsLonNhat = students.Where(s => s.Age == maxAge);
            Console.WriteLine("\n e. Học sinh có tuổi lớn nhất:");
            foreach (var s in hsLonNhat)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            // f. Sắp xếp danh sách học sinh theo tuổi tăng dần
            Console.WriteLine("\n f. Danh sách học sinh sau khi sắp xếp theo tuổi tăng dần:");
            var sapXep = from s in students
                         orderby s.Age ascending
                         select s;
            foreach (var s in sapXep)
                Console.WriteLine($"{s.Id} - {s.Name} - {s.Age}");

            Console.WriteLine("\nHoàn thành! Nhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}
