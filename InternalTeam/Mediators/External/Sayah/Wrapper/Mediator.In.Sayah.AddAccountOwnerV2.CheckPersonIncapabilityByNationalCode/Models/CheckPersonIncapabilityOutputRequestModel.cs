using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Sayah.AddAccountOwnerV2.CheckPersonIncapabilityByNationalCode.Models
{
    public static class CheckPersonIncapabilityOutputRequestModel
    {
        public static CheckPersonIncapabilityInputRquestModel CreateCheckPersonIncapabilityRequestModel(InputRequestModel inputRequestModel)
        {
            var nationalCode = !string.IsNullOrEmpty(inputRequestModel.Customer.NationalCd) ? inputRequestModel.Customer.NationalCd : inputRequestModel.Customer.LegalId;

            return new CheckPersonIncapabilityInputRquestModel()
            {
                NationalCode = nationalCode
            };
        }
    }
}
