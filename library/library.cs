using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    internal class Library
    {
        private Book[] books = new Book[100];   
        private int countedbooks = 0;

        private Book[] borrowedbook = new Book[50];   // هنا دول عملنهم برايفت عشان مش اي حد يبقا له access
        private int countedborrowedbooks = 0;

        public void Display()
        {
            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine(books[i].Title);
            }

        }

        public void Add(Book BOOKS)
        {
            if (countedbooks < books.Length)
            {
                books[countedbooks] = BOOKS;
                countedbooks++;
                Console.WriteLine("book added successfully");

            }
            else 
            {
                Console.WriteLine("no room for another books");
            }

        }

        public void Remove(Book book)
        { 
           int index = Array.IndexOf(books, book);
            books[index] = null;
            countedbooks--;
            Console.WriteLine("book removed successfully");
        }

        public void Borrowbook(Book book)
        {
            if (countedborrowedbooks < borrowedbook.Length)
            {
                borrowedbook[countedborrowedbooks] = book;
                countedborrowedbooks++;
                Console.WriteLine("book borrowed successfully");
            }
            else
            {
                Console.WriteLine("borrowedbooks are full");
            }

        
        }
    }   
        
}
