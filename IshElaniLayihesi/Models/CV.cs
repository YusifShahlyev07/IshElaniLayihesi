using IshElaniLayihesi.Models.CV_Parts;
using IshElaniLayihesi.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public class CV :IEntity
    {
        public Guid ID { get; set; } = Guid.NewGuid();
		private string? _speciality;

		public string? Speciality
		{
			get { return _speciality; }
			set {
				if (value?.Length >= 8)
					_speciality = value;
				else
					throw new InvalidDataException();
			}
		}

		public List<Education> Educations { get; set; } = new List<Education>();
		public List<LanguageSkill> Languages { get; set; } = new List<LanguageSkill>();
		public List<WorkExperience> Works { get; set; } = new List<WorkExperience>();
		public List<string> Skills { get; set; } = new List<string>();

        public string? GitLink { get; set; }
        public string? LinkedInLink { get; set; }


		public void ShowCV()
		{
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Speciality: {Speciality}");
            Console.WriteLine("--------------------Education--------------------");
			if (Educations.Count() == 0)
			{
                Console.WriteLine("No education");
			}
			for (int i = 0; i < Educations.Count(); i++)
			{
				Educations[i].Show();
			}
            Console.WriteLine();
            Console.WriteLine("--------------------Language Skills--------------------");
            if (Languages.Count() == 0)
            {
                Console.WriteLine("No language");
            }
            for (int i = 0; i < Languages.Count(); i++)
            {
                Languages[i].Show();
            }
            Console.WriteLine();
            Console.WriteLine("--------------------Work Experiences--------------------");
            if (Works.Count() == 0)
            {
                Console.WriteLine("No work experience");
            }
            for (int i = 0; i < Works.Count(); i++)
            {
                Works[i].Show();
            }
            Console.WriteLine();
            Console.WriteLine("--------------------Skills--------------------");
            if (Skills.Count() == 0)
            {
                Console.WriteLine("No skills");
            }
            Console.WriteLine($"Skills: {string.Join(", ", Skills)}");
            Console.WriteLine();
            Console.WriteLine($"Git Link: {GitLink}");
            Console.WriteLine($"LinkedIn Link: {LinkedInLink}");
        }
    }
}
