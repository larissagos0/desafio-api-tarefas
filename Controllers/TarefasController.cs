using Microsoft.AspNetCore.Mvc;
using TarefasApi.Models;
using TarefasApi.Data;

namespace TarefasApi.Controllers
{
  [ApiController]
  [Route("api/[controller]")]
  public class TarefasController : ControllerBase
  {

    private readonly AppDbContext _context;

    public TarefasController(AppDbContext context)
    {
      _context = context;
    }

    [HttpGet]
    public ActionResult<List<Tarefa>> Get()
    {
      return Ok(_context.Tarefas.ToList());
    }

    [HttpPost]
    public ActionResult<Tarefa> Criar(Tarefa novaTarefa)
    {

      _context.Tarefas.Add(novaTarefa);
      _context.SaveChanges();

      return CreatedAtAction(nameof(Get), new { id = novaTarefa.Id }, novaTarefa);
    }

  }
}
