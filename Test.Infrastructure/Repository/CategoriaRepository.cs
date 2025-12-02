using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Interfaces;
using Test.Core.Models;
using Test.Infrastructure.Data;

namespace Test.Infrastructure.Repository
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ApplicationDBContext _context;
        public CategoriaRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public void CreateCategoria(Categoria categoria)
        {
           _context.Categorias.Add(categoria);
        }

        public void DeleteCategoria(Categoria categoria)
        {
           _context.Categorias.Remove(categoria);
        }

        public async Task<IEnumerable<Categoria>> GetAllCategoriasAsync()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task<Categoria?> GetCategoriaByIdAsync(string categoria)
        {
            return await _context.Categorias.FindAsync(categoria);
        }

        public void UpdateCategoria(Categoria categoria)
        {
            _context.Entry(categoria).State = EntityState.Modified;
        }
    }
}
