using IshElaniLayihesi.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public class Account : IEntity
    {
        public Guid ID { get; set; }
        private string? _username;

        public string? Username
        {
            get { return _username; }
            set
            {
                if (value?.Length >= 8)
                    _username = value;
                else
                    throw new InvalidDataException();
            }
        }
        private string? _password;


        public string? Password
        {
            get { return _password; }
            set
            {
                if (value?.Length >= 8)
                    _password = value;
                else
                    throw new InvalidDataException();
            }
        }

        public UserRole UserRole { get; set; }

        public Guid AccountID { get; set; } // personun idsi 

        public void Show()
        {
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Username: {Username}");
            Console.WriteLine($"Role: {UserRole}");
        }
    }
}
