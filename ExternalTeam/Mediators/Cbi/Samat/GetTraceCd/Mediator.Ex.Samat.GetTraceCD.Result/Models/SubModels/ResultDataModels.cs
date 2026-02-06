namespace Mediator.Ex.Samat.GetTraceCD.Result.Models.SubModels
{
    public class ResultData
    {
        public string ReturnValue { get; set; }

        public static ResultData Create(string returnValue)
        {
            if (string.IsNullOrWhiteSpace(returnValue))
                return null;

            return new ResultData
            {
                ReturnValue = returnValue
            };
        }
    }
}
