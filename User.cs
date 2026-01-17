using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQBasicDemo
{
    internal class User
    {
        public int Id { get; private set; }
        private int _age;
        public int Age
        {
            get
            {
                return _age;
            }
            set
            {
                if (value < 1)
                {
                    throw new ArgumentException("Age must be at least greater than 0");
                }
                _age = value;
            }
        }
        public string Name { get; set; }
        private string _role = "GUEST";
        private static readonly List<string> Roles = new List<string> { "USER", "ADMIN", "GUEST" };
        public string Role
        {
            get
            {
                return _role;
            }
            set
            {
                if (Roles.Contains(value))
                {
                    _role = value;
                } else
                {
                    throw new ArgumentException("Role is invalid");
                }
            }
        }
        public bool IsActive { get; private set; }


        public User(int id, int age, string name, string role, string status)
        {
            Id = id;
            Age = age;
            Name = name;
            Role = role;
            IsActive = status.ToUpper() == "ACTIVE";
        }
    }
}
