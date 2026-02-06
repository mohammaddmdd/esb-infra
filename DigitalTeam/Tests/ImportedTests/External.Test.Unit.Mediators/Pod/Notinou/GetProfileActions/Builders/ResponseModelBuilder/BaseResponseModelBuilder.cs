using Mediator.Dgt.PodNotinou.GetProfileActions.Models;
using Mediator.Dgt.PodNotinou.GetProfileActions.Models.ResponseModels;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.Notinou.GetProfileActions.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildSuccessModel();
        }

        private static Response BuildSuccessModel()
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
                Content = new List<ActionTypeItemResponse>()
                {
                    new ActionTypeItemResponse ()
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        InsertTimestamp = RandomGenerator.LongMaker.Get(),
                        UpdateTimestamp = RandomGenerator.LongMaker.Get(),
                        ActionType = RandomGenerator.StringMaker.Get(),
                        PersianType = RandomGenerator.StringMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get()
                    }
                }
            };
        }
    }
}
