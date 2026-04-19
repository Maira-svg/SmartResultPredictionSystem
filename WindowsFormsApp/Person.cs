using System;
namespace SmartResultPredictionSystem
{
    public class Person
    {
        private string name;
        private int age;
        public string Name
        {
            get { return name; }
            set 
            { 
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty");
                name = value; 
            }
        }
        public int Age
        {
            get { return age; }
            set 
            { 
                if (value < 0 || value > 120)
                    throw new ArgumentException("Invalid age");
                age = value; 
            }
        }
        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public virtual string GetInfo()
        {
            return $"Name: {Name}, Age: {Age}";
        }
    }
}
