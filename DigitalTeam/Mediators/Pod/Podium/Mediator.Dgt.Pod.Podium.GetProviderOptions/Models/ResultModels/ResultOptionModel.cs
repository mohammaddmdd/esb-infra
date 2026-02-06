using Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResultModels
{
    public class ResultOption
    {
        public long? OptionId { get; set; }

        public string Title { get; set; }

        public long? From { get; set; }

        public long? To { get; set; }

        public static ResultOption Create(ResponseOption data)
        {
            if (data == null)
                return null;

            return new ResultOption()
            {
                Title = data.Title,
                OptionId = data.OptionId,
                From = data.From,
                To = data.To
            };
        }
    }
}
