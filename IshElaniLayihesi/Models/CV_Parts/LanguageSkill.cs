using IshElaniLayihesi.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models.CV_Parts
{
    public class LanguageSkill
    {
        public string? Language { get; set; }
        public LanguageLevel Level { get; set; }

        public void Show()
        {
            Console.WriteLine($"Language: {Language}");
            Console.WriteLine($"Language Level: {Level}");
        }
    }
}
