using API_Hexagonal_Almoxarifado.DTOs;
using API_Hexagonal_Almoxarifado.Entities;

namespace API_Hexagonal_Almoxarifado.Interfaces.IServices
{
    public interface IProdutoServices
    {
        public List<Produto> ListarEstoque();
        public List<Produto> FiltrarProduto(string Descricao);
        public void AdicionarProduto(CadastrarProdutoDTO cadastrarProdutoDTO);
        public void RemoverProduto(RemoverProdutoDTO removerProdutoDTO);

    }
}
