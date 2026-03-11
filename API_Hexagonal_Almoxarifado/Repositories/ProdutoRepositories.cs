using API_Hexagonal_Almoxarifado.Data.Context;
using API_Hexagonal_Almoxarifado.DTOs;
using API_Hexagonal_Almoxarifado.Entities;
using API_Hexagonal_Almoxarifado.Interfaces.IRepositories;

namespace API_Hexagonal_Almoxarifado.Repositories
{
    public class ProdutoRepositories : IProdutoRepositories
    {
        private readonly DataContext _context;
        public ProdutoRepositories(DataContext context)
        {
            _context = context;
        }

        public Produto BuscarProduto(Guid Id)
        {
            try
            {
                Produto produto = _context.Produtos
                    .Select(pro => pro)
                    .Where(pro => pro.Id == Id)
                    .FirstOrDefault();

                return produto;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<Produto> ListarEstoque()
        {
            try
            {
                List<Produto> produtos = _context.Produtos.ToList();

                return produtos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public List<Produto> FiltrarProduto(string Descricao)
        {
            try
            {
                List<Produto> produtos = _context.Produtos
                    .Select(pro => pro)
                    .Where(pro => pro.Descricao == Descricao)
                    .ToList();

                return produtos;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void AdicionarProduto(Produto produto)
        {
            try
            {
                _context.Produtos.Add(produto);
                _context.SaveChanges();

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
                Produto produtoRemover = _context.Produtos.Where(pro => pro.Id ==  removerProdutoDTO.Id).FirstOrDefault();

                produtoRemover.Quantidade -= removerProdutoDTO.Quantidade;
                _context.SaveChanges();

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
