using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TakwinFC.Data.Enums;

namespace TakwinFC.Infrastructure.DomainEntities
{
    public class ResultCode
    {                                       
        public ResultCode(ResultCodeStatus code, string message)
        {
            Code = code;
            Message = message;
        }
        public ResultCodeStatus Code { get; set; }
        public string? Message { get; set; }
    }
}
