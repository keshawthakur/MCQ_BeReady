using Application.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Data.Services
{
    internal class RepositoryConfiguration : IRepositoryConfiguration
    {
        public string GetDBConnectionString()
        {
            throw new NotImplementedException();
        }
    }
}
