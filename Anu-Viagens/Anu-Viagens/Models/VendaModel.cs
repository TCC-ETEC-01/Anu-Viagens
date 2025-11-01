namespace Anu_Viagens.Models
{
    public class VendaModel
    {
        public PassagemModel IdPassagem { get; set; }
        public ClienteModel IdCliente { get; set; }
        public int IdVenda { get; set; }
        public decimal Valor { get; set; }
        public FuncionarioModel IdFuncionario { get; set; }
        public string FormaPagamento { get; set; }
        public DateTime DataVenda { get; set; }

    }
}
