using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models;
using Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Builders.ResponseModelBuilder
{
    public class BaseResponseModelBuilder
    {
        public SuccessResponseTest ValidModel { get; }
        public UnSuccessResponseTest InValidModel { get; }        

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            InValidModel = BuildInValidModel();            
        }

        private SuccessResponseTest BuildValidModel()
        {
            return new SuccessResponseTest
            {
                Status = 0,
                Description =RandomGenerator.StringMaker.Get(),
                Result = new SuccessResponseResultTest
                { 
                    Trace = RandomGenerator.StringMaker.Get(8),
                    Tokens = new List<TokenInfoResponse>
                    { 
                        new TokenInfoResponse
                        { 
                            TokenRequestorId = RandomGenerator.StringMaker.Get(10),
                            TokenUniqueReference = RandomGenerator.StringMaker.Get(10),
                            Status = RandomGenerator.IntegerMaker.Get(2,4)
                        }                        
                    }
                }
            };
        }

        private UnSuccessResponseTest BuildInValidModel()
        {
            return new UnSuccessResponseTest
            {
               Status=400,
               Description = RandomGenerator.StringMaker.Get(),
               Result = new List<FailedResponseResultTest>
               { 
                    new FailedResponseResultTest
                    { 
                        Code = "CARD_NOT_FOUND",
                        Param = "iranianPaymentAccountReference",
                        Values = new List<object>
                        { 
                            new object [] 
                            {
                                RandomGenerator.StringMaker.Get() 
                            },
                            new object []
                            {
                                RandomGenerator.StringMaker.Get()
                            }
                        },
                        Description = RandomGenerator.StringMaker.Get()
                    }
               }
            };
        }        
    }
}
