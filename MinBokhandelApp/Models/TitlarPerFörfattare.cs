using System;
using System.Collections.Generic;

namespace MinBokhandelApp.Models;

public partial class TitlarPerFörfattare
{
    public int Id { get; set; }

    public string Namn { get; set; } = null!;

    public int? Ålder { get; set; }

    public int? Titlar { get; set; }

    public decimal? Lagervärde { get; set; }
}
