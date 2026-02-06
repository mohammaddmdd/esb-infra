using Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models.ResultModels
{
    public class ResultCountry
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public static ResultCountry Create(ResponseCountry data)
        {
            if (data == null)
            {
                return null;
            }

            return new ResultCountry 
            { 
                Id = data.Id,
                Name = data.Name,
                Code = data.Code
            };
        }
    }
}
