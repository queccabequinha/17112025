using Hotel.Models;
using Hotel.View;
using Hotel.Models;
using Microsoft.Maui.Media;

namespace Hotel;

public partial class App : Application
{
    public List<Quarto> lista_quartos { get; set; }
    public List<Evento> lista_eventos { get; set; }

    public App()
    {
        InitializeComponent();

        lista_quartos = new List<Quarto>
        {
            new Quarto { Descricao = "Hotel Simples", ValorDiaria = 150 },
            new Quarto { Descricao = "Hotel Luxo", ValorDiaria = 120 },
            new Quarto { Descricao = "Casa Simples", ValorDiaria = 200 },
            new Quarto { Descricao = "Casa Luxo", ValorDiaria = 250 }
        };

        lista_eventos = new List<Evento>
    {
        new Evento { Nome = "Casamento",         ValorPorPessoa = 300 },
        new Evento { Nome = "Formatura",         ValorPorPessoa = 250 },
        new Evento { Nome = "Aniversário",       ValorPorPessoa = 180 },
        new Evento { Nome = "Evento Corporativo",ValorPorPessoa = 220 }
    };
        MainPage = new NavigationPage(new ContratacaoHospedagem());
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = base.CreateWindow(activationState);
        window.Width = 400;
        window.Height = 600;
        return window;
    }
}
