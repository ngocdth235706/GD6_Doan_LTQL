using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Doan_LTQL.Data
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    namespace Doan_LTQL.Data
    {
        public class QLBHDbContextFactory
            : IDesignTimeDbContextFactory<Doan_LTQLDbContext>
        {
            public Doan_LTQLDbContext CreateDbContext(string[] args)
            {
                var optionsBuilder = new DbContextOptionsBuilder<Doan_LTQLDbContext>();

                optionsBuilder.UseSqlServer(
                    "Server=.\\SQLEXPRESS;Database=Doan_LTQL;Trusted_Connection=True;TrustServerCertificate=True");

                return new Doan_LTQLDbContext(optionsBuilder.Options);
            }
        }
    }
}
