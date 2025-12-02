using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Interfaces;
using Test.Core.Models;
using Test.Infrastructure.Data;

namespace Test.Infrastructure.Repository
{
    public class IncidenciaRepository : IIncidenciaRepository
    {
        private readonly ApplicationDBContext _context;

        public IncidenciaRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public void CreateIncidencia(Incidencia incidencia)
        {
           _context.incidencias.Add(incidencia);
        }

        public void DeleteIncidencia(Incidencia incidencia)
        {
            _context.incidencias.Remove(incidencia);
        }

        public async Task<IEnumerable<Incidencia>> GetAllCategoriasAsync()
        {
            return await _context.incidencias.ToListAsync();
        }

        public async Task<Incidencia?> GetCategoriaByIdAsync(int incidencia)
        {
            return await _context.incidencias.FindAsync(incidencia);
        }

        public void UpdateIncidencia(Incidencia incidencia)
        {
            _context.Entry(incidencia).State = EntityState.Modified;
        }
    }
}
