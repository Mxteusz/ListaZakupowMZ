using System.Collections.Generic;

namespace ListaZakupow.Models;

public class Kategoria
{
    public string Nazwa { get; set; }
    public List<Produkt> Produkty { get; set; } = new List<Produkt>();
}
