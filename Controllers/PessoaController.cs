using System.Data; // Para o IDbConnection
using Microsoft.AspNetCore.Mvc;
using sirproject.Models;
using Dapper; // Não esqueça desse!
using Npgsql; // E desse!

namespace sirproject.Controllers;

public class PessoaController : Controller
{
    private readonly string _connectionString;

    // O .NET injeta a configuração aqui automaticamente
    public PessoaController(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public IActionResult Index()
{
    using (var con = new NpgsqlConnection(_connectionString))
    {
        var lista = con.Query<Pessoas>("SELECT * FROM pessoas").ToList();
        return View(lista);
    }
}

    // --- EDITAR (GET): Abre a tela com os dados preenchidos ---
[HttpGet]
public IActionResult Edit(int id)
{
    using (var con = new NpgsqlConnection(_connectionString))
    {
        var pessoa = con.QueryFirstOrDefault<Pessoas>("SELECT * FROM pessoas WHERE pessoaid = @id", new { id });
        if (pessoa == null) return NotFound();
        return View(pessoa);
    }
}

// --- EDITAR (POST): Salva as alterações ---
[HttpPost]
public IActionResult Edit(Pessoas pessoas)
{
    if (ModelState.IsValid)
    {
        using (var con = new NpgsqlConnection(_connectionString))
        {
            string updateQuery = "UPDATE pessoas SET nome = @Nome, idade = @Idade, peso = @Peso WHERE pessoaid = @PessoaId";
            con.Execute(updateQuery, pessoas);
            return RedirectToAction(nameof(Index));
        }
    }
    return View(pessoas);
}

// --- DELETAR: Remove do banco ---
[HttpPost]
public IActionResult Delete(int id)
{
    using (var con = new NpgsqlConnection(_connectionString))
    {
        con.Execute("DELETE FROM pessoas WHERE pessoaid = @id", new { id });
        return RedirectToAction(nameof(Index));
    }
}

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Pessoas pessoas)
    {
        // C# diferencia maiúsculas de minúsculas: IsValid (com V maiúsculo)
        if (ModelState.IsValid)
        {
            // Usar o "using" aqui garante que a conexão feche sozinha, mesmo se der erro
            using (var con = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    // No banco de dados, verifique se os nomes das colunas batem com o @
                    string insercaoQuery = "INSERT INTO \"pessoas\"(nome, idade, peso) VALUES(@Nome, @Idade, @Peso)";
                    
                    con.Execute(insercaoQuery, pessoas);
                    
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // No futuro, aqui você pode logar o erro
                    throw ex; 
                }
            }
        }
        return View(pessoas);
    }
}