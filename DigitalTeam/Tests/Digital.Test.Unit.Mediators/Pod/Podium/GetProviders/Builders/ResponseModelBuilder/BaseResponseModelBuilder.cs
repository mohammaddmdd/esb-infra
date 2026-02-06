using Digital.Test.Unit.Shared.Generators;
using Mediator.Dgt.Pod.Podium.GetProviders.Models.ResponseModels;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GetProviders.Builders.ResponseModelBuilder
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
                Result =new ResponseResult
                {
                    Result= "{\"quotes\":[{\"provider_name\":\"شرکت پست\",\"provider_code\":\"post\",\"provider_logo\":\"https://portal.podro.com/logos/postLogo.png\",\"price\":134860,\"sale_price\":null,\"discount_value\":null,\"from_hours\":24,\"to_hours\":72,\"service_type\":\"regular\",\"service_type_label\":\"عادی\"}]}",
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
