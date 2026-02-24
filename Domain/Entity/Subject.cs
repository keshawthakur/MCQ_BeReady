using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entity
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public string Class { get; set; }
        public string Language { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }


//    SubjectId int Primary Key Identity,
//--SubjectName nvarchar(50)  not null,
//--Class varchar(10) not null,
//--Language varchar(20) not null,
//--CreatedBy nvarchar(2) not null,
//--CreatedOn datetime2 not null,
//--UpdatedBy nvarchar(2) ,
//--UpdatedOn datetime2
}
