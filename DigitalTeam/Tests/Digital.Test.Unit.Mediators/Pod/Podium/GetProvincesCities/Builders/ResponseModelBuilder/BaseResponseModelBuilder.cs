using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.Podium.GetProvincesCities.Models.ResponseModels;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProvincesCities.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public Response ValidModel { get; }

        public Response ValidWithDuplicateCodeModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
            ValidWithDuplicateCodeModel = BuildValidWithDuplicateCodeModel();
        }

        private static Response BuildValidModel()
        {
            var response = new Response()
            {
                ErrorCode = "0",
                HasError = false,
                Result = new List<ResponseResult>
                {
                     new ResponseResult
                    {
                        Id = RandomGenerator.LongMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        StateId = RandomGenerator.LongMaker.Get(),
                        StateName = RandomGenerator.StringMaker.Get()
                    }
                },
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get()
            };

            return response;
        }

        private static Response BuildValidWithDuplicateCodeModel()
        {
            return new Response()
            {
                ErrorCode = "101",
                HasError = true,
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
