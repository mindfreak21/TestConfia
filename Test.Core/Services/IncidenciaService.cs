using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Interfaces;
using Test.Core.Models;

namespace Test.Core.Services
{
    public class IncidenciaService
    {
        private readonly IUnitOfWork _unitOfWork;

        public IncidenciaService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;   
        }


        public async Task<Incidencia> CreateIncidencia(Incidencia incidencia)
        {
            _unitOfWork.Incidencia.CreateIncidencia(incidencia);

            await _unitOfWork.CompleteAsync();

            return incidencia;
        }

        public async Task<IEnumerable<Incidencia>> GetAllIncidencias()
        {
            return await _unitOfWork.Incidencia.GetAllCategoriasAsync();
        }

        public async Task<Incidencia?> GetIncidenciaById(int id)
        {
            return await _unitOfWork.Incidencia.GetCategoriaByIdAsync(id);
        }

        public async Task<Incidencia> UpdateIncidencia(Incidencia incidencia)
        {
            _unitOfWork.Incidencia.UpdateIncidencia(incidencia);

            await _unitOfWork.CompleteAsync();

            return incidencia;
        }

        public async Task DeleteIncidencia(Incidencia incidencia)
        {
            _unitOfWork.Incidencia.DeleteIncidencia(incidencia);

            await _unitOfWork.CompleteAsync();
        }
    }

}

