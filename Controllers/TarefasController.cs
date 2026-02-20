using Microsoft.AspNetCore.Mvc;
using TarefasApi.Models;

namespace TarefasApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefasController : ControllerBase
    {
    
        private static List<Tarefa> tarefas = new List<Tarefa>
        {
            new Tarefa
            {
                Id = 1,
                Titulo = "Estudar C#",
                Descricao = "Aprender a criar API",
                StatusConclusao = false
            },
            new Tarefa
            {
                Id = 2,
                Titulo = "Fazer projeto",
                Descricao = "Criar API de tarefas",
                StatusConclusao = false
            }
        };

      [HttpGet]
      public ActionResult<List<Tarefa>> Get()
      {
        return Ok(tarefas);
      }

      [HttpPost]
      public ActionResult<Tarefa> Criar(Tarefa novaTarefa)
      {
        novaTarefa.Id = tarefas.Count + 1;

        tarefas.Add(novaTarefa);

        return CreatedAtAction(nameof(Get), new {id = novaTarefa.Id}, novaTarefa);
      }

      [HttpPut]

    }
}
