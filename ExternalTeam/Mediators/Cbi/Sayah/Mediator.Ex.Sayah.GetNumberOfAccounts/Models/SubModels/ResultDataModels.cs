namespace Mediator.Ex.Sayah.GetNumberOfAccounts.Models.SubModels
{
    public class ResultData
    {
        public ReturnValueResult ReturnValue { get; set; }

        public static ResultData Create(GetNumberOfAccountsResult response)
        {
            if(response is null) return null;

            return new ResultData
            {
                ReturnValue = ReturnValueResult.Create(response.ReturnValue)
            };
        }
    }
}
