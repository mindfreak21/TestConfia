using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Core.Interfaces
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        ICategoriaRepository Categorias { get; }
        INivelSeguridadRepository Niveles { get; }

        IIncidenciaRepository   Incidencia {  get; }
        Task<int> CompleteAsync();
    }
}
