using System;
using System.Collections.Generic;
using System.Text;

namespace beer.domain.Entities;

public class Beer
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public double AlcoholContent { get; set; }

    public Beer(int id, string name, double alcoholContent)
    {
        Id = Id;
        Name = name;
        AlcoholContent = alcoholContent;
    }


}

