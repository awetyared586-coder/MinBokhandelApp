using System;
using System.Collections.Generic;

namespace MinBokhandelApp.Models;

public partial class Ordrar
{
    public int Id { get; set; }

    public int KundId { get; set; }

    public DateOnly Orderdatum { get; set; }

    public string Orderstatus { get; set; } = null!;

    public DateOnly? Leveransdatum { get; set; }

    public virtual ICollection<Betalningar> Betalningars { get; set; } = new List<Betalningar>();

    public virtual Kunder Kund { get; set; } = null!;

    public virtual ICollection<Orderrader> Orderraders { get; set; } = new List<Orderrader>();
}
