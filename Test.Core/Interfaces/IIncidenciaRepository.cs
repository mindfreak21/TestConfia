using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Models;

namespace Test.Core.Interfaces
{
    public interface IIncidenciaRepository
    {
        Task<IEnumerable<Incidencia>> GetAllCategoriasAsync();
        Task<Incidencia?> GetCategoriaByIdAsync(int incidencia);
        void CreateIncidencia(Incidencia incidencia);
        void UpdateIncidencia(Incidencia incidencia);
        void DeleteIncidencia(Incidencia incidencia);
    }
}
