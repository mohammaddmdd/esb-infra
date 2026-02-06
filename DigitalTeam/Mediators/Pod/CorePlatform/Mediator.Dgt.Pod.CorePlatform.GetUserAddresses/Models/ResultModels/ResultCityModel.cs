using Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetUserAddresses.Models.ResultModels
{
    public class ResultCity
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public static ResultCity Create(ResponseCity data)
        {
            if (data == null)
            {
                return null;
            }

            return new ResultCity 
            { 
                Id = data.Id,
                Name = data.Name
            };
        }
    }
}
