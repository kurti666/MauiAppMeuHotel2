using Microsoft.Maui.Controls;
using System.Diagnostics;

namespace MauiAppMeuHotel2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            // so um teste para verificar se as imagens estão sendo encontradas
            try
            {
                var testImage = ImageSource.FromFile("ibishotel.jpg");
                Debug.WriteLine(testImage != null ? "Imagem 1" : " Imagem 2");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"erro ao carregar : {ex.Message}");
            }
        }
    }
}
