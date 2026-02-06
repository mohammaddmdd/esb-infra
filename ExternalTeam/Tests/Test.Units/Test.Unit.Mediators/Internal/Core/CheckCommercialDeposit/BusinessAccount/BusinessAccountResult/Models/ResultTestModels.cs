using Mediator.Ex.In.BusinessAccount.Result.Models.SubModels;
using System.Collections.Generic;

namespace Mediator.Ex.In.BusinessAccount.Result.Models
{
    public class ResultTest
    {
        public bool ReturnValue { get; set; }
        public bool HasError { get; set; }
        public List<Error> Errors { get; set; } = new List<Error>();

        internal static ResultTest Set(bool resturnValue, bool hasError)
        {
            return new ResultTest()
            {
                ReturnValue = resturnValue,
                HasError = hasError,
            };
        }
    }
}
