using Mediator.Ex.TopUpGeneral.Inquiry.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.TopUpGeneral.Inquiry.Shares;
using Newtonsoft.Json;

namespace Mediator.Ex.TopUpGeneral.Inquiry.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public int Company { get; set; }

        public EbtekarInputData Ebtekar { get; set; }

        public ParsianInputData TopupParsian { get; set; }

        public void Validate(List<int> validCompany)
        {
            var errorList = new List<ErrorItem>();

            if (validCompany is null || !validCompany.Any(x => x == Company))
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.InvalidOrganization, ParamName = nameof(Company), ParamPath = nameof(Company) });           
            else if (Ebtekar != null && Company != (int)CompanyName.Ebtekar)
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.NotMatchSendInformationAndSelectedOrganization, ParamName = nameof(Ebtekar), ParamPath = nameof(Ebtekar) });
            else if ((Ebtekar == null && Company == (int)CompanyName.Ebtekar))
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.RequiredValuesForSelectedOrganizationHaveNotBeenSent, ParamName = nameof(Ebtekar), ParamPath = nameof(Ebtekar) });
            else if(TopupParsian != null && Company != (int)CompanyName.TopupParsian)
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.NotMatchSendInformationAndSelectedOrganization, ParamName = nameof(TopupParsian), ParamPath = nameof(TopupParsian) });
            else if ((TopupParsian == null && Company == (int)CompanyName.TopupParsian))
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.RequiredValuesForSelectedOrganizationHaveNotBeenSent, ParamName = nameof(TopupParsian), ParamPath = nameof(TopupParsian) });

            if (errorList.Any())
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}
