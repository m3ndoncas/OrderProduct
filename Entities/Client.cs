using System;
using System.Collections.Generic;
using System.Text;


namespace ProductOrdem.Entities
{
    internal class Client
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string BirthDate { get; set; }

        public Client()
        {

        }

        public Client(string name, string email, string birth_date)
        {
            this.Name = name;
            this.Email = email;
            this.BirthDate = birth_date;
        }

    }
}
