using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem
{
    public class Books
    {
        public int BookID { get; set;}
        public string Title { get; set;}
        public string Author { get; set;}
        public bool IsAvailable {  get; set;}

        public Books(int bookid , string title ,string author  )
        {
            BookID = bookid;
            Title = title;
            Author = author;
            IsAvailable = true;

        }
    }
}
