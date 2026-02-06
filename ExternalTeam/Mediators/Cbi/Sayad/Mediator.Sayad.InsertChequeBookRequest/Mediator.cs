using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Security.Cryptography.X509Certificates;

namespace Mediator.Sayad.InsertChequeBookRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
                inputRequest.ValidateModel();

                var accountHolderDtoStringBuilder = new StringBuilder();

                inputRequest.AccountHolderDto.ForEach((holder) =>
                {
                    accountHolderDtoStringBuilder.Append($@"<tem:AccountHolderDTO>                 
                                                            <tem:Description></tem:Description>                 
                                                            <tem:FirstName>{holder.FirstName}</tem:FirstName>                 
                                                            <tem:LastName>{holder.LastName}</tem:LastName>                 
                                                            <tem:Name>{holder.Name}</tem:Name>
                                                            <tem:PartyType>{holder.PartyType}</tem:PartyType>                 
                                                            <tem:Identifier>{holder.Identifier}</tem:Identifier>
                                                            <tem:IdentifierType>{holder.IdentifierType}</tem:IdentifierType>                 
                                                            <tem:AbisIdentifireType></tem:AbisIdentifireType>                 
                                                            <tem:IdNum>{holder.IdNum}</tem:IdNum>
                                                            <tem:BirthDate>{holder.BirthDate}</tem:BirthDate>                 
                                                            <tem:CityCode>{holder.CityCode}</tem:CityCode>                 
                                                            <tem:ShahabId>{holder.ShahabId}</tem:ShahabId>                 
                                                            <tem:PostCode>{holder.PostCode}</tem:PostCode>
                                                            <tem:AccountRoleTypeCode>{holder.AccountRoleTypeCode}</tem:AccountRoleTypeCode>");

                    if (!string.IsNullOrEmpty(holder.GenderType))
                        accountHolderDtoStringBuilder.Append($@"<tem:GenderType>{holder.GenderType}</tem:GenderType>");

                    accountHolderDtoStringBuilder.Append($@"<tem:ShareOfAccount>{holder.ShareOfAccount}</tem:ShareOfAccount>                     
                                                               <tem:FatherName>{holder.FatherName}</tem:FatherName>                     
                                                               <tem:IssueSerial>{holder.IssueSerial}</tem:IssueSerial>                     
                                                               <tem:IssueSeries>{holder.IssueSeries}</tem:IssueSeries>                     
                                                               <tem:CityName>{holder.CityName}</tem:CityName>
                                                               <tem:Reserve1>1</tem:Reserve1>                     
                                                               <tem:Reserve2></tem:Reserve2>                     
                                                               <tem:Reserve3></tem:Reserve3>                     
                                                               <tem:Reserve4></tem:Reserve4>
                                                            </tem:AccountHolderDTO>");
                });

                var outputRequest = $@"<soap:Envelope xmlns:soap=""http://www.w3.org/2003/05/soap-envelope"" xmlns:tem=""http://tempuri.org/"">
                                   <soap:Header>
                                      <tem:AuthHeader>      
                                         <tem:UserName>{dispatcherMessage.ApiOptions["SayadUserName"]}</tem:UserName>        
                                         <tem:Password>{dispatcherMessage.ApiOptions["SayadPassword"]}</tem:Password>
                                      </tem:AuthHeader>
                                   </soap:Header>
                                   <soap:Body>
                                      <tem:InsertChequeBookRequest>        
                                         <tem:chequeRequestDTO>           
                                            <tem:MediaType>{inputRequest.MediaType}</tem:MediaType>
                                            <tem:PrinteryStatus>{inputRequest.PrinteryStatus}</tem:PrinteryStatus>           
                                            <tem:RequestCode>{inputRequest.RequestCode}</tem:RequestCode>
                                            <tem:SharedAccount>Shared</tem:SharedAccount>           
                                            <tem:BankCode>{inputRequest.BankCode}</tem:BankCode>           
                                            <tem:BranchCode>{inputRequest.BranchCode}</tem:BranchCode>           
                                            <tem:BranchName>{inputRequest.BranchName}</tem:BranchName>           
                                            <tem:OwnerBranchName>{inputRequest.OwnerBranchName}</tem:OwnerBranchName>           
                                            <tem:OwnerBranchCode>{inputRequest.OwnerBranchCode}</tem:OwnerBranchCode>           
                                            <tem:IBAN>{inputRequest.IBAN}</tem:IBAN>
                                            <tem:SheetCount>{inputRequest.SheetCount}</tem:SheetCount>           
                                            <tem:AccountHolderDTO>
                                               {accountHolderDtoStringBuilder}
                                            </tem:AccountHolderDTO>           
                                            <tem:PostCode></tem:PostCode>           
                                            <tem:Description></tem:Description>           
                                            <tem:AccountNumber>{inputRequest.AccountNumber}</tem:AccountNumber>
                                            <tem:Reserve1>1</tem:Reserve1>           
                                            <tem:Reserve2></tem:Reserve2>           
                                            <tem:Reserve3></tem:Reserve3>           
                                            <tem:Reserve4></tem:Reserve4>
                                         </tem:chequeRequestDTO>
                                      </tem:InsertChequeBookRequest>
                                   </soap:Body>
                                </soap:Envelope>";

                CalculateReqHeader(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = CalculateOutputRequest(dispatcherMessage, outputRequest, logger, cacheService);
                dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = (await dispatcherMessage.EndPointResponse.XmlDeserialize<Envelope>())?.Body?.InsertChequeBookRequestResponse?.InsertChequeBookRequestResult;
                var message = await requestManager.GetThirdPartyResultMessages("Sayad", response?.Code.ToSafeString());

                dispatcherMessage.EndPointResponse = new
                {
                    IsSuccess = message.RsCode == 1,
                    message.RsCode,
                    Message = message.FaMessage
                }.ToJson();

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        //private bool IsBadRequest(RequestModel model)
        //{
        //    //var sheetsCount = new List<int>() { 10, 25, 50, 100, 200 };
        //    var printStat = new List<int>() { 0, 1 };
        //    var partyType = new List<int>() { 0, 1 };
        //    var accountRoleType = new List<int>() { 1, 2 };
        //    if (!printStat.Contains(model.PrinteryStatus)
        //       || !Enum.IsDefined(typeof(Mediatype), model.MediaType)
        //       || !model.AccountHolderDto.All(accountHolder => Enum.IsDefined(typeof(IdentifierList), accountHolder.IdentifierType)))
        //        return true;
        //    foreach (var accountHolder in model.AccountHolderDto)
        //    {
        //        if (!partyType.Contains(accountHolder.PartyType) || accountHolder.BirthDate.ToSafeString().Length > 8
        //            || !accountRoleType.Contains(accountHolder.AccountRoleTypeCode)
        //            || (accountHolder.IdentifierType == IdentifierList.NationalCode.ToString()
        //                && (string.IsNullOrEmpty(accountHolder.IssueSerial) || string.IsNullOrEmpty(accountHolder.IssueSeries)))
        //            || (!string.IsNullOrEmpty(accountHolder.GenderType) && (accountHolder.GenderType.ToLower() != "male" && accountHolder.GenderType.ToLower() != "female")))
        //            return true;
        //    }

        //    return false;
        //}

        #region PrivateMethods

        private void CalculateReqHeader(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("SOAPAction"))
                dispatcherMessage.RequestHeaders.Add("SOAPAction", new[] { $"http://tempuri.org/InsertChequeBookRequest" });
            else
                dispatcherMessage.RequestHeaders["SOAPAction"] = new[] { $"http://tempuri.org/InsertChequeBookRequest" };
        }

        private static byte[] CalculateOutputRequest(DispatcherMessage dispatcherMessage, string request, ILogger logger, IBackendCacheService cacheService)
        {
            /*var sayadCertificateThumpPrint = dispatcherMessage.ApiOptions["SayadCertificate"];
            var certificate = await CertificateManager.ManageCertificate(sayadCertificateThumpPrint, cacheService, logger);*/

            var sayadPfx = CommonHelper.GetConfig(dispatcherMessage, "SayadPfx");
            var sayadCertPass = CommonHelper.GetConfig(dispatcherMessage, "SayadCertPass");

            var rawPfx = Convert.FromBase64String(sayadPfx);
            var certificate = new X509Certificate2(
                rawPfx,
                sayadCertPass,
                X509KeyStorageFlags.Exportable
            );
            return SignatureBuilder.AddSignatureHeader(request, certificate, logger).ConvertToBytes();
        }

        #endregion
    }
}
