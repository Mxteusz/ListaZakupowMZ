using System;
using System.Linq;
using Microsoft.Maui.Controls;
using ListaZakupow.Models;

namespace ListaZakupow.Views;

public partial class KategoriaView : ContentView
{
    public Kategoria Kategoria { get; set; }
    private bool _czyRozwinieta = true;

    public KategoriaView(Kategoria kategoria)
    {
        InitializeComponent();
        Kategoria = kategoria;
        NazwaKategoriiLabel.Text = Kategoria.Nazwa;
        ProduktyStack.IsVisible = _czyRozwinieta;
        OdswiezProdukty();
    }

    private void NazwaKategorii_Tapped(object sender, EventArgs e)
    {
        _czyRozwinieta = !_czyRozwinieta;
        ProduktyStack.IsVisible = _czyRozwinieta;
    }

    private async void DodajProdukt_Clicked(object sender, EventArgs e)
    {
        string nazwa = await Application.Current.MainPage.DisplayPromptAsync(
            "Nowy produkt", "Podaj nazwê produktu");
        if (string.IsNullOrWhiteSpace(nazwa)) return;

        string jednostka = await Application.Current.MainPage.DisplayPromptAsync(
            "Jednostka", "Podaj jednostkê (szt., kg, l...)");
        if (string.IsNullOrWhiteSpace(jednostka)) jednostka = "szt.";

        int ilosc = 1;

        var produkt = new Produkt
        {
            Nazwa = nazwa,
            Jednostka = jednostka,
            Ilosc = ilosc,
            Kupiony = false
        };

        Kategoria.Produkty.Add(produkt);

        OdswiezProdukty();
    }

    public void OdswiezProdukty()
    {
        ProduktyStack.Children.Clear();

        foreach (var produkt in Kategoria.Produkty.OrderBy(p => p.Kupiony))
        {
            var view = new ProduktView(produkt, this);
            ProduktyStack.Children.Add(view);
        }
    }

    public void UsunProdukt(Produkt produkt)
    {
        Kategoria.Produkty.Remove(produkt);
        OdswiezProdukty();
    }
}
