using ApiContatos10.Data;
using ApiContatos10.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;

namespace ApiContatos10.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContatoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContatoController(AppDbContext context)
        {
            _context = context;
        }

        // De onde veio a tipagem de retorno IActionResult? Vem do namespace Microsoft.AspNetCore.Mvc, mas porque não é ActionResult, sem o I?
        // R: IActionResult é uma interface que define um contrato para os resultados de ação em um controlador ASP.NET Core.
        //    Ela permite que diferentes tipos de resultados sejam retornados, como Ok, NotFound, BadRequest, etc.
        //    A diferença entre IActionResult e ActionResult é que IActionResult é uma interface, enquanto ActionResult é uma classe concreta que implementa essa interface.
        //    Usar IActionResult permite maior flexibilidade, pois você pode retornar qualquer tipo de resultado que implemente a interface,
        //    enquanto ActionResult é mais específico e limitado a tipos de resultados predefinidos.

        // De onde veio a tipagem de retorno Task<T>?
        // R: Vem do namespace System.Threading.Tasks e é usada para representar operações assíncronas que podem retornar um valor.

        // Por que usar async?
        // R: Usar async permite que o método seja executado de forma assíncrona, liberando o thread para outras operações enquanto aguarda a conclusão de tarefas demoradas, como operações de I/O.
        // Essa é a convenção?
        // R: Sim, é uma convenção comum em ASP.NET Core usar métodos assíncronos para operações que envolvem I/O, como acesso a banco de dados, para melhorar a escalabilidade e o desempenho da aplicação.

        [HttpGet]
        public async Task<IActionResult> GetTodos()
        {
            var contatos = await _context.Contatos.ToListAsync();
            return Ok(contatos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPorId(int id)
        {
            var contato = await _context.Contatos.FindAsync(id);
            if (contato == null) return NotFound(new { mensagem = "Contato não encontrado" });
            return Ok(contato);
        }

        [HttpPost]
        public async Task<IActionResult> Criar(Contato contato)
        {
            if (!EmailValido(contato.Email)) return BadRequest(new { mensagem = "Email inválido." });
            _context.Contatos.Add(contato);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetPorId), new { id = contato.Id }, contato);

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, Contato contato)
        {
            var contatoExistente = await _context.Contatos.FindAsync(id);
            if (contatoExistente == null) return NotFound(new { mensagem = "Contato não encontrado" });
            if (!EmailValido(contatoExistente.Email)) return BadRequest(new { mensagem = "Email inválido." });

            contatoExistente.Nome = contato.Nome;
            contatoExistente.Telefone = contato.Telefone;
            contatoExistente.Email = contato.Email;
            contatoExistente.Endereco = contato.Endereco;
            contatoExistente.Categoria = contato.Categoria;

            await _context.SaveChangesAsync();
            return Ok(contatoExistente);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleter(int id)
        {
            var contato = await _context.Contatos.FindAsync(id);

            if (contato == null) return NotFound(new { mensagem = "Contato não encontrado" });

            _context.Contatos.Remove(contato);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private bool EmailValido(string email)
        {
            try
            {
                var mail = new MailAddress(email);
                return true;
            }
            catch
            {
                return false;
            }

        }
    }
}
