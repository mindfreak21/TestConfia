using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Core.Models;

namespace Test.Infrastructure.Data
{
    public class ApplicationDBContext: DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
            :base(options)
        {  
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Categoria> Categorias { get; set; }

        public DbSet<NivelSeguridad> niveles { get; set; }

        public DbSet<Incidencia> incidencias { get; set; }


    }
}
