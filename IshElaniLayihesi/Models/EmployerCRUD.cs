using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public static class EmployerCRUD
    {
        public static void AddEmployer(Employer employer, string username, string password)
        {
            if (string.IsNullOrWhiteSpace(employer.Name) || string.IsNullOrWhiteSpace(employer.Surname))
            {
                throw new Exception("Employer name or surname can't be empty");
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
                UserRole = Enums.UserRole.Employer,
                AccountID = employer.ID
            };

            DataBase.AddEmployer(employer);
            DataBase.AddAccount(account);
            DataBase.AddLog($"New employer added: {employer.ID}");
        }

        public static Employer GetEmployerByID(Guid id)
        {
            return DataBase.FindEmployer(id) ?? throw new Exception("Employer didn't found");
        }

        public static List<Employer> GetEmployers()
        {
            return DataBase.Employers;
        }

        public static void UpdateProfile(Guid id, Employer changes)
        {
            var employer = GetEmployerByID(id);

            employer.Name = changes.Name;
            employer.Surname = changes.Surname;
            employer.City = changes.City;
            employer.Phone = changes.Phone;
            employer.Age = changes.Age;

            DataBase.Save();
            DataBase.AddLog($"User updated information: {id}");
        }
        // vacancies cruds

        public static void AddVacancy(Guid id, Vacancy vacancy)
        {
            var employer = DataBase.FindEmployer(id)
                ?? throw new Exception("Employer didn't found");

            if (string.IsNullOrWhiteSpace(vacancy.Title))
                throw new Exception("Vacancy title can't be empty");

            DataBase.AddVacancy(vacancy);
           DataBase.AddLog($"Vacancy added: {vacancy.Title} ({vacancy.ID})");
        }

        public static void DeleteVacancy(Guid id)
        {
            DataBase.Vacancies.RemoveAll(x => x.ID == id);
            DataBase.Save();
        }
    }
}