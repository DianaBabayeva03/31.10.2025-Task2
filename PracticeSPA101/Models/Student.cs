using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeSPA101.Models
{
    class Student
    {
        private double[] _scores;
        public string name { get; set; }
        public string surname { get; set; }
        public int age { get; set; }
        public double[] scores { get {
                return _scores;
            } set {
                foreach (var item in value)
                {
                    if (item < 0|| item > 100)
                    {
                        throw new Exception("Deyeri duzgun daxil edin");
                    }
                    
                }
                _scores = value;
            } }

        public Student(string name, string surname, int age, double[] scores) {
            this.name = name;
            this.surname = surname;
            this.age = age;
            this.scores = scores;
        }

        public double CalculateAverage() {
            double sum = scores.Sum();
            return sum / scores.Length;
        }

    }
}
