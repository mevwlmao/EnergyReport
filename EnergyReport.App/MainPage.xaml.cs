using System.Globalization;
using EnergyReport.Library;

namespace EnergyReport.App;

public partial class MainPage : ContentPage
{
    EnergieService service = new EnergieService();
    string soort = "Stroom";   
    string niveau = "Maand";    
    DateTime huidig = DateTime.Today;

    public MainPage()
    {
        InitializeComponent();
	}

    protected override async void OnAppearing()
    {
    base.OnAppearing();
    if (service.HeeftData) return;

    service.Laden(await LeesBestand("meterstanden_gas_2022.csv"),
                  await LeesBestand("meterstanden_stroom_2022.csv"));
    service.Laden(await LeesBestand("meterstanden_gas_2023.csv"),
              await LeesBestand("meterstanden_stroom_2023.csv"));
    service.Laden(await LeesBestand("meterstanden_gas_2024.csv"),
                  await LeesBestand("meterstanden_stroom_2024.csv"));
    StartPeriode();
    }

    private async Task<string> LeesBestand(string naam)
    {
        using var stream = await FileSystem.OpenAppPackageFileAsync(naam);
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync();
    }

    // Begin bij de laatste maand waar data van is
    private void StartPeriode()
    {
        if (service.HeeftData)
        {
            huidig = new DateTime(service.LaatsteDatum.Year, service.LaatsteDatum.Month, 1);
        }
        ToonGegevens();
        ToonDuursteDagen();
    }

    private void OnSoortClicked(object? sender, EventArgs e)
    {
        soort = ((Button)sender!).Text;
        ToonGegevens();
    }

    private void OnNiveauClicked(object? sender, EventArgs e)
    {
        niveau = ((Button)sender!).Text;
        ToonGegevens();
    }

    private void OnVorigeClicked(object? sender, EventArgs e) 
    { 
        Verplaats(-1); 
    }
    private void OnVolgendeClicked(object? sender, EventArgs e) 
    {
        Verplaats(1); 
    }

    private void ToonGegevens()
    {
        List<Periode> data;

        if (niveau == "Jaar")
        {
            data = service.GetPerJaar();
            PeriodeLabel.Text = "Alle jaren";
        }
        else if (niveau == "Maand")
        {
            data = service.GetPerMaand(huidig.Year);
            PeriodeLabel.Text = huidig.Year.ToString();
        }
        else
        {
            data = service.GetPerDag(huidig.Year, huidig.Month);
            PeriodeLabel.Text = huidig.ToString("MMMM yyyy", new CultureInfo("nl-NL"));
        }

        TitelLabel.Text = $"{soort} per {niveau.ToLower()}";
        TekenGrafiek(data);
        VorigeKnop.IsEnabled = KanNaar(-1);
        VolgendeKnop.IsEnabled = KanNaar(1);

        VorigeKnop.Opacity = VorigeKnop.IsEnabled ? 1 : 0.3;
        VolgendeKnop.Opacity = VolgendeKnop.IsEnabled ? 1 : 0.3;
        KleurKnoppen();
    }

    // Elke staaf is een BoxView, de hoogte hangt af van het verbruik
    private void TekenGrafiek(List<Periode> data)
    {
        GrafiekLayout.Children.Clear();

        double max = 0;
        foreach (Periode p in data)
        {
            if (Waarde(p) > max) max = Waarde(p);
        }

        double totaal = 0;
        foreach (Periode p in data)
        {
            double waarde = Waarde(p);
            totaal += waarde;
            double hoogte = max > 0 ? waarde / max * 300 : 0;

            BoxView balk = new BoxView();
            balk.WidthRequest = 50;
            balk.HeightRequest = hoogte;
            balk.CornerRadius = new CornerRadius(5);
            balk.Color = KiesKleur();
            balk.HorizontalOptions = LayoutOptions.Center;

            Label label = new Label();
            label.Text = p.Label;
            label.FontSize = 14;
            label.TextColor = Color.FromArgb("#000000");
            label.WidthRequest = 72;
            label.HorizontalTextAlignment = TextAlignment.Center;

            Label hoeveelheid = new Label();
            hoeveelheid.Text = $"{waarde:F2} {Eenheid()}";
            hoeveelheid.FontSize = 14;
            hoeveelheid.TextColor = Color.FromArgb("#1B2A49");
            hoeveelheid.WidthRequest = 72;
            hoeveelheid.HorizontalTextAlignment = TextAlignment.Center;

            VerticalStackLayout kolom = new VerticalStackLayout();
            kolom.VerticalOptions = LayoutOptions.End;
            kolom.Spacing = 2;
            kolom.Children.Add(balk);
            kolom.Children.Add(label);
            kolom.Children.Add(hoeveelheid);
            GrafiekLayout.Children.Add(kolom);
        }

        TotaalLabel.Text = $"Totaal: {totaal:F2} {Eenheid()}";
    }

    private async void OnImportClicked(object sender, EventArgs e)
    {
    try
    {
        FileResult? gasBestand = await FilePicker.Default.PickAsync();
        if (gasBestand == null) return;

        FileResult? stroomBestand = await FilePicker.Default.PickAsync();
        if (stroomBestand == null) return;

        string gas = await File.ReadAllTextAsync(gasBestand.FullPath);
        string stroom = await File.ReadAllTextAsync(stroomBestand.FullPath);

        if (service.Laden(gas, stroom))
        {
            StartPeriode();
        }
    }
    catch (Exception)
    {
        // ongeldig doet niks
    }
    }

    private bool KanNaar (int richting)
    {
        if (niveau == "Jaar") return false;

        if (niveau == "Maand")
        {
            return service.HeeftDataInJaar(huidig.AddYears(richting).Year);
        }

        DateTime nieuw = huidig.AddMonths(richting);
        return service.HeeftDataInMaand(nieuw.Year, nieuw.Month);
    }

    private void Verplaats(int richting)
    {
        if (niveau == "Maand") huidig = huidig.AddYears(richting);
        else if (niveau == "Dag")huidig = huidig.AddMonths(richting);
        ToonGegevens();
    }
    
    private void ToonDuursteDagen()
    {
        DuursteDagenLayout.Children.Clear();
        foreach (DagVerbruik dag in service.GetDuursteDagen(5))
        {
            Label label = new Label();
            label.Text = $"{dag.Datum:dd-MM-yyyy}: € {dag.Euro:F2}";
            label.FontSize = 18;
            label.TextColor = Colors.Black;
            DuursteDagenLayout.Children.Add(label);
        }
    }

    private double Waarde(Periode p)
    {
        if (soort == "Stroom") return p.Stroom;
        if (soort == "Gas") return p.Gas;
        return p.Euro;
    }

    private string Eenheid()
    {
        if (soort == "Stroom") return "kWh";
        if (soort == "Gas") return "m³";
        return "€";
    }

    private Color KiesKleur()
    {
        if (soort == "Stroom") return Colors.MediumPurple;
        if (soort == "Gas") return Colors.LightBlue;
        return Colors.LimeGreen;
    }

    private void KleurKnoppen()
    {
    ZetKnop(StroomKnop, soort == "Stroom");
    ZetKnop(GasKnop, soort == "Gas");
    ZetKnop(EuroKnop, soort == "Euro");
    ZetKnop(JaarKnop, niveau == "Jaar");
    ZetKnop(MaandKnop, niveau == "Maand");
    ZetKnop(DagKnop, niveau == "Dag");
    }

    private void ZetKnop(Button knop, bool actief)
    {
        knop.BackgroundColor = actief ? Color.FromArgb("#1B2A49") : Color.FromArgb("#E2E6EF");
        knop.TextColor = actief ? Colors.White : Color.FromArgb("#1B2A49");
    }
}