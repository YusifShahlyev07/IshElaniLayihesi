using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models.CV_Parts
{
    public class WorkExperience
    {
        public string? CompanyName{ get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public void Show()
        {
            Console.WriteLine($"Company name: {CompanyName}");
            Console.WriteLine($"StartDate: {StartDate}");
            Console.WriteLine($"EndDate: {EndDate}");
        }
    }
}
