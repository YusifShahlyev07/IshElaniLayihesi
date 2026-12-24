using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models.CV_Parts
{
    public class WorkExperience
    {
        public string? CompanyName{ get; set; }
        public int Months { get; set; }

        public void Show()
        {
            Console.WriteLine($"Company name: {CompanyName}");
            Console.WriteLine($"Months: {Months}");
        }
    }
}
