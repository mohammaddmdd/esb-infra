using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.TopUpGeneral.Confirmation.Shares;
using Mediator.Ex.TopUpGeneral.Confirmation.Models.SubModels;

namespace Mediator.Ex.TopUpGeneral.Confirmation.Models
{
    public class InputRequest
    {
        /// <summary>
        /// نام شرکت ارائه دهنده خدمت	
        /// </summary>         
        [JsonProperty(Required = Required.Always)]
        public int Company { get; set; }

        public EbtekarDataInput Ebtekar { get; set; }

        public void Validate(List<int> validCompany)
        {
            var errorList = new List<ErrorItem>();

            if (validCompany is null || !validCompany.Any(x => x == Company))
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.TheVerificationServiceIsNotAvailableForTheSelectedOrganization, ParamName = nameof(Company), ParamPath = nameof(Company) });
            else if (Ebtekar != null && Company != (int)CompanyType.Ebtekar)
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.NotMatchSendInformationAndSelectedOrganization, ParamName = nameof(Ebtekar), ParamPath = nameof(Ebtekar) });
            else if((Ebtekar == null && Company == (int)CompanyType.Ebtekar))
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.RequiredValuesForSelectedOrganizationHaveNotBeenSent, ParamName = nameof(Ebtekar), ParamPath = nameof(Ebtekar) });

            if (errorList.Any())
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}
