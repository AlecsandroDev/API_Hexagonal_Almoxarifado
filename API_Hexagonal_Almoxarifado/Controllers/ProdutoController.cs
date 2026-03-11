using API_Hexagonal_Almoxarifado.DTOs;
using API_Hexagonal_Almoxarifado.Entities;
using API_Hexagonal_Almoxarifado.Interfaces.IServices;
using Microsoft.AspNetCore.Mvc;
using System.Collections;

namespace API_Hexagonal_Almoxarifado.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoServices _services;
        public ProdutoController(IProdutoServices services)
        {
            _services = services;
        }


        [HttpGet("ListarEstoque")]
        public IActionResult ListarEstoque()
        {
            try
            {
                List<Produto> produtosResponse = _services.ListarEstoque();
                return Ok(produtosResponse);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("FiltrarProduto")]
        public IActionResult FiltrarProduto([FromQuery] string Descricao)
        {
            try
            {
                List<Produto> produtosResponse = _services.FiltrarProduto(Descricao);
                return Ok(produtosResponse);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpPost("AdicionarProduto")]
        public IActionResult AdicionarProduto([FromQuery] CadastrarProdutoDTO cadastrarProdutoDTO)
        {
            try
            {
                _services.AdicionarProduto(cadastrarProdutoDTO);
                return Created();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("RemoverProduto")]
        public IActionResult RemoverProduto([FromQuery] RemoverProdutoDTO removerProdutoDTO)
        {
            try
            {
                _services.RemoverProduto(removerProdutoDTO);
                return Ok("Produto removido com sucesso !");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
