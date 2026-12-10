using System;
using System.Collections.Generic;

namespace MinBokhandelApp.Models;

public partial class Kundöversikt
{
    public int Id { get; set; }

    public string Förnamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public decimal? TotaltOrdervärde { get; set; }

    public decimal? TotaltBetalat { get; set; }

    public decimal? ÅterståendeBelopp { get; set; }

    public string Betalningsstatus { get; set; } = null!;
}
