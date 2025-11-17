using Hotel.Models;
using Microsoft.Maui.Controls;

namespace Hotel.View
{
    public partial class ContratacaoHospedagem : ContentPage
    {
        App PropriedadesApp;

        public ContratacaoHospedagem()
        {
            InitializeComponent();

            PropriedadesApp = (App)Application.Current;

            pck_quarto.ItemsSource = PropriedadesApp.lista_quartos;
            pck_evento.ItemsSource = PropriedadesApp.lista_eventos;

            dtpck_checkin.MinimumDate = DateTime.Now;
        }

        private void dtpck_checkin_DateSelected(object sender, DateChangedEventArgs e)
        {
            dtpck_checkout.MinimumDate = dtpck_checkin.Date.AddDays(1);
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            if (pck_quarto.SelectedItem == null || pck_evento.SelectedItem == null)
            {
                await DisplayAlert("Erro", "Selecione o local e o evento.", "OK");
                return;
            }

            int pessoas = (int)stp_pessoas.Value;

            Quarto quarto = (Quarto)pck_quarto.SelectedItem;
            Evento evento = (Evento)pck_evento.SelectedItem;

            DateTime inicio = dtpck_checkin.Date;
            DateTime fim = dtpck_checkout.Date;
            int dias = (int)(fim - inicio).TotalDays;

            if (dias <= 0)
            {
                await DisplayAlert("Erro", "O check-out deve ser depois do check-in!", "OK");
                return;
            }

            evento.DataInicio = inicio;
            evento.DataFim = fim;
            evento.NumeroParticipantes = pessoas;

            double total = evento.CalcularCusto() + (quarto.ValorDiaria * dias);

            await Navigation.PushAsync(new HospedagemContratada(
                pessoas,
                quarto.Descricao,
                evento.Nome,
                inicio,
                fim,
                dias,
                total
            ));
        }
    }
}
