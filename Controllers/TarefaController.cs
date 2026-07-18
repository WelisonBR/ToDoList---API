using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoList.Data;
using ToDoList.DTOs;
using ToDoList.Models;

namespace ToDoList.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TarefaController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TarefaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetTarefas()
        {
            var tarefas = await _context.Tarefas.ToListAsync();

            var response = tarefas.Select(t => new TarefaResponseDto
            {
                Id = t.Id,
                Nome = t.Nome,
                Feito = t.Feito
            });

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTarefasById(int id)
        {
            if (id <= 0)
                return BadRequest("Id inválido.");

            var tarefa = await _context.Tarefas.FindAsync(id);

            if (tarefa == null)
                return NotFound();

            var response = new TarefaResponseDto
            {
                Id = tarefa.Id,
                Nome = tarefa.Nome,
                Feito = tarefa.Feito
            };

            return Ok(response);

        }


        [HttpPost]
        public async Task<IActionResult> CreateTarefas([FromBody] TarefaRequestDto request)
        {
            // Se algum modelo não for validado, retorna 400 com deatlhes do erro
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var tarefa = new Tarefa
            {
                Nome = request.Nome,
                Feito = request.Feito
            };

            _context.Tarefas.Add(tarefa);
            await _context.SaveChangesAsync();

            var response = new TarefaResponseDto
            {
                Id = tarefa.Id,
                Nome = tarefa.Nome,
                Feito = tarefa.Feito
            };

            // Retorna 201 Created com a localização da nova tarefa criada, inclui no header a URl para acessar a tarefa criada
            // https://localhost:7202/api/tarefa/1
            return CreatedAtAction(nameof(GetTarefasById), new { id = response.Id }, response);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTarefa(int id, [FromBody] TarefaRequestDto request)
        {
            if (id <= 0)
                return BadRequest("Id inválido.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Verifica se a tarefa existe no banco de dados
            var existingTarefa = await _context.Tarefas.FindAsync(id);

            // Se existir, atualiza os campos da tarefa existente com os valores do request
            if (existingTarefa != null)
            {
                existingTarefa.Nome = request.Nome;
                existingTarefa.Feito = request.Feito;

                // Salva no banco de dados
                await _context.SaveChangesAsync();

                // Atualiza os campos da tarefa existente com os valores do request
                var response = new TarefaResponseDto
                {
                    Id = existingTarefa.Id,
                    Nome = existingTarefa.Nome,
                    Feito = existingTarefa.Feito
                };

                // Retorna 200 OK com a tarefa atualizada
                return Ok(response);
            }
            else
                return NotFound();

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTarefa(int id)
        {
            if (id <= 0)
                return BadRequest("Id inválido.");  

            var existingTarefa = await _context.Tarefas.FindAsync(id);
            if (existingTarefa != null)
            {
                _context.Tarefas.Remove(existingTarefa);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            else
                return NotFound();
        }
    }
}
