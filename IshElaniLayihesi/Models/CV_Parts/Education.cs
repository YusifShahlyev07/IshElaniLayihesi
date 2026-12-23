using IshElaniLayihesi.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace IshElaniLayihesi.Models.CV_Parts
{
    public class Education
    {
        public EducationType Type { get; set; }
        public string? Name { get; set; } 
        public int StartYear { get; set; }
        public int EndYear { get; set; }
        public double EntranceScore { get; set; }
        public bool HasHonorDiploma { get; set; }

        public void Show()
        {
            Console.WriteLine($"Education type: {Type}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Start year: {StartYear}");
            Console.WriteLine($"End year: {EndYear}");
            Console.WriteLine($"Entrance score: {EntranceScore}");
            Console.WriteLine($"Has honor diploma: {HasHonorDiploma}");
        }
    }
}
