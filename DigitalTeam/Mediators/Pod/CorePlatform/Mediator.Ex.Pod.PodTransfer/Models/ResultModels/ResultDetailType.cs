using Mediator.Ex.Pod.PodTransfer.Models.ResponseModels;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResultModels
{
    public class ResultDetailType
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        internal static ResultDetailType Create(ResponseDetailType data)
        {
            if (data == null) return null;

            return new ResultDetailType()
            {
                Id = data.Id,
                Code = data.Code,
                Name = data.Name,
            };
        }
    }
}
