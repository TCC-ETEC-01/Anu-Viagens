namespace Anu_Viagens.Models
{
    public class PassagemModel
    {
        public int IdPassagem { get; set; }
        public string Assento { get; set; }
        public decimal Valor { get; set; }
         public DateTime DataCompra { get; set; }
        public ViagemModel IdViagem { get; set; }
        public ClienteModel IdCliente { get; set; }
        public string Situacao { get; set; }
        public TransporteModel IdTransporte { get; set; }
        public string Translado { get; set; }

    }
}
