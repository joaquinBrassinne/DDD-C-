using System;
using System.Collections.Generic;
using System.Text;

namespace beer.domain.Entities;

public class Beer
{
    public int Id { get; set; }
    public string Name { get; private set; }
    public double AlcoholContent { get; set; }

    public int ClientID { get; private set; }

    public Beer(int id,string name, double alcoholContent, int clientID)
    {

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be null or empty.", nameof(name));
        

        if (alcoholContent < 0 || alcoholContent > 100)
            throw new ArgumentOutOfRangeException(
                nameof(alcoholContent), 
                "Alcohol content must be between 0 and 100.");
        
        Id = id;
        Name = name;
        AlcoholContent = alcoholContent;
        ClientID = clientID;
    }


}

