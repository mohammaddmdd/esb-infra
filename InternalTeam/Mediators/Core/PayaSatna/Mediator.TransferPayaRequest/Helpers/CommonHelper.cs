using Mediator.TransferPayaRequest.Models;
using Mediator.TransferPayaRequest.Share;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.TransferPayaRequest.Helpers
{
    public static class CommonHelper
    {
        public static void ValidateDepositInfo(this InputRequestModel requestModel)
        {
            if (string.IsNullOrEmpty(requestModel.SourceDepNum) && string.IsNullOrEmpty(requestModel.SenderReturnDepositNumber))
            {
                throw new MediatorException("Invalid Input", 1038, new List<ErrorItem> {
                    new ErrorItem { Code = 1038, ParamName = "SourceDepNum", ParamPath = $"SourceDepNum" },
                    new ErrorItem { Code = 1038, ParamName = "SenderReturnDepositNumber", ParamPath = $"SenderReturnDepositNumber" }
                });
            }
        }

        public static async Task<PersianDateTimeHelper> ValidateTransactionDate(this InputRequestModel requestModel, bool isShaparakRequest, DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            if (!requestModel.TransactionDate.IsPersianDateValid(out var transactiondate))
            {
                if (isShaparakRequest)
                {
                    await FillShaparakFailedModel(dispatcherMessage, requestManager, 1207);
                    return transactiondate;
                }

                dispatcherMessage.FlowState = false;
                throw new MediatorException("تاریخ تراکنش معتبر نیست", 1207);
            }

            if (!isShaparakRequest && PersianDateTimeHelper.ParsInt(transactiondate) !=
                   PersianDateTimeHelper.ParsInt(PersianDateTimeHelper.Now))
            {
                dispatcherMessage.FlowState = false;
                throw new MediatorException("تاریخ تراکنش باید تاریخ روز باشد", 1703);
            }

            return transactiondate;
        }
        public static async Task CheckTransactionId(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel inputRequest)
        {
            if (dispatcherMessage.Irreversible)
            {
                var (success, rsCode) =
                    await requestManager.CheckTransactionIdFormat(inputRequest.TransactionId,
                        dispatcherMessage.Client);
                if (!success)
                    throw new MediatorException("InvaidTransactionId", rsCode);
            }
        }
        public static async Task CheckDestinationIban(InputRequestModel inputRequest)
        {
            if (inputRequest.DestinationIban.ToLower().Replace("ir", "").Length != 24)
                throw new MediatorException("RequestModelValidation", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, ParamName = "DestinationIban" } });
        }

        private static async Task FillShaparakFailedModel(DispatcherMessage dispatcherMessage, IRequestManager requestManager, int rsCode)
        {
            var message = await requestManager.GetResultMessageByRsCode(rsCode);
            var responseModel = new
            {
                IsSuccess = false,
                message.RsCode,
                Message = message.EnMessage
            }.ToJson();
            dispatcherMessage.IsPreMediationStep = true;
            dispatcherMessage.SetExtraValue(ExtraValueConsts.PayaTransactionResponse, responseModel);
        }

        public async static Task<ClientMappingConfigModel> GetCoreConfigModel(DispatcherMessage dispatcherMessage, Dictionary<string, string> mediatorOptions, InputRequestModel inputRequest)
        {
            var coreConfigList = mediatorOptions[OptionConsts.CoreUsecaseRunnerCongifMapping]?.JsonDeserialize<List<ClientMappingConfigModel>>();

            var username = dispatcherMessage.GetExtraValue<string>("CoreUser");
            var branch = dispatcherMessage.GetExtraValue<string>("Branch");

            if (coreConfigList != null && coreConfigList.Any(x => x.ApiKey == dispatcherMessage.Client.ApiKey))
            {
                var clientConfig = coreConfigList.First(x => x.ApiKey == dispatcherMessage.Client.ApiKey);
                return new ClientMappingConfigModel
                {
                    Username = clientConfig.Username,
                    Password = clientConfig.Password,
                    Branch = clientConfig.Branch,

                };
            }
            else if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(branch))
            {
                return new ClientMappingConfigModel
                {
                    Username = username,
                    Branch = branch,
                };
            }
            else
                return GetCoreProperties(mediatorOptions, inputRequest);
        }

        private static ClientMappingConfigModel GetCoreProperties(Dictionary<string, string> mediatorOptions, InputRequestModel requestItem)
        {
            if (IsTransactionWithBranchUser(requestItem))
                return new ClientMappingConfigModel()
                {
                    Username = mediatorOptions[OptionConsts.CoreUsername],
                    Password = mediatorOptions[OptionConsts.CorePassword],
                    Branch = mediatorOptions[OptionConsts.CoreBranch],
                };

            return new ClientMappingConfigModel()
            {
                Username = requestItem.UserName,
                Password = requestItem.Password,
                Branch = requestItem.CurrentBranch,
                Client = "client=" + $@"""{requestItem.Client}"""
            };
        }

        private static bool IsTransactionWithBranchUser(InputRequestModel transferPayaRequest)
        {
            return string.IsNullOrEmpty(transferPayaRequest.UserName) || string.IsNullOrEmpty(transferPayaRequest.Password) || string.IsNullOrEmpty(transferPayaRequest.CurrentBranch) || string.IsNullOrEmpty(transferPayaRequest.Client);
        }

        internal static void AddTranaction(DispatcherMessage dispatcherMessage, InputRequestModel requestItem, bool confirmByCore, bool isShaparak, ClientMappingConfigModel configCoreUser, string accessToken, bool newPayaSystem, string podBusinessToken = null)
        {
            var payaDetail = new PayaTransaction
            {
                TransactionId = requestItem.TransactionId,
                //SpecialNumber = requestItem.specialNumber,
                SourceDepositNumber = requestItem.SourceDepNum,
                Amount = requestItem.Amount.ToString(),
                NationalCode = requestItem.NationalCode,
                FullName = requestItem.RecieverFullName,
                //DestAccount = requestItem.destinationIBAN,
                DestinationIBAN = requestItem.DestinationIban,
                TransferMoneyBillNumber = requestItem.TransactionBillNumber,
                IsAutoVerify = !confirmByCore && requestItem.IsAutoVerify,
                ShaparakTrackingNumber = dispatcherMessage.GetExtraValue<string>(ExtraValueConsts.ShaparakTrackingNumber),
                ShaparakReferenceNumber = dispatcherMessage.GetExtraValue<string>(ExtraValueConsts.ShaparakReferenceNumber),
                ActivationDateTime = isShaparak
                                        ? (DateTime?)Convert.ToDateTime(
                                            requestItem.TransactionDate.ToGregorianDateTimeStringWithFormat(
                                                "yyyy/MM/dd HH:mm:ss.fff", "yyyy-MM-dd HH:mm:ss.fff"))
                                        : null,
                IsDirectVerify = confirmByCore,
                Branch = configCoreUser.Branch,
                MetaData = new
                {
                    AccessToken = accessToken,
                    CoreUserName = configCoreUser.Username,
                    CorePassword = configCoreUser.Password,
                    CoreClient = configCoreUser.Client,
                    BusinessToken = podBusinessToken ?? string.Empty
                }.ToJson(),
                RegistrationDate = requestItem.RegistrationDate,
                IsNewPaya = newPayaSystem,
                PayaType = dispatcherMessage.GetExtraValue<string>("PayaType")
            };

            dispatcherMessage.Transactions.Add(new Transaction<PayaTransaction>(requestItem.TransactionId,
                dispatcherMessage.ClientId, payaDetail, TransactionKind.Paya));
        }
    }
}
