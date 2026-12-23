using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem
{
    public class Student : User
    {
        public List<Books> BorrowedBookList = new List<Books>();

        public Student(int id, string name, string email)
        {
            ID = id;
            Name = name;
            Email = email;


        }

        public override void DisplayInfo()
        {
            Console.WriteLine("Student Information :");
            Console.WriteLine($"ID : {this.ID}");
            Console.WriteLine($"Name : {this.Name}");
            Console.WriteLine($"Email : {this.Email}");
            if (BorrowedBookList.Count == 0)
            {
                Console.WriteLine("NO Borrowed Book");
            }
            else
            {
                foreach (Books book in BorrowedBookList)
                {
                    Console.WriteLine(book.Title);
                }
            }
        }

        public void BorrowBOOk(Library library , int bookId)
        {

            library.BorrowBook(this,bookId);
        }

        public void ReturnBook(Library library ,int bookId)
        {
            library.ReturnBook(this, bookId);
        }


        public void DisplayBooks( Library library,int choice)
        {
            library.DisplayBooks(choice);

        }

        public void SearchBook(Library library , int bookId)
        {
          library.SearchBook(bookId);
        }

    }
}