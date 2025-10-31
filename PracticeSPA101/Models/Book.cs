using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticeSPA101.Models
{
    internal class Book
    {
        private int _pageCount;
        public string name { get; set; }
        public string author{ get; set; }
        public int pageCount { get {
                return _pageCount;
            } set {
                if (value < 1) {
                    throw new Exception("Sehife sayini duzgun daxil edin");
                
                }
                _pageCount = value;
            } }

        public Book(string name, string author, int pageCount)
        {
            this.name = name;
            this.author = author;
            this.pageCount = pageCount;
        }
    }
}
