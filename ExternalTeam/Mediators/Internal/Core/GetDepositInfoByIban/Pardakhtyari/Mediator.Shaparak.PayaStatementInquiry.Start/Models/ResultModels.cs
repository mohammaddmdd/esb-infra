using System.Linq;
using System.Collections.Generic;
using Mediator.Shaparak.PayaStatementInquiry.Start.Models.SubModels;

namespace Mediator.Shaparak.PayaStatementInquiry.Start.Models
{    
    public class Result
    {
        public List<Turnover> turnovers { get; set; }

        public List<Error> errors { get; set; }

        public static Result Set(List<Error> errors)
        {
            return new Result
            {
                turnovers =  null,
                errors = errors != null && errors.Any() ? errors : null
            };
        }
    }
}
