namespace Mediator.Ex.Sayah.CustomerHasShebaId.Models.SubModels
{
    public class ResultData
    {
        public bool IsMatch { get; set; }

        public static ResultData Create(CustomerHasShebaIdResult response)
        {
            if(response is null) return null;

            return new ResultData
            {
                IsMatch = response.ReturnValue
            };
        }
    }
}
