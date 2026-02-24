using Application.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Data.Services
{
    public class RepositoryConfiguration : IRepositoryConfiguration
    {
        private readonly string _dbConnectionString;
        public RepositoryConfiguration(string dbConnectionString)
        {
            _dbConnectionString = dbConnectionString;
        }
        public string GetDBConnectionString()
        {
            return _dbConnectionString;
        }
    }
}
