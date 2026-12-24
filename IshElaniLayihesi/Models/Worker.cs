using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public class Worker : Person
    {
        public List<CV> CVs { get; set; } = new List<CV>();

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"CVs' count: {CVs.Count()}");
        }
    }
}
