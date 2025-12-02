using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Interfaces;
using Test.Infrastructure.Data;

namespace Test.Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDBContext _context;
        private IUserRepository? _userRepository;
        private ICategoriaRepository? _categoriaRepository;
        private INivelSeguridadRepository? _nivelSeguridad;
        private IIncidenciaRepository? _incidenciaRepository;

        public UnitOfWork(ApplicationDBContext context)
        {
            _context = context;
        }

        public IUserRepository Users
        {
            get
            {
                // Si el repositorio no ha sido creado, lo crea.
                if (_userRepository == null)
                {
                    _userRepository = new UserRepository(_context);
                }
                return _userRepository;
            }
        }

        public ICategoriaRepository Categorias
        {
            get
            {
                if (_categoriaRepository == null)
                {
                    _categoriaRepository = new CategoriaRepository(_context);
                }

                return _categoriaRepository;
            }
        }

        public INivelSeguridadRepository Niveles
        {
            get
            {
                if (_nivelSeguridad == null)
                {
                    _nivelSeguridad = new NivelSeguridadRepository(_context);
                }
                return _nivelSeguridad;
            }
        }

        public IIncidenciaRepository Incidencia
        {
            get
            {
                if (_incidenciaRepository == null)
                {
                    _incidenciaRepository = new IncidenciaRepository(_context);
                }

                return _incidenciaRepository;
            }
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
