using Mediator.Ex.Pod.GetEventsBasic.Models.ResponseModels;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.Notinou.GetEventsBasic.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private static Response BuildValidModel()
        {
            return new Response()
            {
                ErrorDescription = RandomGenerator.StringMaker.Get(),
                Status = RandomGenerator.LongMaker.Get(),
                TrackerId = RandomGenerator.StringMaker.Get(),
                ErrorCode = "0",
                HasError = false,
                TotalCount = RandomGenerator.LongMaker.Get(1, 1),
                Price = RandomGenerator.LongMaker.Get(0, 0),
                Content = new List<BasicEventResponse>()
                {
                    new BasicEventResponse
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        BusinessActivation = RandomGenerator.BoolMaker.Get(),
                        EventName = RandomGenerator.StringMaker.Get(),
                        InsertTimestamp = RandomGenerator.LongMaker.Get(),
                        UpdateTimestamp = RandomGenerator.LongMaker.Get()
                    }
                }
            };
        }
    }
}
