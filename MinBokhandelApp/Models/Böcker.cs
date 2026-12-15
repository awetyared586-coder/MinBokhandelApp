using System;
using System.Collections.Generic;

namespace MinBokhandelApp.Models;

public partial class Böcker
{
    public string Isbn13 { get; set; } = null!;

    public string Titel { get; set; } = null!;

    public string Språk { get; set; } = null!;

    public decimal Pris { get; set; }

    public int? AntalSidor { get; set; }

    public DateOnly Utgivningsdatum { get; set; }

    public virtual ICollection<LagerSaldo> LagerSaldos { get; set; } = new List<LagerSaldo>();

    public virtual ICollection<Orderrader> Orderraders { get; set; } = new List<Orderrader>();

    public virtual ICollection<Författare> Författares { get; set; } = new List<Författare>();

    public virtual ICollection<Leverantörer> Leverantörs { get; set; } = new List<Leverantörer>();
}
