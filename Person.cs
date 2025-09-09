using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AddressBook
{
    internal class Person
    {
        public string Name { get;  set; }
        public string Number { get;  set; }
        public string Email { get;  set; }
        public Person(string name, string number, string email)
        {
            Name = name;
            Number = number;
            Email = email;
        }
      

        
    }
}
