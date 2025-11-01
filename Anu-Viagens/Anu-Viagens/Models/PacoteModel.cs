namespace Anu_Viagens.Models
{
    public class PacoteModel
    {
        public int IdPacote { get; set; }
        public ProdutoModel IdProduto { get; set; }
        public PassagemModel IdPassagem { get; set; }
        public string NomePacote { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
    }
}
