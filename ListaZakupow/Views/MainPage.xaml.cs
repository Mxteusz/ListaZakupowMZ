using ListaZakupow.Models;
using ListaZakupow.Views;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace ListaZakupow;

public partial class MainPage : ContentPage
{
    private ObservableCollection<Kategoria> Kategorie;
    private string Plik = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "lista.json");

    public MainPage()
    {
        InitializeComponent();
        WczytajDane();
        PokazKategorie();
    }

    private void WczytajDane()
    {
        if (File.Exists(Plik))
        {
            string json = File.ReadAllText(Plik);
            Kategorie = JsonSerializer.Deserialize<ObservableCollection<Kategoria>>(json)
                        ?? new ObservableCollection<Kategoria>();
        }
        else
        {
            Kategorie = new ObservableCollection<Kategoria>
            {
                new Kategoria
                {
                    Nazwa = "Nabiał",
                    Produkty = new List<Produkt>
                    {
                        new Produkt { Nazwa = "Mleko", Ilosc = 1, Jednostka = "l", Kupiony = false },
                        new Produkt { Nazwa = "Ser żółty", Ilosc = 2, Jednostka = "szt.", Kupiony = false }
                    }
                },
                new Kategoria
                {
                    Nazwa = "Warzywa",
                    Produkty = new List<Produkt>
                    {
                        new Produkt { Nazwa = "Pomidor", Ilosc = 5, Jednostka = "szt.", Kupiony = false },
                        new Produkt { Nazwa = "Marchew", Ilosc = 3, Jednostka = "kg", Kupiony = false }
                    }
                },
                new Kategoria
                {
                    Nazwa = "AGD",
                    Produkty = new List<Produkt>
                    {
                        new Produkt { Nazwa = "Czajnik", Ilosc = 1, Jednostka = "szt.", Kupiony = false }
                    }
                }
            };
        }
    }

    private void PokazKategorie()
    {
        KategorieStack.Children.Clear();

        var przyciskDodaj = new Button
        {
            Text = "Dodaj kategorię",
            HorizontalOptions = LayoutOptions.FillAndExpand
        };
        przyciskDodaj.Clicked += DodajKategorie_Clicked;
        KategorieStack.Children.Add(przyciskDodaj);

        foreach (var kategoria in Kategorie)
        {
            KategorieStack.Children.Add(new KategoriaView(kategoria));
        }
    }

    private async void DodajKategorie_Clicked(object sender, EventArgs e)
    {
        string nazwa = await DisplayPromptAsync("Nowa kategoria", "Podaj nazwę kategorii:");
        if (string.IsNullOrWhiteSpace(nazwa)) return;

        var nowaKategoria = new Kategoria { Nazwa = nazwa, Produkty = new List<Produkt>() };
        Kategorie.Add(nowaKategoria);
        PokazKategorie();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        ZapiszDane();
    }

    private void ZapiszDane()
    {
        string json = JsonSerializer.Serialize(Kategorie);
        File.WriteAllText(Plik, json);
    }
}
