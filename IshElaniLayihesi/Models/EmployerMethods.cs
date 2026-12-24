using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using static IshElaniLayihesi.Models.HelperMethods;

namespace IshElaniLayihesi.Models
{
    public static class EmployerMethods
    {
        public static void UpdateEmployerProfile(Guid employer_id)
        {
            Console.Clear();
            var changes = new Employer
            {
                Name = Ask("Name: "),
                Surname = Ask("Surname: "),
                City = Ask("City: "),
                Phone = Ask("Phone: "),
                Age = AskInt("Age: ")
            };
            EmployerCRUD.UpdateProfile(employer_id, changes);
            Console.WriteLine("Done successfully");
            Pause();
        }

        public static void ShowEmployerVacancies(Guid employer_id)
        {
            Console.Clear();
            var vacancies = MyVacancies(employer_id);
            if (vacancies.Count == 0)
            {
                Console.WriteLine("No vacancies");Pause();return;
            }
            foreach (var item in vacancies)
            {
                item.ShowVacancy();
                Console.WriteLine($"People applied: {DataBase.Applications.FindAll(v=>v.VacancyID == item.ID).Count()}");
            }
            Pause();
        }

        public static void AddVacancy(Guid employer_id)
        {
            Console.Clear();
            var vacancy = new Vacancy
            {
                EmployerID = employer_id,
                Title = Ask("Vacancy title: "),
                Description = Ask("Description: "),
                Skills = AskList("Skills (use , to seperate): "),
                MinAge = AskInt("Min age: "),
                MaxAge = AskInt("Max age: "),
                CreatedAt = DateTime.Now
            };

            EmployerCRUD.AddVacancy(employer_id, vacancy);
            Console.WriteLine("New vacancy created");
            Pause();
        }
        public static void DeleteVacancy(Guid employer_id)
        {
            var my_vacancies = MyVacancies(employer_id);
            if (my_vacancies.Count == 0)
            {
                Console.WriteLine("No vacancies");Pause();return;
            }    

            for (int i = 0; i < my_vacancies.Count; i++)
            {
                Console.WriteLine($"{i+1}. {my_vacancies[i].Title}");
            }

            int n = AskInt("Number (0 - exit): ");
            if (n == 0) return;
            if (n < 1 || n > my_vacancies.Count)
            {
                Console.WriteLine("Wrong number input");Pause();return;
            }
            DataBase.Applications.RemoveAll(v => v.VacancyID == my_vacancies[n - 1].ID);
            EmployerCRUD.DeleteVacancy(employer_id);
            Console.WriteLine("Vacancy deleted");
            Pause();
        }

        public static void ShowApplications(Guid employer_id)
        {
            Console.Clear();
            var my_vacanciesIDs = MyVacancies(employer_id).Select(v => v.ID);
            var applications = DataBase.Applications.FindAll(v => my_vacanciesIDs.Contains(v.VacancyID)).OrderByDescending(a => a.AppliedAt);
            if (applications.Count() == 0)
            {
                Console.WriteLine("No application yet"); Pause(); return;
            }
            foreach (var item in applications)
            {
                var vacancy = DataBase.FindVacancy(item.VacancyID);
                var worker = DataBase.FindWorker(item.WorkerID);
                var cv = worker?.CVs.FirstOrDefault(cv => cv.ID == item.CvID);

                Console.WriteLine($"{vacancy?.Title}");
                Console.WriteLine($"Applied at: {item.AppliedAt.ToLongDateString()}");
                Console.WriteLine($"Worker :{worker?.Name} {worker?.Surname} - {worker?.Phone}");

                cv?.ShowCV();
            }
            Pause();
        }
    }
}
