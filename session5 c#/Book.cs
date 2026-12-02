using System;
using System.Collections.Generic;
using System.Text;

namespace session5_c_
{
    internal class Book
    {
       public string Title;
        private string password = "secret";
        internal int copiesInStock = 5;
        public enum genre { Fiction, NonFiction, Science };
    }
}
