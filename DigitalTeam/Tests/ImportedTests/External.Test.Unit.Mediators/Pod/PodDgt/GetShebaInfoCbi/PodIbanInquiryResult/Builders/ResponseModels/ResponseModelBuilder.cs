using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Cbi.PodIbanInquiry.Result.Models;

namespace Test.Unit.Mediators.Pod.PodDgt.GetShebaInfoCbi.PodIbanInquiryResult.Builders.ResponseModels
{
    public class ResponseModelBuilder
    {
        public PodResponse SuccessModel { get; }
        public PodResponse FailedModel { get; }

        public ResponseModelBuilder()
        {
            SuccessModel = BuildSuccessModel();
            FailedModel = BuildFailedModel();
        }

        private PodResponse BuildSuccessModel()
        {
            return new PodResponse
            {
                IsSuccess = true,
                Message = RandomGenerator.StringMaker.Get(),
                RsCode = 1,
                ResultData = new PodResultData()
                {
                    Count = RandomGenerator.IntegerMaker.Get(),
                    Ott = RandomGenerator.StringMaker.Get(),
                    ReferenceNumber = RandomGenerator.StringMaker.Get(),
                    Result = new PodResultShebaInfo()
                    {
                        AccountComment = RandomGenerator.StringMaker.Get(),
                        AccountName = RandomGenerator.StringMaker.Get(),
                        AccountNumber = RandomGenerator.StringMaker.Get(),
                        AccountOwners = new List<PodResultAccountOwner>()
                                    {
                                        new PodResultAccountOwner()
                                        {
                                             FirstName = RandomGenerator.StringMaker.Get(),
                                             LastName = RandomGenerator.StringMaker.Get()
                                        },
                                        new PodResultAccountOwner()
                                        {
                                             FirstName = RandomGenerator.StringMaker.Get(),
                                             LastName = RandomGenerator.StringMaker.Get()
                                        },
                                    },
                        AccountStatus = RandomGenerator.StringMaker.Get(),
                        AccountStatusCode = RandomGenerator.StringMaker.Get(),
                        PaymentCode = RandomGenerator.StringMaker.Get(),
                        PaymentCodeValid = RandomGenerator.StringMaker.Get(),
                        ReferenceNumber = RandomGenerator.StringMaker.Get(),
                        RequestedIban = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }

        private PodResponse BuildFailedModel()
        {
            return new PodResponse
            {
                IsSuccess = false,
                Message = RandomGenerator.StringMaker.Get(),
                ResultData = new PodResultData()
                {
                    Count = RandomGenerator.IntegerMaker.Get(),
                    Ott = RandomGenerator.StringMaker.Get(),
                    ReferenceNumber = RandomGenerator.StringMaker.Get(),
                }
            };
        }
    }
}
