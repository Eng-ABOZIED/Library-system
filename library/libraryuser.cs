using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    internal class libraryuser : user
    {
        public librarycard card { get; set; }


        public libraryuser(string name )
        {
            Name = name;
            
        }


        public void borrowbooks(Book book , Library library)
        {
            library.Borrowbook(book);
        }
    }
}
