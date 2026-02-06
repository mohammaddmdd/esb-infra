namespace Mediator.In.Core.LoadAccountPerBranch.Models
{
    public class ResultDataModel
    {
        public string AccountNumber { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null
                || responseModel?.AccountNumberDTO == null && responseModel?.AccountNumberDTO?.AccountNumber == null)
                return null;

            return new ResultDataModel
            {
                AccountNumber = responseModel.AccountNumberDTO.AccountNumber,
            };
        }
    }
}


