using System;
using System.Collections.Generic;
using System.Text;

namespace beer.domain.Entities
{
    public class Client
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string LastName { get; set; }

        public Client(string name, string lastName)
        {

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Client name cannot be empty.");
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException("Client last name cannot be empty.");
            }

            Name = name;
            LastName = lastName;
        }

    }
}
