using Mediator.In.Core.ShowDepositSignature.Models.Responses;

namespace Mediator.In.Core.ShowDepositSignature.Models
{
    public class ResultDataModel
    {
        public List<OutputResultData> Result { get; set; }

        public static ResultDataModel Create(SuccessResponseModel responseModel)
        {
            if (responseModel == null || responseModel.ResultData == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = responseModel.ResultData.Select(item => new OutputResultData
                {
                    Identifier = item.Identifier,
                    DepositNumber = item.DepositNumber,
                    Iban = item.Iban,
                    Amount = item.Amount,
                    DepositStates = item.DepositStateDTOs,
                    WithdrawDescription = item.WithdrawDescription,
                    CanChangeFormulaSignatureDate = item.CanChangeFormulaSignatureDate,
                    DefaultFormulaSignatureDate = item.DefaultFormulaSignatureDate,
                    DepositFormulaSignatureInfoList = item.DepositFormulaSignatureInfoList,
                    CustomerRelationWithOtherCustomersInfo = item.CustomerRelationWithOtherCustomersInfo,
                    DepositProvider = item.DepositProvider

                }).ToList()
            };
        }
    }

    public class OutputResultData
    {
        public string Identifier { get; set; }
        public string DepositNumber { get; set; }
        public string Iban { get; set; }
        public string Amount { get; set; }
        public DepositStateDTO[] DepositStates { get; set; }
        public string WithdrawDescription { get; set; }
        public bool CanChangeFormulaSignatureDate { get; set; }
        public string DefaultFormulaSignatureDate { get; set; }
        public DepositFormulaSignatureInfo[] DepositFormulaSignatureInfoList { get; set; }
        public CustomerRelationWithOtherCustomersInfo CustomerRelationWithOtherCustomersInfo { get; set; }
        public string DepositProvider { get; set; }
    }
}
