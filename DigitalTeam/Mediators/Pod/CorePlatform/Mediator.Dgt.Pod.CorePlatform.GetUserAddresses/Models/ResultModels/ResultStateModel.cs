using Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models.ResultModels
{
    public class ResultState
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public static ResultState Create(ResponseState data)
        {
            if (data == null)
            {
                return null;
            }

            return new ResultState 
            { 
                Id = data.Id,
                Name = data.Name
            };
        }
    }
}
