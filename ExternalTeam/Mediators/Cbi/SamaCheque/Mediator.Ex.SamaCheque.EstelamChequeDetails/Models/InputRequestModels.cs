using Mediator.Ex.SamaCheque.EstelamChequeDetails.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.SamaCheque.EstelamChequeDetails.Models
{
    public class InputRequest
    {
        [Description("نوع متقاضي")]
        public string CustomerType { get; set; }

        [Description("کد ملی")]
        public string IdentificationNumber { get; set; }

        public async Task Validate(IRequestManager requestManager, List<string> validCustomerType, List<string> customerTypeMapping)
        {
            if (CustomerType is null || IdentificationNumber is null)
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters);

            if (string.IsNullOrWhiteSpace(CustomerType) || !(int.TryParse(CustomerType, out int res)))
                throw new MediatorException("InvalidCustomerType", (int)RsCodeType.UnknownError, new List<ErrorItem> { new ErrorItem { Code = (int)RsCodeType.WrongInputParameters } });

            if (string.IsNullOrWhiteSpace(validCustomerType.Where(x => x == CustomerType).FirstOrDefault()))
            {
                var message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, "10");
                throw new MediatorException("InvalidCustomerType", (int)RsCodeType.UnknownError, new List<ErrorItem> { new ErrorItem { Code = 10, Desc = message.FaMessage, ParamName = nameof(CustomerType), ParamPath = nameof(CustomerType) } }, new object[] { "AddEndpoint", true });

            }

            var customerTypeData = customerTypeMapping.Where(x => x.SplitString(":")[0] == CustomerType).FirstOrDefault().SplitString(":");

            if (CustomerType == customerTypeData[0] && (string.IsNullOrWhiteSpace(IdentificationNumber) || IdentificationNumber.Length != customerTypeData[1].ToSafeInt() || !long.TryParse(IdentificationNumber, out _)))
            {
                var message = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, customerTypeData[2]);
                throw new MediatorException("InvalidInputRequest", customerTypeData[3].ToSafeInt(), new List<ErrorItem> { new ErrorItem { Code = customerTypeData[2].ToSafeInt(), Desc = message.FaMessage } }, new object[] { "AddEndpoint", true });
            }
        }
    }
}
