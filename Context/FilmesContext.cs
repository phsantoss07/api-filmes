using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EAD_API.Models;
using Microsoft.EntityFrameworkCore;

namespace EAD_API.Context
{
    public class FilmesContext : DbContext
    {
        public FilmesContext(DbContextOptions<FilmesContext> options) : base(options) { }

        public DbSet<Filme> Filmes { get; set; }
    }
}