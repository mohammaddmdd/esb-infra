using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.In.Core.GuaranteeTypeListForCustomerNumberByCurrency.Models
{
    public class ResultData
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsExportGuaranteeType { get; set; }
        public bool IsImportGuaranteeType { get; set; }
        public bool IsRialGuaranteeType { get; set; }
        public bool IsGovernmentalPracticalType { get; set; }
        public bool IsNonGovernmentalPracticalType { get; set; }
        public bool IsCustomsPracticalType { get; set; }
        public bool IsMutual { get; set; }
        public bool IsThirdPartEnabled { get; set; }
    }
    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        internal static ResultDataModel Create(GuaranteeFileAvailableCurrencyExternalVO responseModel)
        {
            if (responseModel == null || responseModel.GuaranteeTypeCurrencyExternalVOList == null ||
                responseModel.GuaranteeTypeCurrencyExternalVOList.GuaranteeTypeExternalVO == null ||
                !responseModel.GuaranteeTypeCurrencyExternalVOList.GuaranteeTypeExternalVO.Any())
            {
                return null;
            }

            return new ResultDataModel()
            {
                Result = responseModel.GuaranteeTypeCurrencyExternalVOList.GuaranteeTypeExternalVO.Select(x =>
                new ResultData()
                {
                    Code = x.Code,
                    Title = x.Title,
                    IsCustomsPracticalType = x.IsCustomsPracticalType.ToSafeBool(),
                    IsExportGuaranteeType = x.IsExportGuaranteeType.ToSafeBool(),
                    IsGovernmentalPracticalType = x.IsGovernmentalPracticalType.ToSafeBool(),
                    IsImportGuaranteeType = x.IsExportGuaranteeType.ToSafeBool(),
                    IsNonGovernmentalPracticalType = x.IsNongovernmentalPracticalType.ToSafeBool(),
                    IsMutual = x.IsMutual.ToSafeBool(),
                    IsRialGuaranteeType = x.IsRialGuaranteeType.ToSafeBool(),
                    IsThirdPartEnabled = x.IsThirdPartEnabled.ToSafeBool()
                }).ToList()
            };
        }
    }
}


