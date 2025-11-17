using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

 namespace Hotel.Models
    {
        public class Evento
        {
            public string Nome { get; set; }
            public double ValorPorPessoa { get; set; }
            public DateTime DataInicio { get; set; }
            public DateTime DataFim { get; set; }
            public int NumeroParticipantes { get; set; }

            public int DuracaoDias => (int)(DataFim - DataInicio).TotalDays;

            public double CalcularCusto()
            {
                return ValorPorPessoa * NumeroParticipantes;
            }
        }
    }

