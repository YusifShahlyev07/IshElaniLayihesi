using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public static class Authentication
    {
        public static void SignUp(string username, string password, bool isWorker, Person person)
        {
            for (int i = 0; i < DataBase.Accounts.Count(); i++)
            {
                if (DataBase.Accounts[i].Username == username)
                {
                    throw new Exception("This username already used!");
                }
            }
            Account new_account = new Account() {
                Username = username,
                Password = password,
                UserRole = isWorker ? Enums.UserRole.Worker : Enums.UserRole.Employer,
                AccountID = person.ID
            };
            DataBase.AddAccount(new_account);
            if (isWorker)
                DataBase.AddWorker((Worker)person);
            else
                DataBase.AddEmployer((Employer)person);
            DataBase.Save();
        }

        public static Account SignIn(string username, string password)
        {
            var account = DataBase.Accounts.FirstOrDefault(x => x.Username == username && x.Password == password);
            if (account is null)
            {
                DataBase.AddLog($"Login failed {username}: {password}");
                throw new Exception("Username or password is wrong!");
            }
            DataBase.AddLog($"Logined succesfuly to {username}");
            return account;
        }
    }
}
