using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;


namespace Mediator.In.CCA.ContractSearch.Models
{
    public class ResultDataModel
    {
        public List<ContractResultDataModel> Result { get; set; }

        public List<string> ErrorMessages { get; set; }

        public static ResultDataModel Create(ResponseModel response)
        {
            if (response != null && response.Data != null)
            {
                return new ResultDataModel
                {
                    Result = response.Data.Count == 0 ? null : response.Data?.Select(x => new ContractResultDataModel
                    {
                        Subject = x.Subject,
                        ContractType = x.ContractType,
                        ContractNumber = x.ContractNumber,
                        CRPContractNumber = x.CRPContractNumber,
                        BeginDate = x.BeginDate,
                        EndDate = x.EndDate,
                        CurrencyType = x.CurrencyType,
                        CurrencyId = x.CurrencyId,
                        Amount = x.Amount,
                        Description = x.Description
                    }).ToList()
                };
            }
            if (response != null && response.Errors != null && response.Errors.Any())
            {
                return new ResultDataModel
                {
                    ErrorMessages = response.Errors
                };
            }
            else return new ResultDataModel
            {
                Result = null
            };
        }
    }

    public class ContractResultDataModel
    {
        public string Subject { get; set; }
        public string ContractType { get; set; }
        public string ContractNumber { get; set; }
        public string CRPContractNumber { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }
        public string CurrencyType { get; set; }
        public string CurrencyId { get; set; }
        public string Amount { get; set; }
        public string Description { get; set; }
    }
}
