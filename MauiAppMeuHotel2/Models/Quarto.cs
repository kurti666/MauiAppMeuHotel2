using System;

namespace MauiAppMeuHotel2.Models
{
 
    public class Quarto
    {
        public string Tipo { get; set; }       // nome ou tipo do quarto
        public double ValorDiaria { get; set; } // valor da diaia e

        // opcional
        public override string ToString()
        {
            return Tipo;
        }
    }
}
