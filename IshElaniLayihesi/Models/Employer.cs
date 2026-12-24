using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public class Employer : Person
    {
        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Vacancy count: {DataBase.Vacancies.FindAll(v=>v.EmployerID == ID).Count}");
        }
    }
}
