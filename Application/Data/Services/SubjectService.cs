using Application.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Respository.Interfaces;

namespace Application.Data.Services
{
    public class SubjectService:ISubjectService
    {
        private readonly ISubjectRepository _subjectRepository;

        public SubjectService(ISubjectRepository subjectRepository)
        {
            this._subjectRepository = subjectRepository;
        }
        public async Task<string> GetAllSubject()
        {
            var data = await _subjectRepository.GetAllAsync();
            return "Success";
        }
    }
}
