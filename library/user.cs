using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library
{
    internal abstract class user
    {
        public string Name { get; set; }

        public void Displaybooks(Library library)
        {
            library.Display();
        }

    }
}
