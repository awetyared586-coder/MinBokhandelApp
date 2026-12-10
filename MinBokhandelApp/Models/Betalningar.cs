using System;
using System.Collections.Generic;

namespace MinBokhandelApp.Models;

public partial class Betalningar
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public DateOnly Betalningsdatum { get; set; }

    public decimal Belopp { get; set; }

    public string Betalningsmetod { get; set; } = null!;

    public virtual Ordrar Order { get; set; } = null!;
}
