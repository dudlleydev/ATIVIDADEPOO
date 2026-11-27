using LocadoraApi.Models;
using LocadoraApi.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LocadoraApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VeiculosController : ControllerBase
{
    private readonly IVeiculoRepository _repository;

    public VeiculosController(IVeiculoRepository repository)
    {
        _repository = repository;
    }

    
    [HttpGet]
    public IActionResult Listar()
    {
        var resultado = _repository.ObterTodos().Select(v => new
        {
            id = v.Id,
            tipo = v.GetType().Name,
            placa = v.Placa,
            modelo = v.Modelo,
            anofabricacao = v.AnoFabricacao,
            descricao = v.Descricao(),
            diaria = v.CalcularDiaria()
        });

        return Ok(resultado);
    }

    
    [HttpPost("carro")]
    public IActionResult CadastrarCarro([FromBody] Carro? carro)
    {
        if (carro is null)
        {
            return BadRequest("Os dados do carro são obrigatórios.");
        }

      
        if (string.IsNullOrWhiteSpace(carro.Placa))
        {
            return BadRequest("A placa do carro é obrigatória.");
        }

        if (string.IsNullOrWhiteSpace(carro.Modelo))
        {
            return BadRequest("O modelo do carro é obrigatório.");
        }

        int anoMaximo = DateTime.Today.Year + 1;
        if (carro.AnoFabricacao < 1900 || carro.AnoFabricacao > anoMaximo)
        {
            return BadRequest($"O ano de fabricação deve estar entre 1900 e {anoMaximo}.");
        }

        // RV04: Número de portas entre 2 e 5
        if (carro.NumeroPortas < 2 || carro.NumeroPortas > 5)
        {
            return BadRequest("O número de portas deve estar entre 2 e 5.");
        }

        _repository.Adicionar(carro);

        return CreatedAtAction(nameof(Listar), carro);
    }

    
    [HttpGet("{id}/valor")]
    public IActionResult ObterValor(int id)
    {
        var veiculo = _repository.ObterPorId(id);

        if (veiculo is null)
        {
            return NotFound("Veículo não encontrado.");
        }

        DateTime hoje = DateTime.Today;
        decimal diaria = veiculo.CalcularDiaria();

        DateTime? dataDevolucaoPrevista = veiculo.DataLocacao?.AddDays(Veiculo.PrazoLocacaoDias);

        int diasLocados = veiculo.DataLocacao.HasValue
            ? Math.Max(0, (hoje - veiculo.DataLocacao.Value.Date).Days)
            : 0;

        decimal valorTotal = diasLocados * diaria;

        return Ok(new
        {
            id = veiculo.Id,
            placa = veiculo.Placa,
            dataLocacao = veiculo.DataLocacao,
            dataDevolucaoPrevista = dataDevolucaoPrevista,
            diaria = diaria,
            diasLocados = diasLocados,
            valorTotal = valorTotal
        });
    }
}