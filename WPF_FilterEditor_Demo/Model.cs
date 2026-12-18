using System;
using System.Collections.Generic;
using System.Text;

namespace WPF_FilterEditor_Demo
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }
        public string Country { get; set; }
        public double Salary { get; set; }
        public int Experience { get; set; }
        public DateTime JoinDate { get; set; }
        public bool IsRemote { get; set; }

        public static List<Employee> Generate(int count)
        {
            var random = new Random(42);
            string[] departments = { "Engineering", "Sales", "Marketing", "Finance", "Support" };
            string[] countries = { "USA", "UK", "India", "Germany", "Canada" };
            string[] titles = { "Developer", "Lead Developer", "Account Manager", "Analyst", "Designer", "Support Engineer" };

            var list = new List<Employee>();
            for (int i = 1; i <= count; i++)
            {
                list.Add(new Employee
                {
                    Id = i,
                    Name = "Employee " + i,
                    Title = titles[random.Next(titles.Length)],
                    Department = departments[random.Next(departments.Length)],
                    Country = countries[random.Next(countries.Length)],
                    Salary = random.Next(40000, 160000),
                    Experience = random.Next(0, 20),
                    JoinDate = new DateTime(2015, 1, 1).AddDays(random.Next(0, 3650)),
                    IsRemote = random.Next(2) == 0
                });
            }
            return list;
        }
    }
}
