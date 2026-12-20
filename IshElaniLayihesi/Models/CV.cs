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
    }
}
