using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Interfaces;
using Test.Core.Models;

namespace Test.Core.Services
{
    public class CategoriaService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoriaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Categoria> CreateCategoria(Categoria categoria)
        {
            _unitOfWork.Categorias.CreateCategoria(categoria);

            await _unitOfWork.CompleteAsync();

            return categoria;
        }

    }
}
