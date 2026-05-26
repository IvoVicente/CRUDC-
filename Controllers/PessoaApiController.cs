using Microsoft.AspNetCore.Mvc;
using System.Data;
using Dapper;
using Npgsql;
using sirproject.Models;

namespace sirproject.Controllers;

[ApiController]
[Route("api/[controller]")] // Esta classe vai responder em: api/PessoaApi
public class PessoaApiController : ControllerBase
{
    private readonly string _connectionString;

    public PessoaApiController(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    // GET: api/PessoaApi
    [HttpGet]
    public IActionResult GetPessoas()
    {
        using (var con = new NpgsqlConnection(_connectionString))
        {
            var lista = con.Query<Pessoas>("SELECT * FROM pessoas").ToList();
            return Ok(lista); // Retorna JSON puro com status 200
        }
    }

    // POST: api/PessoaApi
    [HttpPost]
    public IActionResult CreatePessoa(Pessoas pessoas)
    {
        using (var con = new NpgsqlConnection(_connectionString))
        {
            string insercaoQuery = "INSERT INTO pessoas(nome, idade, peso) VALUES(@Nome, @Idade, @Peso)";
            con.Execute(insercaoQuery, pessoas);
            return Ok(new { mensagem = "Pessoa criada com sucesso pelo Swagger!" });
        }
    }

    // PUT: api/PessoaApi
[HttpPut]
public IActionResult UpdatePessoa(Pessoas pessoas)
{
    using (var con = new NpgsqlConnection(_connectionString))
    {
        // Query para atualizar os dados baseada no PessoaId
        string updateQuery = "UPDATE pessoas SET nome = @Nome, idade = @Idade, peso = @Peso WHERE pessoaid = @PessoaId";
        
        // O Execute retorna o número de linhas afetadas no banco
        int linhasAfetadas = con.Execute(updateQuery, pessoas);

        if (linhasAfetadas == 0)
        {
            return NotFound(new { mensagem = "Pessoa não encontrada para atualização." });
        }

        return Ok(new { mensagem = "Dados atualizados com sucesso pelo Swagger!" });
    }
}

// DELETE: api/PessoaApi/{id}
// Passamos o id direto na URL para deletar um registro específico
[HttpDelete("{id}")]
public IActionResult DeletePessoa(int id)
{
    using (var con = new NpgsqlConnection(_connectionString))
    {
        string deleteQuery = "DELETE FROM pessoas WHERE pessoaid = @id";
        int linhasAfetadas = con.Execute(deleteQuery, new { id });

        if (linhasAfetadas == 0)
        {
            return NotFound(new { mensagem = "Pessoa não encontrada para exclusão." });
        }

        return Ok(new { mensagem = "Pessoa deletada com sucesso pelo Swagger!" });
    }
}
}