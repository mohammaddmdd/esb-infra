using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.In.Core.GetAuthorizedBranchByPersonnelCode.Models
{
    public interface IResponseBody { }
    public class ResultModel  : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }
        public List<ErrorItems> ErrorList { get; set; }

        public static string Create(Message message, GetPersonnelBranchServiceVO responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage,
                RsCode = message.RsCode,
                ResultData = ResultDataModel.Create(responseModel)
            }.ToJson();
        }
    }

    public class ResultDataModel
    {
        public List<ResultData> Result { get; set; }

        public static ResultDataModel Create(GetPersonnelBranchServiceVO response)
        {
            if (response == null || response.PersonnelBranchVOList == null ||
                response.PersonnelBranchVOList.PersonnelBranchVO == null ||
                !response.PersonnelBranchVOList.PersonnelBranchVO.AnyNotNull())
            {
                return null;
            }

            return new ResultDataModel
            {
                Result = response.PersonnelBranchVOList.PersonnelBranchVO.Select(x => new ResultData
                {
                    BranchName = x.BranchName,            
                    BranchCode = x.BranchCode,
                    ActivePersonnelInBranch = x.ActivePersonnelInBranch.ToSafeBool(),
                   
                }).ToList()
            };
        }
    }

    public class ResultData
    {
        public string BranchCode { get; set; }
        public string BranchName { get; set; }
        public bool ActivePersonnelInBranch { get; set; }
      
    }
}
