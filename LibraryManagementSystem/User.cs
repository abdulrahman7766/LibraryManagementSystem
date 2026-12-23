using System;
using System.Collections.Generic;
using System.Text;

namespace LibraryManagementSystem
{
    public abstract class User
    {
        public int ID {  get; set; }
        public string Name { get; set; }
        public string Email { get; set; }


        public abstract void DisplayInfo();
      

    }
}
