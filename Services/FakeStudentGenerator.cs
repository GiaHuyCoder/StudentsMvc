using StudentsMvc.Models;

namespace StudentsMvc.Services
{
    public class FakeStudentGenerator
    {
        private static string[] firstNames = { "Nguyen", "Tran", "Le", "Pham", "Hoang" };
        private static string[] middleNames = { "Van", "Thi", "Huu", "Quang", "Ngoc" };
        private static string[] lastNames = { "An", "Binh", "Cuong", "Dung", "Em" };

        private static Random rand = new Random();

        public static List<Student> Generate(int count)
        {
            var students = new List<Student>();
            for (int i = 0; i <= count; i++)
            {
                var student = new Student
                {
                    Id = i,
                    FirstName = firstNames[rand.Next(firstNames.Length)],
                    MiddleName = middleNames[rand.Next(middleNames.Length)],
                    LastName = lastNames[rand.Next(lastNames.Length)],
                    Birthday = RandomDay(),
                    EClass = "DHKTPM" + rand.Next(20, 25),
                    Phone = "09" + rand.Next(10000000, 99999999),
                    Email = $"sv{i}@example.com"

                };
                students.Add(student);
            }
            return students;
        }

        private static DateTime RandomDay()
        {
            DateTime start = new DateTime(1995, 1, 1);
            int range = (DateTime.Today - start).Days;
            return start.AddDays(rand.Next(range));
        }
    }
}
