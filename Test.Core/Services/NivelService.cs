using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Interfaces;
using Test.Core.Models;

namespace Test.Core.Services
{
    public class NivelService
    {
        private readonly IUnitOfWork _unitOfWork;

        public NivelService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<NivelSeguridad> CreateNivel(NivelSeguridad nivelSeguridad)
        {
            _unitOfWork.Niveles.CreateNivel(nivelSeguridad);

           await _unitOfWork.CompleteAsync();

            return nivelSeguridad;
        }
    }
}
