namespace Hotel.Models
{
    public class Hospedagem
    {
        public Quarto LocalSelecionado { get; set; }
        public int QntPessoas { get; set; }
        public DateTime DataCheckIn { get; set; }
        public DateTime DataCheckOut { get; set; }
        public int Estadia
        {
            get => DataCheckOut.Subtract(DataCheckIn).Days;
        }
        public double ValorTotal
        {
            get
            {
                double valor_adultos = QntPessoas * LocalSelecionado.ValorDiaria;

                double total = (valor_adultos) * Estadia;

                return total;
            }
        }
    }
}
