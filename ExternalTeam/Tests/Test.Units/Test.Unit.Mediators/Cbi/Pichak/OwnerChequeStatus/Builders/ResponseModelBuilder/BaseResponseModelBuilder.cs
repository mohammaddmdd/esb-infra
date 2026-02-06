using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Pichak.OwnerChequeStatus.Models.ResponseModels;

namespace Test.Unit.Mediators.Cbi.Pichak.OwnerChequeStatus.Builders.ResponseModelBuilder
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
                OwnersInfo = new List<ResponseOwnersInfo>
                {
                    new ResponseOwnersInfo
                    {
                        Bounced = RandomGenerator.LongMaker.Get(0,16),
                        Cleared = RandomGenerator.LongMaker.Get(0,16),
                        IdCode = RandomGenerator.StringMaker.Get(),
                        IdType = RandomGenerator.IntegerMaker.Get()
                    }
                },
                OnGoing = RandomGenerator.LongMaker.Get(0, 16),
            };
        }
    }
}
