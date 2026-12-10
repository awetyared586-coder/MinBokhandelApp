using System;
using System.Collections.Generic;

namespace MinBokhandelApp.Models;

public partial class Kunder
{
    public int Id { get; set; }

    public string Förnamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public string Epostadress { get; set; } = null!;

    public string Mobilnummer { get; set; } = null!;

    public DateOnly Medlemsdatum { get; set; }

    public virtual ICollection<Ordrar> Ordrars { get; set; } = new List<Ordrar>();
}
