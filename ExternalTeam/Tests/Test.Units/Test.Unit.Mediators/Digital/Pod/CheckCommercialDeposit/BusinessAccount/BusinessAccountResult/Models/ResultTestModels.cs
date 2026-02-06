using System.Collections.Generic;
using Mediator.Ex.Dgt.BusinessAccount.Result.Models.SubModels;

namespace Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountResult.Models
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
