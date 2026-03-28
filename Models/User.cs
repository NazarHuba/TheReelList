using System;

namespace TheReelList.Models
{
    public class User
    {
        private string _name;
        private string _email;
        private string _password;
        
        public Guid Id { get; private set; }
        public DateTime CreatedAt { get; private set; }
        
        public string Name
        {
            get { return _name; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ім'я не може бути порожнім");
                _name = value; 
            }
        }
        
        public string Email
        {
            get { return _email; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email не може бути порожнім");
                _email = value; 
            }
        }
        
        public string Password
        {
            get { return _password; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Пароль не може бути порожнім");
                _password = value; 
            }
        }
        
        public User(string name, string email, string password)
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
            Name = name;
            Email = email;
            Password = password;
        }
        
        public void DisplayInfo()
        {
            Console.WriteLine($"Ім'я: {Name}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Дата реєстрації: {CreatedAt}");
        }
        
        public override string ToString()
        {
            return $"[{CreatedAt:dd.MM.yyyy}] {Name} ({Email})";
        }
    }
}