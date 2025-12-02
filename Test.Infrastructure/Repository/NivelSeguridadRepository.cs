using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Interfaces;
using Test.Core.Models;
using Test.Infrastructure.Data;

namespace Test.Infrastructure.Repository
{
    public class NivelSeguridadRepository : INivelSeguridadRepository
    {
        private readonly ApplicationDBContext _context;

        public NivelSeguridadRepository(ApplicationDBContext context)
        {
           _context = context; 
        }
        public void CreateNivel(NivelSeguridad nivelSeguridad)
        {
            _context.niveles.Add(nivelSeguridad);
        }

        public void DeleteNivel(NivelSeguridad nivelSeguridad)
        {
            _context.niveles.Remove(nivelSeguridad);
        }

        public async Task<IEnumerable<NivelSeguridad>> GetAllNivelesAsync()
        {
            return await _context.niveles.ToListAsync();
        }

        public async Task<NivelSeguridad?> GetNivelByIdAsync(string nivel)
        {
           return await _context.niveles.FindAsync(nivel); 
        }

        public void UpdateNivel(NivelSeguridad nivelSeguridad)
        {
            _context.Entry(nivelSeguridad).State = EntityState.Modified;
        }
    }
}
