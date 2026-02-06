using System.Linq;
using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Ex.TopUpGeneral.Purchase.Shares;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.TopUpGeneral.Purchase.Models.SubModels;

namespace Mediator.Ex.TopUpGeneral.Purchase.Models
{
    public class InputRequest
    {
        /// <summary>
        /// نام شرکت ارائه دهنده خدمت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int Company { get; set; }

        /// <summary>
        /// نوع عملیات
        /// </summary>
        public int? Action { get; set; }

        /// <summary>
        /// شناسه یکتا تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string TransactionId { get; set; }

        /// <summary>
        /// شماره تلفن همراه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string MobileNumber { get; set; }

        /// <summary>
        /// مبلغ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        /// <summary>
        /// شناسه یکتا تراکنش شارژ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string ReferenceId { get; set; }

        /// <summary>
        /// نوع اپراتور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string ProductId { get; set; }

        /// <summary>
        /// کدملی
        /// </summary>        
        public string NationalCode { get; set; }

        public EbtekarDataInput Ebtekar { get; set; }

        public ParsianDataInput ParsianTopup { get; set; }

        public void Validate(List<int> validCompany)
        {
            var errorList = new List<ErrorItem>();

            if (validCompany is null || !validCompany.Any(x => x == Company))
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.InvalidOrganization, ParamName = nameof(Company), ParamPath = nameof(Company) });           
            else if (Ebtekar != null && Company != (int)CompanyType.Ebtekar)
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.NotMatchSendInformationAndSelectedOrganization, ParamName = nameof(Ebtekar), ParamPath = nameof(Ebtekar) });
            else if ((Ebtekar == null && Company == (int)CompanyType.Ebtekar))
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.RequiredValuesForSelectedOrganizationHaveNotBeenSent, ParamName = nameof(Ebtekar), ParamPath = nameof(Ebtekar) });
            else if(ParsianTopup != null && Company != (int)CompanyType.ParsianTopup)
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.NotMatchSendInformationAndSelectedOrganization, ParamName = nameof(ParsianTopup), ParamPath = nameof(ParsianTopup) });
            else if (ParsianTopup == null && Company == (int)CompanyType.ParsianTopup)
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.RequiredValuesForSelectedOrganizationHaveNotBeenSent, ParamName = nameof(ParsianTopup), ParamPath = nameof(ParsianTopup) });

            if (Company == (int)CompanyType.Ebtekar && string.IsNullOrEmpty(Action.ToSafeString()))
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.SpecifyTheTypeOfOperation, ParamName = nameof(Action), ParamPath = nameof(Action) });
            else if(Company == (int)CompanyType.Ebtekar && (Action != 1 && Action != 2))
                errorList.Add(new ErrorItem { Code = (int)RsCodeType.InvalidOperationType, ParamName = nameof(Action), ParamPath = nameof(Action) });
            
            if (errorList.Any())
                throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}
