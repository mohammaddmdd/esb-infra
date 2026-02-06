using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Threading.Tasks;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.MBSModels;

namespace Mediator.Bi.GetPersonnelDepartmentInfo
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                var key = dispatcherMessage.ApiOptions["PersonnelDepartmentReportKey"];

                dispatcherMessage.EndPointModel.EndPointUri += key;

                dispatcherMessage.EndPointModel.QueryStrings = new Dictionary<string, string>
                {
                    {"NATIONAL_CODE_V", requestItem.NationalCode  }
                };
                dispatcherMessage.HttpMethod = HttpMethodType.Get;

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var model = dispatcherMessage.EndPointResponse.JsonDeserialize<PersonelInfoList>();
                Message message;
                if (model.Report.Any())
                    message = await requestManager.GetResultMessageByRsCode(1);
                else
                    message = await requestManager.GetResultMessageByRsCode(1122);

                dispatcherMessage.EndPointResponse = SetSuccessResult(message, model);
                dispatcherMessage.ContentType = "application/json";

            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }

        }

        private string SetSuccessResult(Message message, PersonelInfoList model)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                ResultData = model.Report.Select(x => new
                {
                    PersonnelCode = x.PERSONNEL_CODE,
                    WorkingStatus = x.WORKING_STATUS,
                    EmployeeName = x.EMPLOYEE_NAME,
                    DepartmentCode = x.DEPARTMENT_CODE,
                    DepartmentName = x.DEPARTMENT_NAME,
                    JobName = x.JOB_NAME,
                    BranchCode = x.BRANCH_CODE,
                    BranchName = x.BRANCH_NAME,
                    BranchResponsibility = x.BRANCH_RESPONSIBILITY,
                    BranchAddress = x.BRANCH_ADDRESS
                })
            }.ToJson();
        }
    }
}
