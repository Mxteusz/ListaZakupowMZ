namespace ListaZakupow.Models;

public class Produkt
{
    public string Nazwa { get; set; }
    public string Jednostka { get; set; }
    public int Ilosc { get; set; } = 1;
    public bool Kupiony { get; set; } = false;
}
