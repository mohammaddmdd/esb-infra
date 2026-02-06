using System.Collections.Generic;
using Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountFinalResult.Models.SubModels;

namespace Test.Unit.Mediators.Digital.Pod.CheckCommercialDeposit.BusinessAccount.BusinessAccountFinalResult.Models
{
    public class ResultTest
    {
        public bool ReturnValue { get; set; }

        public bool HasError { get; set; }

        public List<ErrorTest> Errors { get; set; } = new List<ErrorTest>();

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
