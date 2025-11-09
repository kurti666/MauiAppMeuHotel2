using MauiAppMeuHotel2.Models;
using System.Collections.Generic;
using Microsoft.Maui.Controls;
using MauiAppMeuHotel2.Views;

namespace MauiAppMeuHotel2
{
    public partial class App : Application
    {
        // 🔹 Lista de quartos disponível em todo o aplicativo
        public List<Quarto> lista_quartos { get; set; }

        public App()
        {
            InitializeComponent();

            // 🔹 Inicializa a lista de quartos
            lista_quartos = new List<Quarto>
            {
                new Quarto { Tipo = "Standard", ValorDiaria = 200 },
                new Quarto { Tipo = "Luxo", ValorDiaria = 350 },
                new Quarto { Tipo = "Suíte Master", ValorDiaria = 500 }
            };

           
            MainPage = new NavigationPage(new ContratacaoHospedagem());
        }
    }
}
