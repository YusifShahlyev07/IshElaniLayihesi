using IshElaniLayihesi.Models;
using static IshElaniLayihesi.Models.HelperMethods;
using static IshElaniLayihesi.Models.WorkerMethods;
using static IshElaniLayihesi.Models.EmployerMethods;
using IshElaniLayihesi.Models.Enums;
using IshElaniLayihesi.Models.CV_Parts;

namespace IshElaniLayihesi
{
    public class Program
    {
        static void Main(string[] args)
        {
            Directory.CreateDirectory(DataFiles.Folder);

            try
            {
                DataBase.Load();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Files didn't load: {ex.Message}");
            }

            while (true)
            {
                Console.Clear();

                Console.WriteLine("1. Sign In");
                Console.WriteLine("2. Sign Up as worker");
                Console.WriteLine("3. Sign Up as employer");
                Console.WriteLine("0. Exit");


                switch (Ask("Choice: "))
                {
                    case "1":
                        Safe(SignIn);
                        break;
                    case "2":
                        Safe(SignUpWorker);
                        break;
                    case "3":
                        Safe(SignUpEmployer);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Wrong choice");
                        Pause();
                        break;
                }
            }
        }

        static void SignIn()
        {
            var account = Authentication.SignIn(Ask("Username: "), Ask("Password: "));
            if (account.UserRole == Models.Enums.UserRole.Worker)
                WorkerMenu(account.AccountID);
            else
                EmployerMenu(account.AccountID);
        }

        static void SignUpWorker()
        {
            Console.Clear();

            var username = Ask("Username (at least 8 characters): ");
            var password = Ask("Password (at least 8 characters): ");

            var worker = new Worker
            {
                Name = Ask("Name: "),
                Surname = Ask("Surname: "),
                City = Ask("City: "),
                Phone = Ask("Phone: "),
                Age = AskInt("Age: ")
            };

            WorkerCRUD.AddWorker(worker, username, password);
            Console.WriteLine("Done successfully");
            Pause();
        }

        static void SignUpEmployer()
        {
            Console.Clear();

            var username = Ask("Username (at least 8 characters): ");
            var password = Ask("Password (at least 8 characters): ");

            var employer = new Employer
            {
                Name = Ask("Name: "),
                Surname = Ask("Surname: "),
                City = Ask("City: "),
                Phone = Ask("Phone: "),
                Age = AskInt("Age: ")
            };

            EmployerCRUD.AddEmployer(employer, username, password);
            Console.WriteLine("Done successfully");
            Pause();
        }

        static void WorkerMenu(Guid id)
        {
            while (true)
            {
                var worker = WorkerCRUD.GetWorkerByID(id);
                Console.WriteLine($"Worker: {worker.Name} {worker.Surname}");
                Console.WriteLine("1. Account Profile");
                Console.WriteLine("2. Update Profile");
                Console.WriteLine("3. Show my CVs");
                Console.WriteLine("4. Add new CV");
                Console.WriteLine("5. Delete CV");
                Console.WriteLine("6. Search for a vacancy");
                Console.WriteLine("7. Apply for a vacancy");
                Console.WriteLine("8. Job Application");
                Console.WriteLine("9. Notifications");
                Console.WriteLine("0. Exit");

                switch (Ask("Choice: "))
                {
                    case "1":
                        Console.Clear();
                        Safe(worker.Show);
                        Pause();
                        break;
                    case "2":
                        Safe(()=>UpdateWorkerProfile(id));
                        break;
                    case "3":
                        Console.Clear();
                        Safe(() => WorkerCRUD.ShowCvs(id));
                        Pause();
                        break;
                    case "4":
                        Safe(() => AddCV(id));
                        break;
                    case "5":
                        Safe(() => DeleteCV(id));
                        break;
                    case "6":
                        Safe(SearchForActiveVacancies);
                        break;
                    case "7":
                        Safe(() => ApplyToVacancy(id));
                        break;
                    case "8":
                        Safe(() => ShowMyApplications(id));
                        break;
                    case "9":
                        Safe(() => ShowNotifications(id));
                        break;
                    case "0": return;
                    default:
                        break;
                }
            }
        }
        static void EmployerMenu(Guid id)
        {
            while (true)
            {
                var employer = EmployerCRUD.GetEmployerByID(id);

                Console.Clear();
                Console.WriteLine($"Employer: {employer.Name} {employer.Surname}");
                Console.WriteLine("1. Account Profile");
                Console.WriteLine("2. Update Profile");
                Console.WriteLine("3. My Vacancies");
                Console.WriteLine("4. Create a new vacancy");
                Console.WriteLine("5. Delete a vacancy");
                Console.WriteLine("6. Job application");
                Console.WriteLine("7. Notifications");
                Console.WriteLine("0. Exit");

                switch (Ask("Choice: "))
                {
                    case "1":
                        Console.Clear();
                        Safe(employer.Show);
                        Pause();
                        break;
                    case "2":
                        Safe(() => UpdateEmployerProfile(id));
                        break;
                    case "3":
                        Safe(() => ShowEmployerVacancies(id));
                        break;
                    case "4":
                        Safe(() => AddVacancy(id));
                        break;
                    case "5":
                        Safe(() => DeleteVacancy(id));
                        break;
                    case "6":
                        Safe(() => ShowApplications(id));
                        break;
                    case "7":
                        Safe(()=>ShowNotifications(id));
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Wrong choice");
                        Pause();
                        break;
                }
            }
        }
        static void ShowNotifications(Guid id)
        {
            Console.Clear();
            var notificatoins = DataBase.Notifications.FindAll(n => n.RecipientID == id && n.IsRead == false).OrderByDescending(n => n.CreatedAt);
            if (notificatoins.Count() == 0)
                Console.WriteLine("No notifications");

            foreach (var item in notificatoins)
            {
                Console.WriteLine($"{item.CreatedAt.ToLongDateString()} : {item.Message}");
                item.IsRead = true;
            }
            DataBase.Save();
            Pause();
        }
    }
}