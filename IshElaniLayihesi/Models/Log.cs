using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public class Log
    {
        public DateTime Time { get; set; } = DateTime.Now;
        public string? Message { get; set; }
    }
}
