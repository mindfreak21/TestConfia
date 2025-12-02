using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Models;

namespace Test.Core.Interfaces
{
    public interface INivelSeguridadRepository
    {
        Task<IEnumerable<NivelSeguridad>> GetAllNivelesAsync();
        Task<NivelSeguridad?> GetNivelByIdAsync(string nivel);
        void CreateNivel(NivelSeguridad nivelSeguridad);
        void UpdateNivel(NivelSeguridad nivelSeguridad);
        void DeleteNivel(NivelSeguridad nivelSeguridad);
    }
}
