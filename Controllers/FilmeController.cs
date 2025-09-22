using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EAD_API.Context;
using EAD_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EAD_API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class FilmesController : ControllerBase
    {
        private readonly FilmesContext _context;

        public FilmesController(FilmesContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> ObterFilmes()
        {
            var filmes = await _context.Filmes.ToListAsync();
            return Ok(filmes);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterFilmePorId(int id)
        {
            var filme = await _context.Filmes.FindAsync(id);
            if (filme == null) return NotFound("Filme não encontrado.");
            return Ok(filme);
        }

        [HttpGet("buscar")]
        public async Task<IActionResult> BuscarPorGenero([FromQuery] string genero)
        {
            var resultados = await _context.Filmes
                .Where(f => f.Genero.Equals(genero, StringComparison.OrdinalIgnoreCase))
                .ToListAsync();
            return Ok(resultados);
        }

        [HttpPost]
        public async Task<IActionResult> AdicionarFilme([FromBody] Filme novoFilme)
        {
            _context.Filmes.Add(novoFilme);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(ObterFilmePorId), new { id = novoFilme.Id }, novoFilme);
        }
    }
}