using System.Collections.Generic;
using Mediator.Shaparak.PayaStatementInquiry.End.Models.SubModels;

namespace Mediator.Shaparak.PayaStatementInquiry.End.Models
{
    public class Result
    {
        public List<Turnover> turnovers { get; set; }

        public List<Error> errors { get; set; }

        public static Result Set(List<Turnover> turnovers =null, List<Error> errors = null)
        {
            return new Result
            {
                turnovers = turnovers,
                errors = errors
            };
        }
    }    
}
