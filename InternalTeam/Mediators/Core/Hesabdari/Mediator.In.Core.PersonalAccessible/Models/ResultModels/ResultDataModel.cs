using Mediator.In.Core.PersonalAccessible.Models.ResponseModels;

namespace Mediator.In.Core.PersonalAccessible.Models.ResultModels
{
    public class ResultData
    {
        public string SequenceCode { get; set; }

        public string Name { get; set; }

        public string Subsystem { get; set; }

        public static ResultData Create(ResponseSharedSystemOperation data)
        {
            if (data == null)
                return null;

            return new ResultData()
            {
                SequenceCode = data.SequenceCode,
                Name = data.Name,
                Subsystem = data.Subsystem
            };
        }
    }
}
