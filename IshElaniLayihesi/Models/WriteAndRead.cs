using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using static System.Net.Mime.MediaTypeNames;

namespace IshElaniLayihesi.Models
{
    public static class DataFiles
    {
        public static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "Data");

        public const string Accounts = "accounts.json";
        public const string Workers = "workers.json";
        public const string Employers = "employers.json";
        public const string Vacancies = "vacancies.json";
        public const string Applications = "applications.json";
        public const string Notifications = "notifications.json";
        public const string Logs = "logs.json";
    }

    public static class Json
    {
        public static readonly JsonSerializerOptions options = new JsonSerializerOptions()
        {
            WriteIndented = true,
            Converters = {new JsonStringEnumConverter()}
        };

        public static List<T> JsonDeserialize<T>(string fileName)
        {
            var path = Path.Combine(DataFiles.Folder, fileName);

            if (!File.Exists(path))
                return new List<T>();

            try
            {
                var json = File.ReadAllText(path);

                List<T> data = JsonSerializer.Deserialize<List<T>>(json, options) ?? new List<T>();
                return data;
            }
            catch (Exception ex)
            {
                throw new Exception("Filename didn't found", ex);
            }
        }

        public static void JsonSerialize<T>(string fileName, List<T> data)
        {
            try
            {
                var path = Path.Combine(DataFiles.Folder, fileName);
                File.WriteAllText(path, JsonSerializer.Serialize(data, options));
            }
            catch (Exception ex)
            {
                throw new Exception("Data couldn't save", ex);
            }
        }
    }

    public static class DataBase
    {
        public static List<Account> Accounts = new List<Account>();
        public static List<Worker> Workers = new List<Worker>();
        public static List<Employer> Employers = new List<Employer>();
        public static List<Vacancy> Vacancies = new List<Vacancy>();
        public static List<JobApplication> Applications = new List<JobApplication>();
        public static List<Notification> Notifications = new List<Notification>();
        public static List<Log> Logs = new List<Log>();
        public static void Load()
        {
            Accounts = Json.JsonDeserialize<Account>(DataFiles.Accounts);
            Workers = Json.JsonDeserialize<Worker>(DataFiles.Workers);
            Employers = Json.JsonDeserialize<Employer>(DataFiles.Employers);
            Vacancies = Json.JsonDeserialize<Vacancy>(DataFiles.Vacancies);
            Applications = Json.JsonDeserialize<JobApplication>(DataFiles.Applications);
            Notifications = Json.JsonDeserialize<Notification>(DataFiles.Notifications);
            Logs = Json.JsonDeserialize<Log>(DataFiles.Logs);
        }

        public static void Save()
        {
            Json.JsonSerialize(DataFiles.Accounts, Accounts);
            Json.JsonSerialize(DataFiles.Workers, Workers);
            Json.JsonSerialize(DataFiles.Employers, Employers);
            Json.JsonSerialize(DataFiles.Vacancies, Vacancies);
            Json.JsonSerialize(DataFiles.Applications, Applications);
            Json.JsonSerialize(DataFiles.Notifications, Notifications);
            Json.JsonSerialize(DataFiles.Logs, Logs);
        }

        public static void AddVacancy(Vacancy vacancy) { Vacancies.Add(vacancy); Save(); }
        public static void AddWorker(Worker worker) { Workers.Add(worker); Save(); }
        public static void AddEmployer(Employer employer) { Employers.Add(employer); Save(); }
        public static void AddApplications(JobApplication application) { Applications.Add(application); Save(); }
        public static void AddAccount(Account account) { Accounts.Add(account); Save(); }
        public static void AddNotification(Notification notification) { Notifications.Add(notification); Save(); }
        public static void AddLog(string message) { Logs.Add(new Log() { Message = message }); Save(); }


        public static void RemoveVacancy(Guid id) { Vacancies.RemoveAll(x => x.ID == id); Save(); }
        public static void RemoveWorker(Guid id) { Workers.RemoveAll(x => x.ID == id); Save(); }
        public static void RemoveEmployer(Guid id) { Employers.RemoveAll(x => x.ID == id); Save(); }
        public static void RemoveApplications(Guid id) { Applications.RemoveAll(x => x.ID == id); Save(); }
        public static void RemoveAccount(Guid id) { Accounts.RemoveAll(x => x.ID == id); Save(); }
        public static void RemoveNotification(Guid id) { Notifications.RemoveAll(x => x.ID == id); Save(); }

        public static Vacancy? FindVacancy(Guid id) => Vacancies.FirstOrDefault(x => x.ID == id);
        public static Worker? FindWorker(Guid id) => Workers.FirstOrDefault(x => x.ID == id);
        public static Employer? FindEmployer(Guid id) => Employers.FirstOrDefault(x => x.ID == id);
        public static JobApplication? FindApplications(Guid id) => Applications.FirstOrDefault(x => x.ID == id);
        public static Account? FindAccount(Guid id) => Accounts.FirstOrDefault(x => x.ID == id);
        public static Notification? FindNotification(Guid id) => Notifications.FirstOrDefault(x => x.ID == id);
    }
}
