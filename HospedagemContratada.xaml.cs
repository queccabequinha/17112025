using Microsoft.Maui.Controls;

namespace Hotel.View
{
    public partial class HospedagemContratada : ContentPage
    {
        public HospedagemContratada(int pessoas, string local, string evento, DateTime inicio, DateTime fim, int dias, double total)
        {
            InitializeComponent();

            lblPessoas.Text = pessoas.ToString();
            lblSuite.Text = local;
            lblEvento.Text = evento;

            lblCheckin.Text = inicio.ToString("dd/MM/yyyy");
            lblCheckout.Text = fim.ToString("dd/MM/yyyy");

            lblEstadia.Text = dias.ToString();
            lblValorTotal.Text = total.ToString("C2");
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}







