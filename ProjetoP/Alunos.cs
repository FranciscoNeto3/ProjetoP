using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoP


{
    public class Alunos

    {
        public int Codigo { get; set; }
        public required string Nome { get; set; }
        public int Saldo { get; set; }

    }
    public class Compras
    {
        public int Codigo { get; set; }
        public int AlunoCodigo { get; set; }
        public DateTime DataCompra { get; set; }
        public int Quantidade { get; set; }

    }
    public class Impressoes
    {
        public int Codigo { get; set; }
        public int CodigoAluno { get; set; }
        public DateTime CataImprassoes { get; set; }
        public int Quantidade { get; set; }

    }
    public class Historico
    {
        public int Codigo { get; set; }
        public int AlunoCodigo { get; set; }
        public DateTime DataHistorico { get; set; }
        public string TipoMovimentacao { get; set; }
        public int Quantidade { get; set; }
        public int SaldoAntes { get; set; }
        public int SaldoDepois { get; set; }


    }

}