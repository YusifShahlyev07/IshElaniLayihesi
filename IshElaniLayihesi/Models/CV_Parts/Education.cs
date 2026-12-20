using IshElaniLayihesi.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models.CV_Parts
{
    public class Education
    {
        public Guid ID { get; set; } = Guid.NewGuid();
        public EducationType Type { get; set; }
        public string? Name { get; set; } // mekteb kollec yada universitet adi
        public int StartYear { get; set; }
        public int EndYear { get; set; }
        public double EntranceScore { get; set; }
        public bool HasHonorDiploma { get; set; }
    }
}
