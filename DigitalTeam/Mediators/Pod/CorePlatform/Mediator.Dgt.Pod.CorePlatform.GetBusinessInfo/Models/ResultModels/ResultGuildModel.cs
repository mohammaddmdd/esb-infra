using Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResultModels
{
    public class ResultGuild
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public static ResultGuild Create(ResponseGuild response)
        {
            if (response == null)
                return null;

            return new ResultGuild()
            {
                Id = response.Id,
                Code = response.Code,
                Name = response.Name
            };
        }


    }
}
