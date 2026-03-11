using API_Hexagonal_Almoxarifado.DTOs;
using API_Hexagonal_Almoxarifado.Entities;
using API_Hexagonal_Almoxarifado.Interfaces.IRepositories;
using API_Hexagonal_Almoxarifado.Interfaces.IServices;

namespace API_Hexagonal_Almoxarifado.Services
{
    public class ProdutoServices : IProdutoServices
    {
        private readonly IProdutoRepositories _repositories;
        public ProdutoServices(IProdutoRepositories repositories)
        {
            _repositories = repositories;
        }

        public List<Produto> ListarEstoque()
        {
            try 
            {
                List<Produto> produtos = _repositories.ListarEstoque();
                return produtos;
            } 
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        
        public List<Produto> FiltrarProduto(string Descricao)
        {
            try
            {
                List<Produto> produtos = _repositories.FiltrarProduto(Descricao);
                return produtos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void AdicionarProduto(CadastrarProdutoDTO cadastrarProdutoDTO)
        {
            try
            {
                if (cadastrarProdutoDTO.Quantidade <= 0)
                {
                    throw new Exception("Quantidade de itens para adicionar precisa ser maior que zero !");
                }

                if (cadastrarProdutoDTO.Quantidade < 0)
                {
                    throw new Exception("Não pode ser adicionado quantidades negativas !");
                }

                Produto produtoNovo = new Produto();
                produtoNovo.Nome = cadastrarProdutoDTO.Nome;
                produtoNovo.Descricao = cadastrarProdutoDTO.Descricao;
                produtoNovo.Quantidade = cadastrarProdutoDTO.Quantidade;

                _repositories.AdicionarProduto(produtoNovo);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void RemoverProduto(RemoverProdutoDTO removerProdutoDTO)
        {
            try
            {
                if (removerProdutoDTO.Quantidade <= 0)
                {
                    throw new Exception("Quantidade de itens para remover precisa ser maior que zero !");
                }

                Produto produtoConsulta = _repositories.BuscarProduto(removerProdutoDTO.Id);
                if (produtoConsulta == null)
                {
                    throw new Exception("Não pode ser removidos produtos que não existe no estoque !");
                }


                if (produtoConsulta.Quantidade <= 0)
                {
                    throw new Exception("Não pode ser removidos produtos com estoque zerado !");
                }

                if (produtoConsulta.Quantidade < removerProdutoDTO.Quantidade)
                {
                    throw new Exception("Limite de produtos a serem removidos atingido !");
                }

                _repositories.RemoverProduto(removerProdutoDTO);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
