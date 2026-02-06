using System.Collections.Generic;
using Mediator.Ex.Dgt.BusinessAccount.FinalResult.Models.SubModels;

namespace Mediator.Ex.Dgt.BusinessAccount.FinalResult.Models
{
    public class Result
    {
        public bool ReturnValue { get; set; }

        public bool HasError { get; set; }

        public List<Error> Errors { get; set; } = new List<Error>();

        internal static Result Set(bool resturnValue, bool hasError)
        {
            return new Result()
            {
                ReturnValue = resturnValue,
                HasError = hasError,
            };
        }
    }
}
