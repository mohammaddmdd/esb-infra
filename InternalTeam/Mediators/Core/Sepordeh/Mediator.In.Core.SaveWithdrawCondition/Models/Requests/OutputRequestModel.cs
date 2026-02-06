using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.SaveWithdrawCondition.Models.Requests
{
    public class OutputRequestModel
    {
        [JsonProperty("id")]
        public long Id { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("signatureFormula")]
        public string SignatureFormula { get; set; }

        [JsonProperty("startDate")]
        public string StartDate { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("signatures")]
        public Dictionary<string, string> Signatures { get; set; }

        [JsonProperty("formulaSignatureExtraInfos")]
        public List<FormulaSignatureExtraInfoModel> FormulaSignatureExtraInfos { get; set; }

        public static byte[] Create(InputRequestModel inputRequestModel)
        {
            var outputRequestModel = new OutputRequestModel
            {
                Id = inputRequestModel.Id.ToSafeLong(),
                Description = inputRequestModel.Description,
                SignatureFormula = inputRequestModel.SignatureFormula,
                StartDate = inputRequestModel.StartDate,
                DepositNumber = inputRequestModel.DepositNumber,
                Signatures = inputRequestModel.Signatures
            };

            if (inputRequestModel.FormulaSignatureExtraInfos != null)
            {
                outputRequestModel.FormulaSignatureExtraInfos = new List<FormulaSignatureExtraInfoModel>();

                inputRequestModel.FormulaSignatureExtraInfos.ForEach(item =>
                {
                    outputRequestModel.FormulaSignatureExtraInfos.Add(new FormulaSignatureExtraInfoModel
                    {
                        Description = item.Description,
                        SignatureFormula = item.SignatureFormula,
                        AmountFrom = item.AmountFrom.ToSafeLong(),
                        AmountTo = item.AmountTo.ToSafeLong(),
                        Signatures = item.Signatures
                    });
                });
            }

            return outputRequestModel.ToSafeJson().ConvertToBytes();
        }
    }

    public class FormulaSignatureExtraInfoModel
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("signatureFormula")]
        public string SignatureFormula { get; set; }

        [JsonProperty("amountFrom")]
        public long AmountFrom { get; set; }

        [JsonProperty("amountTo")]
        public long AmountTo { get; set; }

        [JsonProperty("signatures")]
        public Dictionary<string, string> Signatures { get; set; }
    }
}
