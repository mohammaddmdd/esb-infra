namespace Mediator.Ex.Sitaad.Sama.SearchPersonEffectiveStatus.Models.SubModels
{
    public class ResultData
    {
        public object ResultValue { get; set; }
       
        public static ResultData Set(object data)
        {
            if (data == null) return null;

            return new ResultData
            {
                ResultValue = data
            };
        }
    }
}
