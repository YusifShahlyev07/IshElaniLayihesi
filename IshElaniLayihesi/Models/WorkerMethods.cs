using IshElaniLayihesi.Models.CV_Parts;
using IshElaniLayihesi.Models.Enums;
using static IshElaniLayihesi.Models.HelperMethods;
namespace IshElaniLayihesi.Models
{
    public static class WorkerMethods
    {
        // worker methods
        public static void UpdateWorkerProfile(Guid worker_id)
        {
            Console.Clear();
            Worker changes = new Worker
            {
                Name = Ask("Name: "),
                Surname = Ask("Surname: "),
                City = Ask("City: "),
                Phone = Ask("Phone: "),
                Age = AskInt("Age: ")
            };
            Safe(() => WorkerCRUD.UpdateProfile(worker_id, changes));
        }
        public static void AddCV(Guid worker_id)
        {
            Console.Clear();
            var cv = new CV
            {
                Speciality = Ask("Speciality (at least 4 character): "),
                Skills = AskList("Skills (use , to seperate): "),
                GitLink = GetNullableValue("Git link (can be empty): "),
                LinkedInLink = GetNullableValue("LinkedIn link (can be empty): ")
            };

            while (Ask("Add education? (yes/no): ") == "yes")
            {
                var type = AskEnum<EducationType>("Education type: ");
                cv.Educations.Add(new Education
                {
                    Type = type,
                    Name = Ask("College/ University name: "),
                    StartYear = AskInt("Start Year: "),
                    EndYear = AskInt("End Year: "),
                    EntranceScore = AskDouble("Entrance score: "),
                    HasHonorDiploma = Ask("Has honor diploma (yes/no): ") == "yes"
                });
            }

            while (Ask("Add langauge? (yes/no): ") == "yes")
            {
                cv.Languages.Add(new LanguageSkill
                {
                    Language = Ask("Language: "),
                    Level = AskEnum<LanguageLevel>("Language Level: ")
                });
            }

            while (Ask("Add work experience?(yes/no)") == "yes")
            {
                cv.Works.Add(new WorkExperience
                {
                    CompanyName = Ask("Company name: "),
                    Months = AskInt("Work experience with months: ")
                });
            }
            Safe(() => WorkerCRUD.AddCv(worker_id, cv));
            Console.WriteLine("Cv added successfully");
            Pause();
        }
        public static void DeleteCV(Guid worker_id)
        {
            var worker = WorkerCRUD.GetWorkerByID(worker_id);
            Console.Clear();
            if (worker.CVs.Count == 0)
                Console.WriteLine("No cvs to delete");

            for (int i = 0; i < worker.CVs.Count(); i++)
            {
                Console.WriteLine($"{i + 1}. {worker.CVs[i].Speciality}");
            }
            int n = AskInt("Number(0 - exit): ");
            if (n == 0)
                return;
            if (n < 1 || n > worker.CVs.Count)
            {
                Console.WriteLine("Invalid number input"); Pause(); return;
            }
            Safe(() => WorkerCRUD.DeleteCv(worker_id, worker.CVs[n - 1].ID));
            Console.WriteLine("Cv deleted");
            Pause();
        }
        public static void SearchForActiveVacancies()
        {
            Console.Clear();
            var list = FindOnlyActiveVacancies(GetNullableValue("Vacancy name(empty = all): "));
            if (list.Count == 0)
            {
                Console.WriteLine("No appropriate vacancy"); Pause(); return;
            }
            foreach (var v in list)
            {
                v.ShowVacancy();
                Console.WriteLine();
            }
            Pause();
        }
        public static void ApplyToVacancy(Guid worker_id)
        {
            var worker = WorkerCRUD.GetWorkerByID(worker_id);
            Console.Clear();
            if (worker.CVs.Count == 0)
            {
                Console.WriteLine("You need a cv to apply"); Pause(); return;
            }

            var vacancies = FindOnlyActiveVacancies(GetNullableValue("Vacancy name(empty = all): "));
            for (int i = 0; i < vacancies.Count(); i++)
            {
                Console.WriteLine($"{i + 1}. {vacancies[i].Title}");
                Console.WriteLine($"Skills: {string.Join(", ", vacancies[i].Skills)}");
                Console.WriteLine();
            }

            int vacancy_number = AskInt("Vacancy number: (0 - exit): ");
            if (vacancy_number == 0) return;

            if (vacancy_number < 1 || vacancy_number > vacancies.Count)
            {
                Console.WriteLine("Invalid number input"); Pause(); return;
            }

            var vacancy = vacancies[vacancy_number - 1];

            if(DataBase.Applications.FindAll(a=>a.VacancyID == vacancy.ID && a.WorkerID == worker.ID).Count() == 1)
            {
                Console.WriteLine("You have already applied to this vacancy");
                Pause();return;
            }

            for (int i = 0; i < worker.CVs.Count(); i++)
            {
                Console.WriteLine($"{i + 1}. {worker.CVs[i].Speciality}");
            }
            int c = AskInt("Select cv: ");
            if (c < 1 || c > worker.CVs.Count) { Console.WriteLine("Invalid number input"); Pause(); return; }
            WorkerCRUD.Apply(worker_id, worker.CVs[c - 1].ID, vacancy.ID);

            DataBase.Notifications.Add(new Notification { RecipientID = vacancy.EmployerID, IsRead = false, Message = $"New worker applied to {vacancy.Title} at {DateTime.Now} : {worker.Name} {worker.Surname}", CreatedAt = DateTime.Now });
            Console.WriteLine("Applied");
            Pause();
        }
        public static void ShowMyApplications(Guid workerId)
        {
            Console.Clear();
            var my_vanacies = DataBase.Applications.FindAll(a => a.WorkerID == workerId).OrderBy(a => a.AppliedAt);
            if (my_vanacies.Count() == 0)
            {
                Console.WriteLine("No job apply yet!"); Pause(); return;
            }

            foreach (var item in my_vanacies)
            {
                Console.WriteLine(DataBase.FindVacancy(item.VacancyID)?.Title);
                Console.WriteLine($"Applied at: {item.AppliedAt}");
            }
            Pause();
        }
    }
}
