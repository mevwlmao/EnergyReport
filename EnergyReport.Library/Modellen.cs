using System;
namespace EnergyReport.Library;


// 1 regel uit gas csv bestannd
public class GasStand
{
    public DateTime Datum { get; set; }
    public double Stand { get; set; }
}

// 1 regel uit csv stroom bestand
public class StroomStand
{
    public DateTime Datum { get; set; }
    public double Normaal { get; set; }
    public double Dal { get; set; }
}


// prijzen
public static class Prijzen
{
    // euro per m3 
    public const double Gas = 1.59;
    // euro per kWh
    public const double StroomNormaal = 0.40;
    // euro per kWh 
    public const double StroomDal = 0.36; 

}

// verbruik van 1 dag
public class DagVerbruik
{
    public DateTime Datum { get; set; }
    public double StroomNormaal { get; set; }
    public double StroomDal { get; set; }
    public double Gas { get; set;}

    public double Stroom => StroomNormaal + StroomDal;
    public double Euro => StroomNormaal * Prijzen.StroomNormaal
                        + StroomDal * Prijzen.StroomDal
                        + Gas * Prijzen.Gas;
}

public class Periode
{
    public string Label { get; set; } = "";
    public bool HeeftData { get; set; }
    public double Stroom { get; set; }
    public double Gas { get; set; }
    public double Euro { get; set; }
}