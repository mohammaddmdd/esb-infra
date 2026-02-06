using Mediator.Pichak.BatchBouncedStatusInquiry.Models;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.BatchBouncedStatusInquiry.Builders.ResponseModels
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
        }       

        private Response BuildValidModel()
        {
            return new Response
            {
                CustomerInfo = new List<ResponseCustomerInfo> {
                   {
                        new ResponseCustomerInfo
                        {
                            Bounced=new ResponseBounced{Sum=RandomGenerator.DecimalMaker.Get()},
                            Cleared=new ResponseCleared{Sum=RandomGenerator.DecimalMaker.Get()},
                            OnGoing=new ResponseOnGoing{Sum=RandomGenerator.DecimalMaker.Get()},
                            Customer=new ResponseCustomer
                            {
                                IdCode= RandomGenerator.StringMaker.GetNumeric(10),
                                IdType= RandomGenerator.IntegerMaker.Get(1,5)
                            }
                        }
                   }
               }
            };
        }
    }
}
