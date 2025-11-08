
using System;

namespace ClientServerApp.Models
{
    [Serializable]
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public string Phone { get; set; }

        public Person() { }

        public Person(int id, string name, string email, int age, string phone)
        {
            Id = id;
            Name = name;
            Email = email;
            Age = age;
            Phone = phone;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Email: {Email}, Age: {Age}, Phone: {Phone}";
        }
    }
}
