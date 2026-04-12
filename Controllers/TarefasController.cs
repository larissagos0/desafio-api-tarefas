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

    [HttpDelete("{id}")]
    public IActionResult Deletar(int id)
    {
      var tarefa = _context.Tarefas.FirstOrDefault(tarefa => tarefa.Id == id);

      if (tarefa == null)
      {
        return NotFound("Tarefa não encontrada");
      }

      _context.Tarefas.Remove(tarefa);
      _context.SaveChanges();

      return NoContent();
    }

    [HttpPut("{id}")]
    public IActionResult Atualizar(int id, Tarefa tarefaAtualizada)
    {
      var tarefa = _context.Tarefas.FirstOrDefault(tarefa => tarefa.Id == id);

      if (tarefa == null)
      {
        return NotFound("Tarefa não encontrada");
      }

      tarefa.Titulo = tarefaAtualizada.Titulo;
      tarefa.Descricao = tarefaAtualizada.Descricao;
      tarefa.StatusConclusao = tarefaAtualizada.StatusConclusao;

      _context.SaveChanges();

      return NoContent();
    }


  }
}
