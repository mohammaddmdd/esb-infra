using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.Hamyari.CreateRealCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var content = dispatcherMessage.BodyBytes.ConvertToString();
            var requestItem = content.JsonDeserialize<RequestModel>();
            bool removeWorkAddressObjectFromHamyariRequest = false;
            if (requestItem.WorkAddress != null)
            {
                if (AnyPropertyHasValue(requestItem.WorkAddress))
                {
                    if (!IsWorkAddressModelValid(requestItem.WorkAddress))
                    {

                        throw new MediatorException("InvalidWorkAddressModel", 1038, new List<ErrorItem>() { new  ErrorItem(){
                            Code = 1038,
                            ParamName = "WorkAddress",
                            ParamPath = "WorkAddress",
                        }
                        });
                    }
                }
                else
                {
                    removeWorkAddressObjectFromHamyariRequest = true;
                }
            }
            else
            {
                removeWorkAddressObjectFromHamyariRequest = true;
            }

            var badRequestResult = await IsBadRequest(requestItem);
            if (badRequestResult != null && badRequestResult.Count > 0)
            {
                var message = await requestManager.GetResultMessageByRsCode(1038);
                throw new MediatorException("BadRequest", message.RsCode, badRequestResult);
            }

            var jsonHamyariRequestModel = "";

            if (removeWorkAddressObjectFromHamyariRequest)
            {
                var hamyariRequestModel = content.JsonDeserialize<HamyariRequestModel>();
                hamyariRequestModel.shomarehShenasnameh = requestItem?.BirthCertificateNumber;
                hamyariRequestModel.sodoorShenasnameh = requestItem?.RegisterLocation;
                hamyariRequestModel.serialShenasnameh.numberSerial = requestItem?.SerialShenasnameh?.SerialNumber;
                jsonHamyariRequestModel = hamyariRequestModel.ToJson();
            }
            else
            {
                var hamyariRequestModel = content.JsonDeserialize<HamyariRequestModelWithWorkAddress>();
                hamyariRequestModel.shomarehShenasnameh = requestItem?.BirthCertificateNumber;
                hamyariRequestModel.sodoorShenasnameh = requestItem?.RegisterLocation;
                hamyariRequestModel.serialShenasnameh.numberSerial = requestItem?.SerialShenasnameh?.SerialNumber;
                jsonHamyariRequestModel = hamyariRequestModel.ToJson();
            }

            dispatcherMessage.RequestHeaders.Add("ClientIP", new string[] { dispatcherMessage.ClientIp });
            dispatcherMessage.SecondaryBodyBytes = jsonHamyariRequestModel.ConvertToBytes();
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json-patch+json";
        }

        private bool AnyPropertyHasValue(WorkAddress workAddress)
        {
            return workAddress.CityId != null || workAddress.CityId.HasValue || workAddress.ProvinceId != null || workAddress.ProvinceId.HasValue ||
                    !(string.IsNullOrEmpty(workAddress.Alley) ||
                    string.IsNullOrEmpty(workAddress.Fax) ||
                     string.IsNullOrEmpty(workAddress.Floor) ||
                     string.IsNullOrEmpty(workAddress.Number) ||
                     string.IsNullOrEmpty(workAddress.Phone1) ||
                     string.IsNullOrEmpty(workAddress.Phone2) ||
                     string.IsNullOrEmpty(workAddress.PostalCode) ||
                     string.IsNullOrEmpty(workAddress.Street) ||
                     string.IsNullOrEmpty(workAddress.Unit));
        }

        private async Task<List<ErrorItem>> IsBadRequest(RequestModel requestItem)
        {

            var errors = new List<ErrorItem>();
            if (requestItem.Mobile?.Length != 11 || !requestItem.Mobile.StartsWith("09"))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "Mobile", ParamPath = "Mobile" });
            }

            if (string.IsNullOrEmpty(requestItem.HomeAddress?.Street))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "Street", ParamPath = "HomeAddress.Street" });
            }

            if (string.IsNullOrEmpty(requestItem.HomeAddress?.Number))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "Number", ParamPath = "HomeAddress.Number" });
            }

            if (requestItem.SerialShenasnameh?.NoeShensname == NoeShensnameType.AlmosannaGhadim && (string.IsNullOrEmpty(requestItem.SerialShenasnameh?.SerialNumber)))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "SerialNumber", ParamPath = "SerialShenasnameh.SerialNumber" });
            }

            if (string.IsNullOrEmpty(requestItem.SerialShenasnameh?.TextSerial))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "TextSerial", ParamPath = "SerialShenasnameh.TextSerial" });
            }

            if ((requestItem.SerialShenasnameh?.NoeShensname == NoeShensnameType.AlmosannaJadid || requestItem.SerialShenasnameh?.NoeShensname == NoeShensnameType.Asli) && string.IsNullOrEmpty(requestItem.SerialShenasnameh?.AlphabetSerial))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "AlphabetSerial", ParamPath = "SerialShenasnameh.AlphabetSerial" });
            }

            if ((requestItem.SerialShenasnameh?.NoeShensname == NoeShensnameType.AlmosannaJadid || requestItem.SerialShenasnameh?.NoeShensname == NoeShensnameType.Asli) && string.IsNullOrEmpty(requestItem.SerialShenasnameh?.SerialSection2))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "SerialSection2", ParamPath = "SerialShenasnameh.SerialSection2" });
            }

            if ((requestItem.SerialShenasnameh?.NoeShensname == NoeShensnameType.AlmosannaJadid || requestItem.SerialShenasnameh?.NoeShensname == NoeShensnameType.Asli) && string.IsNullOrEmpty(requestItem.SerialShenasnameh?.SerialSection1))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "SerialSection1", ParamPath = "SerialShenasnameh.SerialSection1" });
            }

            if (requestItem.BirthDate.Length != 10 || !requestItem.BirthDate.IsPersianDateValid())
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "BirthDate", ParamPath = "BirthDate" });
            }

            if (!System.Enum.IsDefined(typeof(ReligionType), requestItem.Religion))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "Religion", ParamPath = "Religion" });
            }

            if (requestItem.SerialShenasnameh?.NoeShensname!=null && !System.Enum.IsDefined(typeof(NoeShensnameType), requestItem.SerialShenasnameh?.NoeShensname))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "NoeShensname", ParamPath = "SerialShenasnameh.NoeShensname" });
            }

            if ((!string.IsNullOrEmpty(requestItem.SerialShenasnameh?.TextSerial) && requestItem.SerialShenasnameh?.TextSerial.Length != 6))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "TextSerial", ParamPath = "SerialShenasnameh.TextSerial" });
            }

            if ((!string.IsNullOrEmpty(requestItem.SerialShenasnameh?.SerialSection1) && requestItem.SerialShenasnameh?.SerialSection1.Length != 2))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "SerialSection1", ParamPath = "SerialShenasnameh.SerialSection1" });
            }

            if ((!string.IsNullOrEmpty(requestItem.SerialShenasnameh?.SerialSection2) && requestItem.SerialShenasnameh?.SerialSection2.Length != 6))
            {
                errors.Add(new ErrorItem() { Code = 1038, ParamName = "SerialSection2", ParamPath = "SerialShenasnameh.SerialSection2" });
            }

            return errors;
            ////return requestItem.Mobile.Length != 11 || !requestItem.Mobile.StartsWith("09") ||
            ////    string.IsNullOrEmpty(requestItem.HomeAddress.Street) || string.IsNullOrEmpty(requestItem.HomeAddress.Number) ||
            ///
            ////    (requestItem.SerialShenasnameh.NoeShensname == NoeShensnameType.AlmosannaGhadim && (string.IsNullOrEmpty(requestItem.SerialShenasnameh.SerialNumber)
            ////    || string.IsNullOrEmpty(requestItem.SerialShenasnameh.TextSerial))) ||
            ////       ((requestItem.SerialShenasnameh.NoeShensname == NoeShensnameType.AlmosannaJadid || requestItem.SerialShenasnameh.NoeShensname == NoeShensnameType.Asli) && (string.IsNullOrEmpty(requestItem.SerialShenasnameh.AlphabetSerial)
            ////       || string.IsNullOrEmpty(requestItem.SerialShenasnameh.SerialSection2) 
            ////      || string.IsNullOrEmpty(requestItem.SerialShenasnameh.SerialSection1))) ||
            ////       requestItem.BirthDate.Length != 10 ||
            ////       !requestItem.BirthDate.IsPersianDateValid() ||
            ////      !Enum.IsDefined(typeof(ReligionType), requestItem.Religion) ||
            // //     !Enum.IsDefined(typeof(NoeShensnameType), requestItem.SerialShenasnameh.NoeShensname) ||
            //      (!string.IsNullOrEmpty(requestItem.SerialShenasnameh.TextSerial) && requestItem.SerialShenasnameh.TextSerial.Length != 6) ||
            //      (!string.IsNullOrEmpty(requestItem.SerialShenasnameh.SerialSection1) && requestItem.SerialShenasnameh.SerialSection1.Length != 2) ||
            //      (!string.IsNullOrEmpty(requestItem.SerialShenasnameh.SerialSection2) && requestItem.SerialShenasnameh.SerialSection2.Length != 6);
        }
        private bool IsWorkAddressModelValid(WorkAddress workAddress)
        {

            return (workAddress.CityId != null || workAddress.CityId.HasValue) && (workAddress.ProvinceId != null || workAddress.ProvinceId.HasValue) &&
                  !string.IsNullOrEmpty(workAddress.Street) && !string.IsNullOrEmpty(workAddress.PostalCode) &&
                   !string.IsNullOrEmpty(workAddress.Phone1) && !string.IsNullOrEmpty(workAddress.Number);
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                string result;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK && !string.IsNullOrEmpty(response.SerialNumber))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    result = new ResultModel()
                    {
                        IsSuccess = true,
                        RsCode = message.RsCode,
                        Message = message.FaMessage,
                        ResultData = new ResultDataModel()
                        {
                            RequestVersion = response.RequestVersion,
                            SerialNumber = response.SerialNumber
                        }
                    }.ToJson();
                }
                else
                {
                    var message = await requestManager.GetThirdPartyResultMessages("Hamyari", response.ErrorCode.ToString());

                    if (response.ModelStateErrors != null && response.ModelStateErrors.Count > 0)
                    {
                        throw new MediatorException("inputValidationErrorFromProvider", message.RsCode, SetErrorList(response));
                    }

                    result = new ResultModel()
                    {
                        IsSuccess = false,
                        Message = response.Message,
                        RsCode = message.RsCode,
                    }.ToJson();
                }
                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private static List<ErrorItem> SetErrorList(ResponseModel response)
        {
            var errorList = new List<ErrorItem>();
            foreach (var error in response.ModelStateErrors)
            {
                string EsbKey = string.Empty;

                if (error.Key == "ShomarehShenasnameh")
                {
                    EsbKey = "BirthCertificateNumber";
                }

                if (error.Key == "SodoorShenasnameh")
                {
                    EsbKey = "RegisterLocation";
                }

                if (error.Key == "SerialShenasnameh.NumberSerial")
                {
                    EsbKey = "SerialShenasnameh.SerialNumber";
                }

                errorList.Add(new ErrorItem()
                {
                    Code = 1038,
                    Desc = error.Value.FirstOrDefault(),
                    ParamName = string.IsNullOrEmpty(EsbKey) ? error.Key : EsbKey,
                    ParamPath = string.IsNullOrEmpty(EsbKey) ? error.Key : EsbKey,
                });
            }
            return errorList;
        }
    }
}
