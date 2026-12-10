using System;
using System.Collections.Generic;

namespace MinBokhandelApp.Models;

public partial class Leverantörer
{
    public int Id { get; set; }

    public string Namn { get; set; } = null!;

    public string Organisationsnummer { get; set; } = null!;

    public string Epostadress { get; set; } = null!;

    public string Mobilnummer { get; set; } = null!;

    public string Adress { get; set; } = null!;

    public string Postnummer { get; set; } = null!;

    public string Ort { get; set; } = null!;

    public virtual ICollection<Böcker> Isbn13s { get; set; } = new List<Böcker>();
}
