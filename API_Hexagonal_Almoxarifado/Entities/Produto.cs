namespace API_Hexagonal_Almoxarifado.Entities
{
    public class Produto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public int Quantidade { get; set; }

        public Produto()
        {
            Id = Guid.NewGuid();
        }
    }
}
