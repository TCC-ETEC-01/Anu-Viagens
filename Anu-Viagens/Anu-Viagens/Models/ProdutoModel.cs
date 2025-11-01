namespace Anu_Viagens.Models
{
    public class ProdutoModel
    {
        public int IdProduto { get; set; }
        public string NomeProduto { get; set; }
        public decimal? Valor { get; set; }
        public string Descricao { get; set; }
        public int Quantidade { get; set; }
    }
}
