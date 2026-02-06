using Mediator.Pichak.TransfersChain.Models;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.TransfersChain.Builders.ResponseModels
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
                Chain = new List<ResponseChain> { 
                    new ResponseChain { 
                        Customers = new List<ResponseCustomer> { 
                            new ResponseCustomer { 
                                IdCode=RandomGenerator.StringMaker.GetNumeric(1),
                                IdType=RandomGenerator.IntegerMaker.Get(1,10),
                                Name=RandomGenerator.StringMaker.Get(),
                                ShahabId=RandomGenerator.StringMaker.GetNumeric(10)
                            }
                        } 
                    } 
                }
            };
        }
    }
}
