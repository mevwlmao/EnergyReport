using System.Globalization;

namespace EnergyReport.Library;

public static class CsvLezer
{
    public static List<GasStand> LeesGas(string tekst)
    {
        List<GasStand> lijst = new List<GasStand>();
        string[] regels = tekst.Split("\n", StringSplitOptions.RemoveEmptyEntries);

        for (int i = 1; i < regels.Length; i++)
        {
            string[] delen = regels[i].Trim().Split(";");
            if (delen.Length < 2) continue;

            GasStand stand = new GasStand();
            stand.Datum = DateTime.ParseExact(delen[0], "yyyy-MM-dd", CultureInfo.InvariantCulture);
            stand.Stand = double.Parse(delen[1], CultureInfo.InvariantCulture);
            lijst.Add(stand);
        }
        return lijst;
    }


    public static List<StroomStand> LeesStroom(string tekst)
    {
        List<StroomStand> lijst = new List<StroomStand>();
        string[] regels = tekst.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        for (int i = 1; i < regels.Length; i++)
        {
            string[] delen = regels[i].Trim().Split(';');
            if (delen.Length < 3) continue;

            StroomStand stand = new StroomStand();
            stand.Datum = DateTime.ParseExact(delen[0], "yyyy-MM-dd", CultureInfo.InvariantCulture);
            stand.Normaal = double.Parse(delen[1], CultureInfo.InvariantCulture);
            stand.Dal = double.Parse(delen[2], CultureInfo.InvariantCulture);
            lijst.Add(stand);
        }
        return lijst;
    }
}