using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Net;
using System.Text;

namespace LibraryManagementSystem
{
    public class Library
    {
        public List<Books> BookList = new List<Books>();



        public void AddBook(int bookId, string title, string author)
        {
            Books book = new Books(bookId, title, author);
            BookList.Add(book);
            Console.Clear();
            Console.WriteLine("Book Added Successfully");

        }

        public void RemoveBook(int bookId)
        {
            bool IsAvailable = false;
            for (int i = 0; i < BookList.Count; i++)
            {
                if (BookList[i].BookID == bookId)
                {
                    BookList.RemoveAt(i);
                    Console.Clear();
                    Console.WriteLine("Book Removed Successfully");
                    IsAvailable = true;
                    break;

                }
                
            }

            if (IsAvailable == false)
            {
                Console.WriteLine("Book not found");

            }

        }

        public void SearchBook(int bookId)
        {
            bool IsFound = false;

            for (int i = 0; i < BookList.Count; i++)
            {
                if (BookList[i].BookID == bookId)
                {
                    Console.Clear();
                    Console.WriteLine("Book Found");
                    Console.WriteLine($"ID :{BookList[i].BookID}");
                    Console.WriteLine($"Title : {BookList[i].Title}");
                    Console.WriteLine($"Author : {BookList[i].Author}");

                    IsFound = true;
                    break ;
                }
            }
            if(IsFound == false)
            {
                Console.WriteLine("Book not found");
            }
        }

        public void DisplayBooks(int Option)
        {
            foreach(Books books in BookList)
            {
                
                Console.WriteLine($"ID : {books.BookID}");
                Console.WriteLine($"Title : {books.Title}");
                Console.WriteLine($"Author : {books.Author}");
                Console.WriteLine($"IS available : {books.IsAvailable}");
                Console.WriteLine("----------------------------------------------------");

            }
            if (BookList.Count == 0)
            {
                Console.WriteLine("Books not available");
            }
           
        }

        public void BorrowBook(Student student, int bookId)
        {

            bool IsFound = false;

            foreach (Books book in BookList)
            {
                if (book.BookID == bookId)
                {
                    IsFound = true;

                    if (book.IsAvailable == true)
                    {
                        Console.Clear();
                        book.IsAvailable = false;
                        student.BorrowedBookList.Add(book);

                        Console.WriteLine("Book Borrowed Successfully");
                    }
                    else
                    {
                        Console.WriteLine("Book Already Borrowed");
                    }

                    break;
                }
            }

            if (IsFound == false)
            {
                Console.WriteLine("Book Not Found");
            }
        }

       

        public void ReturnBook(Student student , int bookId)
        {
          bool  IsAvailable = false;

            for(int i =0; i<student.BorrowedBookList.Count; i++)
            {
                if (student.BorrowedBookList[i].BookID == bookId)
                {
                    Console.Clear();
                    student.BorrowedBookList[i].IsAvailable = true;
                    student.BorrowedBookList.RemoveAt(i);
                    Console.WriteLine("Book Returned Successfully");
                    IsAvailable=true;
                    Console.WriteLine("--------------------------------------------------");
                    break;

                    
                }

            }

            if (IsAvailable == false)
            {
                Console.Clear();
                Console.WriteLine("You Did Not Borrow This Book");
                Console.WriteLine("-------------------------------------------");
            }

        }   





    }
}