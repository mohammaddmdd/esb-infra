namespace Mediator.Ex.SaftehV3Hovita.StateInquiry.Models.SubModels
{
    public class ResultData
    {
        public string State { get; set; }

        internal static ResultData Create(Response response)
        {
            if (response?.Info is null)
                return null;

            return new ResultData
            {
                State = !string.IsNullOrWhiteSpace(response.Info.State) ? response.Info.State : null
            };
        }
    }
}
