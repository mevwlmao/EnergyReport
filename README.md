# Energy Report

C#-app (.NET MAUI) waarmee klanten van een energieleverancier hun gas-, stroom- en kostenverbruik per jaar, maand en dag kunnen zien. Schoolproject (MBO Software Development, 2 weken).

![Screenshot](docs/screenshot.png)

## Functies
- Overzicht van stroom, gas en kosten in euro
- Per jaar, maand of dag
- Navigatie alleen mogelijk als er data is
- Top 5 duurste dagen
- Gegevens uit CSV-bestanden (2022, 2023, 2024)

## Opbouw
- `EnergyReport.Library`: de logica (CSV lezen, verbruik en kosten uitrekenen)
- `EnergyReport.App`: de MAUI-interface

## Draaien (Mac)
```bash
cd EnergyReport.App
dotnet build -f net11.0-maccatalyst
dotnet build -t:Run -f net11.0-maccatalyst
```

## Bekend probleem
De knop "Importeer CSV" werkt niet op mijn Mac: de bestandskiezer geeft niets terug. De CSV's worden daarom bij het opstarten geladen uit `Resources/Raw`.