using System;
using System.Reflection;

namespace library
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to library system");
            Console.WriteLine("Are you librarian or Regular user (L/R)");

            Library library = new Library();

            var usertype = Console.ReadLine().ToUpper()[0];

            if (usertype == 'L')
            {
                Console.WriteLine("welcome librarian ,please enter your name");

                string librarianname = Console.ReadLine();

                librarian l1 = new librarian(librarianname);

                Console.WriteLine($"welcome {l1.Name}");

                while (true)
                {

                    Console.WriteLine("please choose to add book (A) / remove book(R)/ display book(D) ");

                    var choice = Console.ReadLine().ToUpper()[0];

                    switch (choice)
                    {
                        case 'A':
                            Console.WriteLine("enter book details");
                            string bookname = Console.ReadLine();
                            string bookauthor = Console.ReadLine();
                            int bookyear = Convert.ToInt32(Console.ReadLine());

                            Book book = new Book()
                            {
                                Title = bookname,
                                Author = bookauthor,
                                Year = bookyear,
                            };
                            l1.Addbook(book, library);
                            break;
                        case 'R':
                            Console.WriteLine("enter book details to remove");
                            bookname = Console.ReadLine();
                            bookauthor = Console.ReadLine();
                            bookyear = Convert.ToInt32(Console.ReadLine());

                            book = new Book()
                            {
                                Title = bookname,
                                Author = bookauthor,
                                Year = bookyear,
                            };
                            l1.Removebook(book, library);
                            break;
                        case 'D':
                            Console.WriteLine("the book list: ");
                            l1.Displaybooks(library);
                            break;
                        default:
                            Environment.Exit(0);
                            break;
                    }
                }
            }
            else if (usertype == 'R')
            {
                Console.WriteLine("welcome user ,please enter your name");

                string name = Console.ReadLine();

                libraryuser r1 = new libraryuser(name);
                Console.WriteLine($"welcome {r1.Name}");

                while (true)
                {

                    Console.WriteLine("please choose to Display book (D) / remove book(R)/ Borrow book(B) ");

                    var choice = Console.ReadLine().ToUpper()[0];

                    switch (choice)
                    {
                        case 'D':
                            Console.WriteLine("the book list: ");
                            r1.Displaybooks(library);
                            break;

                        case 'B':
                            Console.WriteLine("enter book details to borrow: ");
                            string bookname = Console.ReadLine();
                            string bookauthor = Console.ReadLine();
                            int bookyear = Convert.ToInt32(Console.ReadLine());

                            Book book = new Book()
                            {
                                Title = bookname,
                                Author = bookauthor,
                                Year = bookyear,
                            };
                            r1.borrowbooks(book, library);
                            break;
                        default:
                            Environment.Exit(0);
                            break;
                    
                    }
                }
            }
            else
            {
                Console.WriteLine("please choose from (L/R)");
            }
        }
    }
}
