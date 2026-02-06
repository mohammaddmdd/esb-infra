using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.ExecuteFormulaDepositSignature.Models.Requests
{
    public class OutputRequestModel
    {
        [JsonProperty("debtorSignatureInfoDtoList")]
        public List<DebtorSignatureInfoDto> DebtorSignatureInfoDtoList { get; set; } = [];

        public static byte[] Create(InputRequestModel inputRequestModel)
        {
            var outputRequestModel = new OutputRequestModel();

            inputRequestModel.DebtorSignatureInfoList.ForEach(item =>
            {
                outputRequestModel.DebtorSignatureInfoDtoList.Add(new DebtorSignatureInfoDto
                {
                    DepositNumber = item.DepositNumber,
                    Amount = item.Amount.ToSafeLong(),
                    SelectedSignatures = item.SelectedSignatures,
                    SelectedFormula = item.SelectedFormula
                });
            });

            return outputRequestModel.ToSafeJson().ConvertToBytes();
        }

        public class DebtorSignatureInfoDto
        {
            [JsonProperty("depositNumber")]
            public string DepositNumber { get; set; }

            [JsonProperty("amount")]
            public long Amount { get; set; }

            [JsonProperty("selectedSignatures")]
            public List<string> SelectedSignatures { get; set; }

            [JsonProperty("selectedFormula")]
            public string SelectedFormula { get; set; }
        }
    }
}
