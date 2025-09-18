using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    internal class librarian : user
    {
       public int employeeid { get; set; }


       public librarian (string name) 
       {
            Name = name;
       }
       
       public void Addbook(Book newbook , Library library) 
       {
            library.Add(newbook);
        
       }
       public void Removebook(Book newbook ,Library library) 
       {
        library.Remove(newbook);
        
       }
    }
}
