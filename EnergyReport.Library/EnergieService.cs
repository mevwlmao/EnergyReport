namespace EnergyReport.Library;

public class EnergieService
{
    private List<DagVerbruik> dagen = new List<DagVerbruik>();
    private static readonly string[] maanden =
        { "Jan", "Feb", "Mrt", "Apr", "Mei", "Jun", "Jul", "Aug", "Sep", "Okt", "Nov", "Dec" };

    public DateTime EersteDatum { get; private set; }
    public DateTime LaatsteDatum { get; private set; }
    public bool HeeftData => dagen.Count > 0;

    public bool Laden(string gasCsv, string stroomCsv)
    {
    List<GasStand> gas = CsvLezer.LeesGas(gasCsv);
    List<StroomStand> stroom = CsvLezer.LeesStroom(stroomCsv);

    gas = gas.OrderBy(g => g.Datum).ToList();
    stroom = stroom.OrderBy(s => s.Datum).ToList();

    if (gas.Count != stroom.Count) return false;

    for (int i = 1; i < gas.Count; i++)
    {
        if (gas[i].Datum == gas[i - 1].Datum) continue;

        DagVerbruik dag = new DagVerbruik();
        dag.Datum = gas[i].Datum;
        dag.Gas = gas[i].Stand - gas[i - 1].Stand;
        dag.StroomNormaal = stroom[i].Normaal - stroom[i - 1].Normaal;
        dag.StroomDal = stroom[i].Dal - stroom[i - 1].Dal;

        dagen.RemoveAll(d => d.Datum == dag.Datum);
        dagen.Add(dag);
    }

    dagen = dagen.OrderBy(d => d.Datum).ToList();
    if (dagen.Count > 0)
    {
        EersteDatum = dagen[0].Datum;
        LaatsteDatum = dagen[dagen.Count - 1].Datum;
    }
    return true;
    }

    public List<Periode> GetPerJaar()
    {
        List<Periode> lijst = new List<Periode>();
        foreach (int jaar in dagen.Select(d => d.Datum.Year).Distinct().OrderBy(j => j))
        {
            lijst.Add(MaakPeriode(jaar.ToString(), dagen.Where(d => d.Datum.Year == jaar).ToList()));
        }
        return lijst;
    }

    public List<Periode> GetPerMaand(int jaar)
    {
        List<Periode> lijst = new List<Periode>();
        for (int m = 1; m <= 12; m++)
        {
            lijst.Add(MaakPeriode(maanden[m - 1],
                dagen.Where(d => d.Datum.Year == jaar && d.Datum.Month == m).ToList()));
        }
        return lijst;
    }

    public List<Periode> GetPerDag(int jaar, int maand)
    {
        List<Periode> lijst = new List<Periode>();
        int aantal = DateTime.DaysInMonth(jaar, maand);
        for (int dag = 1; dag <= aantal; dag++)
        {
            DateTime datum = new DateTime(jaar, maand, dag);
            lijst.Add(MaakPeriode(dag.ToString(), dagen.Where(d => d.Datum == datum).ToList()));
        }
        return lijst;
    }

    public bool HeeftDataInJaar(int jaar)
    {
        return dagen.Any(d => d.Datum.Year == jaar);
    }

    public bool HeeftDataInMaand(int jaar, int maand)
    {
        return dagen.Any(d => d.Datum.Year == jaar && d.Datum.Month == maand);
    }

    public List<DagVerbruik> GetDuursteDagen(int aantal)
    {
        return dagen.OrderByDescending(d => d.Euro).Take(aantal).ToList();
    }

    private Periode MaakPeriode(string label, List<DagVerbruik> lijst)
    {
        Periode p = new Periode();
        p.Label = label;
        p.HeeftData = lijst.Count > 0;
        p.Stroom = lijst.Sum(d => d.Stroom);
        p.Gas = lijst.Sum(d => d.Gas);
        p.Euro = lijst.Sum(d => d.Euro);
        return p;
    }
}