using Mediator.Shaparak.StatementInquiry.GetAccountInfoLight.Models.SubModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Shaparak.StatementInquiry.GetAccountInfoLight.Models
{
    public class Result
    {
        public List<object> turnovers { get; set; }

        public List<Error> errors { get; set; }

        public static Result Set(List<Error> errors)
        {
            return new Result
            {
                turnovers = null,
                errors = errors != null && errors.Any() ? errors : null
            };
        }
    }
}
