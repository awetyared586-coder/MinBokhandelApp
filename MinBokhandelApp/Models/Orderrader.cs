using System;
using System.Collections.Generic;

namespace MinBokhandelApp.Models;

public partial class Orderrader
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public string Isbn13 { get; set; } = null!;

    public int Antal { get; set; }

    public decimal PrisVidKöp { get; set; }

    public virtual Böcker Isbn13Navigation { get; set; } = null!;

    public virtual Ordrar Order { get; set; } = null!;
}
