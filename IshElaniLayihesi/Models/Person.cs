using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace IshElaniLayihesi.Models
{
    public abstract class Person :IEntity
    {
        public Guid ID { get; set; } = Guid.NewGuid();
        private string? _name;

        public string? Name
        {
            get { return _name; }
            set
            {
                if (value?.Length > 2)
                    _name = value;
                else
                    throw new InvalidDataException();
            }
        }
        private string? _surname;

        public string? Surname
        {
            get { return _surname; }
            set
            {
                if (value?.Length > 2)
                    _surname = value;
                else
                    throw new InvalidDataException();
            }
        }

        private string? _city;

        public string? City
        {
            get { return _city; }
            set
            {
                if (value?.Length > 3)
                {
                    _city = value;
                }
                else
                    throw new InvalidDataException();
            }
        }
        private string? _phone;

        public string? Phone
        {
            get { return _phone; }
            set
            {
                if (value?.Length > 3)
                {
                    _phone = value;
                }
                else
                    throw new InvalidDataException();
            }
        }

        private int _age;


        public int Age
        {
            get { return _age; }
            set
            {
                if (value >= 0)
                    _age = value;
                else
                    throw new InvalidDataException();
            }
        }

        public virtual void Show()
        {
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Surname: {Surname}");
            Console.WriteLine($"City: {City}");
            Console.WriteLine($"Phone: {Phone}");
            Console.WriteLine($"Age: {Age}");
        }
    }
}
