using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public class Vacancy : IEntity
    {
        public Guid ID { get; set; } = Guid.NewGuid();
        public Guid EmployerID { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public List<string> Skills { get; set; } = new List<string>();
        public int MinAge { get; set; }
        public int MaxAge { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? CreatedAt { get; set; }

        public void ShowVacancy()
        {
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Employer ID: {EmployerID}");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Skills: {string.Join(", ", Skills)}");
            Console.WriteLine($"Minimum Age: {MinAge}");
            Console.WriteLine($"Maximum Age: {MaxAge}");
            Console.WriteLine($"Is Active: {IsActive}");
            Console.WriteLine($"Created At: {CreatedAt}");
        }
    }
}
