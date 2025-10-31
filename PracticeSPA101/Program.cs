
using PracticeSPA101.Models;

namespace PracticeSPA101
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            #region Task 1
            //Student classı yaradın:
            //Name, Surname, Age, Scores[](imtahan balları üçün array)
            //Constructor ilə Name, Surname, Age təyin edin
            //CalculateAverage() metodu yazın — loop ilə ortalama hesablasın
            //Əgər ballardan biri 0–100 aralığında deyilsə exception atın
            //Main - də 5 tələbə yaradın, ortalamaları ekrana çıxarın
            //və ən yüksək ortalamalı tələbəni tapın.

            //try {
            //    List<Student> students = [new Student("Ilkin", "Qocayev", 19, [-10, 20, 30]), new Student("Ilkin2", "Qocayev2", 19, [15, 78, 50])];
            //    foreach (var item in students)
            //    {
            //        Console.WriteLine(item.CalculateAverage());
            //    }
            //    Student bestStudent = students.OrderByDescending(item => item.CalculateAverage()).First();
            //    Console.WriteLine($"En yuksek ortalamali telebe {bestStudent.name}");
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine(e.Message);
            //}
            //finally
            //{
            //    Console.WriteLine("process bitdi");
            //}
            #endregion

            #region Task 2
            //Book class: Name, Author, PageCount (private set)
            //PageCount< 1 olarsa exception atılsın
            //Library class: List<Book> saxlasın
            //AddBook() — eyni adlı kitab varsa əlavə etməsin
            //FindBookByAuthor() — dövrlə yazılsın
            //Main: 5 kitab əlavə et, müəllifə görə axtar.

            List<Book> books = [new Book("book1", "author1", 3), new Book("book1", "author1", 2),];

            books.addBook(new Book("book2","author2",10));

            books.FindBookByAuthor(new Book("book1", "author1", 3));
            #endregion



            #region Task 3
            //Base Employee: Name, BaseSalary
            //Child classes: Manager, Developer
            //Manager: +20 % bonus
            //Developer: +10 % bonus
            //Massivdə 6 işçi saxla, loop ilə maaşları hesabla və ən çox maaş alanı tap.
            #endregion


            //User class — static counter property
            //Hər dəfə obyekt yaradıldıqda counter artmalıdır
            //7 user yaradın, sonda neçə user olduğunu yazdırın.

        }






























         
        public static List<Book> addBook(this List<Book> books, Book book) {
            bool isAdd = true;
            foreach (var item in books)
            {
                if (item.name == book.name) {
                    isAdd = false;
                }
            }
            if (isAdd == true) books.Add(book);


            return books;

        }

        public static void FindBookByAuthor(this List<Book> books, Book book)
        {
            foreach (var item in books)
            {
                if (item.author == book.author) {
                    Console.WriteLine($"{book.name} {book.author} {book.pageCount}");
                    break;
                }
            }
        }
    }
}
