namespace MauiAppMeuHotel2.Views
{
    public partial class ContratacaoHospedagem : ContentPage
    {
        public ContratacaoHospedagem()
        {
            InitializeComponent();

            // carrega as suítes (pode trocar por source real depois)
            var suites = new List<string>
            {
                "Suíte Luxo",
                "Suíte Premium",
                "Suíte Master",
                "Suíte Econômica",
                "Suíte Família"
            };

            // garante  o picker  (InitializeComponent precisa ter rodado)
            pck_quarto.ItemsSource = suites;
        }

        private async void BtnAddHospedes_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert("Hóspedes", $"Adultos: {stp_adultos.Value}\nCrianças: {stp_criancas.Value}", "OK");
        }

        private async void BtnSuite_Clicked(object sender, EventArgs e)
        {
            var suite = pck_quarto.SelectedItem?.ToString();
            if (suite == null)
            {
                await DisplayAlert("Aviso", "Selecione uma suíte primeiro!", "OK");
                return;
            }
            await DisplayAlert("Suíte", $"Você selecionou a {suite}.", "OK");
        }

        private async void BtnEstadia_Clicked(object sender, EventArgs e)
        {
            var checkin = dtpck_checkin.Date.ToString("dd/MM/yyyy");
            var checkout = dtpck_checkout.Date.ToString("dd/MM/yyyy");
            await DisplayAlert("Período", $"Check-in: {checkin}\nCheck-out: {checkout}", "OK");
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert("Avançar", "Prosseguindo para a próxima etapa...", "OK");
        }
    }
}
