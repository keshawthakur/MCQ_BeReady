using Domain.Entity;
using Respository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Respository.Services
{
    public class SubjectRepository : ISubjectRepository
    {
        private readonly IDbConnectionFactory _dbConnectionFactory;

        public SubjectRepository(IDbConnectionFactory dbConnectionFactory)
        {
            _dbConnectionFactory = dbConnectionFactory;
        }

        public Task<int> AddUpdateAsync(Subject entity)
        {
            throw new NotImplementedException();
        }

        public Task<int> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<Subject>> GetAllAsync()
        {
           using var connection = _dbConnectionFactory.CreateDBConnection();  
            throw new NotImplementedException();
        }

        public Task<Subject> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
