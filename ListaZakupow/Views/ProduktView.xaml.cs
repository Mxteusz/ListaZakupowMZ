using ListaZakupow.Models;
using Microsoft.Maui.Controls;

namespace ListaZakupow.Views;

public partial class ProduktView : ContentView
{
    private Produkt _produkt;
    private KategoriaView _kategoriaView;

    public ProduktView(Produkt produkt, KategoriaView kategoriaView)
    {
        InitializeComponent();
        _produkt = produkt;
        _kategoriaView = kategoriaView;
        Odswiez();
    }

    private void Odswiez()
    {
        NazwaLabel.Text = _produkt.Nazwa;
        IloscLabel.Text = $"{_produkt.Ilosc} {_produkt.Jednostka}";

        if (_produkt.Kupiony)
        {
            NazwaLabel.TextDecorations = TextDecorations.Strikethrough;
            Opacity = 0.5;
        }
        else
        {
            NazwaLabel.TextDecorations = TextDecorations.None;
            Opacity = 1;
        }
    }

    private void Plus_Clicked(object sender, EventArgs e)
    {
        _produkt.Ilosc++;
        Odswiez();
    }

    private void Minus_Clicked(object sender, EventArgs e)
    {
        if (_produkt.Ilosc > 1)
            _produkt.Ilosc--;

        Odswiez();
    }

    private void Kupione_Tapped(object sender, EventArgs e)
    {
        _produkt.Kupiony = !_produkt.Kupiony;
        _kategoriaView.OdswiezProdukty();
    }

    private void Usun_Clicked(object sender, EventArgs e)
    {
        _kategoriaView.UsunProdukt(_produkt);
    }
}
