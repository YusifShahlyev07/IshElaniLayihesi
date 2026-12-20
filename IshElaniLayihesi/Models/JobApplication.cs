using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public class JobApplication : IEntity
    {
        public Guid ID { get; set; } = Guid.NewGuid();
        public Guid VacancyID { get; set; }
        public Guid WorkerID { get; set; }
        public Guid CvID { get; set; }
        public DateTime AppliedAt { get; set; } = DateTime.Now;

        // constructor json ucun
    }
}
