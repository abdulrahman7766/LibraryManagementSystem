 namespace LibraryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            // Library Student
            Student student = new Student(1, "Ahmed", "ahmed@gmail.com");

            // Library Admin
            Admin admin = new Admin(1,"mohammed","Mohammed@gmail.com");
            
        
            // Books available in the library
            Books book1 = new Books(1, "C#", "Ahmed");
            library.BookList.Add(book1);
            Books book2 = new Books(2, "Sql server", "Abdelrahman");
            library.BookList.Add(book2);
            Books book3 = new Books(3, "System Design", "Mahmoud");
            library.BookList.Add(book3);
            Books book4 = new Books(4, "OOP", "Ali");
            library.BookList.Add(book4);
            Books book5 = new Books(5, "Data structure", "mohammed");
            library.BookList.Add(book5);

            Console.WriteLine("---------------------------------------------------------");
            Console.WriteLine(" Library Management System ");
            Console.WriteLine("---------------------------------------------------------");

            while (true)
            {
                Console.WriteLine("1.Admin");
                Console.WriteLine("2.Student");
                Console.Write("Choose your Jop  (1 OR 2) :   ");
                if (!int.TryParse(Console.ReadLine(), out int Jop))
                {
                    Console.WriteLine("Enter a valid number ");
                    continue;
                }

                // Admin OPtion
                if (Jop == 1)
                {
                    Console.WriteLine("Welcome Admin");
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("1.Add Book");
                    Console.WriteLine("2.Remove Book");
                    Console.WriteLine("3.Search Book");
                    Console.WriteLine("4.Display All Books");
                    Console.WriteLine("5.Display Admin information");
                    Console.WriteLine("6.Exist");
                    Console.Write("choose an option :    ");
                    if (!int.TryParse(Console.ReadLine(), out int Option))
                    {
                        Console.WriteLine("Enter avalid option");
                        continue;
                    }
                    // 1.Add Book
                    if (Option == 1)
                    {
                        Console.Write("Enter Book ID :  ");
                        if (!int.TryParse(Console.ReadLine(), out int bookId))
                        {
                            Console.WriteLine("Enter Avalid ID");
                            continue;
                        }
         
                        Console.Write("Enter Book Title :   ");
                        string title = Console.ReadLine();
                        Console.Write("Enter Book Author :  ");
                        string author = Console.ReadLine();

                        //locic AddBook 
                        admin.AddBook(library,bookId,title,author);
                        
                    }

                    // 2.RemoveBook 
                    else if (Option == 2)
                    {
                        Console.Write("Enter Book ID :  ");
                        if (!int.TryParse(Console.ReadLine(), out int bookId))
                        {
                            Console.WriteLine("Enter avalid ID ");
                            continue;
                        }
                        // locic RemoveBook 
                        admin.RemoveBook(library,bookId);
                      

                    }

                    //3.Search Book 
                    else if (Option == 3)
                    {
                        Console.Write("Enter Book ID :   ");
                        if (!int.TryParse(Console.ReadLine(), out int bookId))
                        {
                            Console.WriteLine("Enter avalid ID");
                            continue;
                        }
                        //locic SearchBook

                        admin.SearchBook(library,bookId);
                    }

                    //4. DIsplay Books
                    else if (Option == 4)
                    {
                        
                        //Display Books Logic
                        admin.DisplayBooks(library,Option);

                    }

                    //5. Display Admin Info 
                    else if (Option == 5)
                    {
                        Console.Write("Enter Admin ID :  ");
                        if (!int.TryParse(Console.ReadLine(), out int adminID))
                        {
                            Console.WriteLine("Enter a Valid ID");
                            continue;
                        }
                        // locic Display Admin Info
                        admin.DisplayInfo();

                    }

                    //6.Exist 
                    else if (Option == 6)
                    {
                        Console.Clear();

                        Console.WriteLine("Good Bye Admin");

                        break;
                    }
                    else
                    {
                        Console.WriteLine("Enter a valid option");

                    }


                }

                //Student OPtion

                else if (Jop == 2)
                {
                    Console.WriteLine("Welcome Student");
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("1.Display All Books");
                    Console.WriteLine("2.Search Book");
                    Console.WriteLine("3.Borrow Book");
                    Console.WriteLine("4.Return Book");
                    Console.WriteLine("5.Display Student Information");
                    Console.WriteLine("6.Exist");

                    Console.Write("Enter your choice : ");
                    if (!int.TryParse(Console.ReadLine(), out int choice))
                    {
                        Console.WriteLine("Enter avalid choice ");
                        continue;
                    }

                    //1.Display All Books 
                    if (choice == 1)
                    {
                        // logic display books
                        library.DisplayBooks(choice);
                    }

                    //2.Search Book 
                    else if (choice == 2)
                    {
                        Console.Write("enter Book ID :  ");
                        if (!int.TryParse(Console.ReadLine(), out int bookId))
                        {
                            Console.Write("Enter a valid ID :  ");
                            continue;
                        }
                        //Logic SearchBook
                        library.SearchBook(bookId);


                    }
                    //3.Borrow Book
                    else if (choice == 3)
                    {
                        Console.Write("Enter Book ID :   ");
                        if (!int.TryParse(Console.ReadLine(), out int bookId))
                        {
                            Console.WriteLine("Enter a valid ID");
                            continue;
                        }

                        //Logic BorrowBook
                        library.BorrowBook(student,bookId);
                    }

                    //4.Return Book
                    else if (choice == 4)
                    {
                        Console.Write("Enter Book ID :  ");
                        if (!int.TryParse(Console.ReadLine(), out int bookId))
                        {
                            Console.WriteLine("Enter avalid ID");
                            continue;
                        }
                        //logic ReturnBook

                        library.ReturnBook(student, bookId);
                    }

                    //5.Display Student Info
                    else if (choice == 5)
                    {
                        Console.Write("Enkter Student ID :  ");
                        if (!int.TryParse(Console.ReadLine(), out int studentId))
                        {
                            Console.WriteLine("Enter avalid ID");
                            continue;
                        }
                        //Logic Display info
                        student.DisplayInfo();
                    }

                    //6.Exist
                    else if(choice == 6)
                    {
                        Console.Clear();

                        Console.WriteLine("Good Bye Student");
                        break;

                    }
                    else
                    {
                        Console.WriteLine("Enter avalid Choice ");
                    }



                }


            }
        }
    }
}

