using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem
{
    public class Admin : User
    {
        
        public Admin(int id ,string name , string email )
        {
            ID = id;
            Name = name;
            Email = email;
            
        }
        public override void DisplayInfo()
        {
            Console.Clear();

            Console.WriteLine("Admin Information : ");
            Console.WriteLine($"ID : {this.ID}");
            Console.WriteLine($"Name :  {this.Name}");
            Console.WriteLine($"Email : {this.Email}");
        }

        public void AddBook(Library library , int bookId, string title, string author)
        {
            library.AddBook(bookId,title,author);
        }

        public void RemoveBook(Library library, int bookId)
        {
            library.RemoveBook(bookId);
        }

        public void SearchBook(Library library, int bookId)
        {
            library.SearchBook(bookId);
        }

        public void DisplayBooks(Library library , int option)
        {
            library.DisplayBooks(option);
        }
    }
}
