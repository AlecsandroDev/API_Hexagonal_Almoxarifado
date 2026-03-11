using API_Hexagonal_Almoxarifado.DTOs;
using API_Hexagonal_Almoxarifado.Entities;

namespace API_Hexagonal_Almoxarifado.Interfaces.IRepositories
{
    public interface IProdutoRepositories
    {
        public Produto BuscarProduto(Guid Id);
        public List<Produto> ListarEstoque();
        public List<Produto> FiltrarProduto(string Descricao);
        public void AdicionarProduto(Produto produto);
        public void RemoverProduto(RemoverProdutoDTO removerProdutoDTO);

    }
}
