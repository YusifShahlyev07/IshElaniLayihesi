using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public static class WorkerCRUD
    {
        public static void AddWorker(Worker worker, string username, string password)
        {
            if (string.IsNullOrWhiteSpace(worker.Name) || string.IsNullOrWhiteSpace(worker.Surname))
            {
                throw new Exception("Worker name or surname can't be empty");
            }
            for (int i = 0; i < DataBase.Accounts.Count(); i++)
            {
                if (DataBase.Accounts[i].Username == username)
                {
                    throw new Exception("This username already exists");
                }
            }
            var account = new Account
            {
                Username = username,
                Password = password,
                UserRole = Enums.UserRole.Worker,
                AccountID = worker.ID
            };

            DataBase.AddWorker(worker);
            DataBase.AddAccount(account);
            DataBase.AddLog($"New worker added: {worker.ID}");
        }


        public static Worker GetWorkerByID(Guid id)
        {
            return DataBase.FindWorker(id) ?? throw new Exception("Worker didn't found");
        }

        public static List<Worker> GetWorkers()
        {
            return DataBase.Workers;
        }


        public static void UpdateProfile(Guid id, Worker changes)
        {
            var worker = GetWorkerByID(id);

            worker.Name = changes.Name;
            worker.Surname = changes.Surname;
            worker.City = changes.City;
            worker.Phone = changes.Phone;
            worker.Age = changes.Age;

            DataBase.Save();
            DataBase.AddLog($"User updated information: {id}");
        }

        public static void ShowCvs(Guid id)
        {
            var worker = GetWorkerByID(id);
            if (worker.CVs.Count() == 0)
            {
                Console.WriteLine("There is no cvs yet!");
            }

            for (int i = 0; i < worker.CVs.Count(); i++)
            {
                Console.WriteLine($"{i}.");
                worker.CVs[i].ShowCV();
                Console.WriteLine();
            }
        }

        public static void AddCv(Guid id, CV cv)
        {
            if (string.IsNullOrWhiteSpace(cv.Speciality))
            {
                throw new Exception("Speciality can't be empty");
            }

            var worker = GetWorkerByID(id);
            worker.CVs.Add(cv);
            DataBase.Save();
        }

        public static void DeleteCv(Guid id, Guid cv_id)
        {
            var worker = GetWorkerByID(id);
            worker.CVs.RemoveAll(x => x.ID == cv_id);
        }

        // vacancy muraciet
        public static void FindVacancies(string title)
        {
            var vacancies = DataBase.Vacancies.FindAll(x => x.Title == title);
            if (vacancies.Count() == 0)
            {
                Console.WriteLine($"NO vacancies for this title: {title}");
            }
            foreach (var v in vacancies)
            {
                if(v.IsActive)
                    v.ShowVacancy();
            }
        }

        public static void Apply(Guid id, Guid cv_id, Guid vacancy_id)
        {
            var worker = DataBase.FindWorker(id)
        ?? throw new Exception("Worker didn't found");

            var vacancy = DataBase.FindVacancy(vacancy_id)
                ?? throw new Exception("Vacancy didn't found");

            var cv = worker.CVs.FirstOrDefault(c => c.ID == cv_id)
                ?? throw new Exception("Cv didn't found");


            DataBase.AddApplications(new JobApplication
            {
                VacancyID = vacancy.ID,
                WorkerID = worker.ID,
                CvID = cv.ID
            });
        }
    }
}
