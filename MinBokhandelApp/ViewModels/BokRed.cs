using System;
using System.Collections.Generic;
using System.Text;

namespace MinBokhandelApp.ViewModels;

public class BokRad
{
    public string Isbn13 { get; set; } = "";

    public string Titel { get; set; } = "";

    public string Språk { get; set; } = "";

    public decimal Pris { get; set; }

    public int? AntalSidor { get; set; }

    public DateOnly Utgivningsdatum { get; set; }

    public string FörfattareNamn { get; set; } = "";
}