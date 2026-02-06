namespace Mediator.Ex.Sayah.CustomerHasCommonShebaId.Models.SubModels
{
    public class ResultData
    {
        public bool ReturnValue { get; set; }

        public static ResultData Create(CustomerHasCommonShebaIdResult response)
        {
            if(response is null) return null;

            return new ResultData
            {
                ReturnValue = response.ReturnValue
            };
        }
    }
}
