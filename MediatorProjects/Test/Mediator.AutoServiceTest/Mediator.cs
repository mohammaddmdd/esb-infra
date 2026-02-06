using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.AutoServiceTest
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.RequestHeaders.TryGetValue("Version", out var s);
            TransferPayaRequest requestItem = new TransferPayaRequest();
            if (s.FirstOrDefault() == "1")
            {
                requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<TransferPayaRequest>();
            }
            else
            {
                requestItem.Amount = dispatcherMessage.ApiProps["Amount"].ToSafeInt();
            }
            if (requestItem.Amount == 1)
                dispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
  <rsCode>EXCEPTION</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>12317</responseTimeMillis>
  <requestDateTime>1401/08/20-09:59.54.450</requestDateTime>
  <responseDateTime>1401/08/20-10:00.06.767</responseDateTime>
</com.fanap.business.deposit.valueobjects.GeneralVO>";
            else
                dispatcherMessage.EndPointResponse = @"<com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>
  <cts>
    <com.fanap.business.ach.valueobjects.CTRequestReturnResult>
      <id>29598884559</id>
      <transferMoneyBillNumber></transferMoneyBillNumber>
      <endToEndId>140108190572241138</endToEndId>
      <registerDate>1401/08/19</registerDate>
      <address>محل سکونت - تهران - تهران - وليعصر - کوچه -   پلاک 38 -   طبقه 3 -   واحد elhamkhodabandelu@gmail.com</address>
      <customerNumber>2010</customerNumber>
      <postalCode>1939665311</postalCode>
      <mobileNumber>09127186505</mobileNumber>
      <destinationIBAN>IR390570000110700000064001</destinationIBAN>
      <emailAddress>elhamkhodabandelu@gmail.com</emailAddress>
      <transferDescription>توضیحات    شرح مبدا:     شرح مقصد:</transferDescription>
      <nationalCode>0017568358</nationalCode>
      <registrantBranchCode>1</registrantBranchCode>
      <dueDate>1401/08/19</dueDate>
      <amount>100</amount>
      <sourceDepositNumber>278.20.10068.2</sourceDepositNumber>
      <senderReturnDepositNumber>278.20.10068.2</senderReturnDepositNumber>
      <registerTime>11:59.47.007</registerTime>
      <receiverFullName>قادری</receiverFullName>
      <fullName>ملیکا قادری</fullName>
      <phoneNumber>09129875990، 09127186505</phoneNumber>
      <depositIBAN>IR180570027802000010068002</depositIBAN>
      <destinationBankCode>57</destinationBankCode>
      <destinationBankName>پاسارگاد</destinationBankName>
      <detailType>هزینه عمومی و امور روزمره</detailType>
      <state>ثبت و واریز شده</state>
      <shahabCode>1111111111111111</shahabCode>
      <nationality>ایران</nationality>
      <isGroupCT>false</isGroupCT>
      <asyncTrackerId></asyncTrackerId>
      <registrantCustomerNumber>2010</registrantCustomerNumber>
      <rsCode>-1</rsCode>
      <transactionCode>-1</transactionCode>
      <otherValues/>
      <errorMessage></errorMessage>
      <responseTimeMillis>0</responseTimeMillis>
      <requestId></requestId>
    </com.fanap.business.ach.valueobjects.CTRequestReturnResult>
  </cts>
  <rsCode>ACH_01</rsCode>
  <transactionCode>0.0.0.0$d0185c77-50e5-4c7e-b481-72a4016afb91_1668081584608_admin_10.100.8.217_1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>9290</responseTimeMillis>
  <requestDateTime>1401/08/19-11:59.37.741</requestDateTime>
  <responseDateTime>1401/08/19-11:59.47.031</responseDateTime>
</com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO>";
            
            if (s.FirstOrDefault() == "1")
            {
             
                dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                        <list version=""2"">
                                            <usecases username="""" password="""" ip=""{dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"]}"" currentBranch="""" >
                                                <usecase name=""register-ct-request"" transactionId=""1"">
                                                    <parameter key=""senderReturnDepositNumber"" value=""{requestItem.SenderReturnDepositNumber.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""sourceDepositNumber"" value=""{requestItem.SourceDepNum.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""customerNumber"" value=""{requestItem.CustomerNumber.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""melliCode"" value=""{requestItem.NationalCode}"" type=""constant""/>
                                                    <parameter key=""receiverName"" value=""{requestItem.RecieverFullName}"" type=""constant""/>
                                                    <parameter key=""destBankCode"" value=""{requestItem.DestBankCode}"" type=""constant""/>
                                                    <parameter key=""destIBAN"" value=""{requestItem.DestinationIban}"" type=""constant""/>
                                                    <parameter key=""dueDate"" value=""1401/01/02"" type=""constant""/>
                                                    <parameter key=""sourceTMBillNumber"" value=""{requestItem.SourceTMBillNumber.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""amount"" value=""{requestItem.Amount}"" type=""constant""/>
                                                    <parameter key=""autoConfirmRequest"" value=""true""  type=""constant""/>
                                                    <parameter key=""comment"" value=""{requestItem.Description}"" type=""constant""/>
                                                    <parameter key=""srcComment"" value=""{requestItem.SrcComment}"" type=""constant""/>
                                                    <parameter key=""destComment"" value=""{requestItem.DestComment}"" type=""constant""/>
                                                    <parameter key=""address"" value=""{requestItem.Address}"" type=""constant""/>
                                                    <parameter key=""phoneNumber"" value=""{requestItem.PhoneNumber}"" type=""constant""/>
                                                    <parameter key=""mobileNumber"" value=""{requestItem.MobileNumber}"" type=""constant""/>
                                                    <parameter key=""detailType""  value=""{requestItem.DetailType}"" type=""constant""/>
                                                    <parameter key=""commissionDepositNumber""  value=""{requestItem.CommissionDepositNumber}"" type=""constant""/>
                                                    <parameter key=""transactionBillNumber"" value=""{requestItem.TransactionBillNumber ?? ""}"" type=""constant""/>
                                                    <parameter key=""sentToCentralBankIban"" value=""{requestItem.SentToCentralBankIban.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""shahabCode"" value=""{requestItem.ShahabCode.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""postalCode"" value=""{requestItem.PostalCode.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""fullName"" value=""{requestItem.FullName.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""nationality"" value=""{requestItem.Nationality.ToSafeString()}"" type=""constant""/>
                                                    <parameter key=""isGroupCT"" value="""" type=""constant""/>
                                                    <parameter key=""isFromBox"" value=""{requestItem.IsFromBox}"" type=""constant""/>
                                                    <parameter key=""asyncTrackerId"" value="""" type=""constant""/>
                                                    <parameter key=""transactionChannelType"" value=""{(string.IsNullOrEmpty(requestItem.TransactionChannelType) ? "INTERNET" : requestItem.TransactionChannelType)}"" type=""constant""/>
                                                </usecase>
                                            </usecases>
                                        </list>";
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
             
               

                GeneralVO serializedResult = null;
                await Policy<GeneralVO>
                .Handle<InvalidOperationException>()
                .FallbackAsync(async cancellationToken => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                .ExecuteAsync(async () => serializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<ACHCreditTransferRegistrationVO>());

                var message = await requestManager.GetThirdPartyResultMessages("Core", serializedResult.rsCode);
                switch (serializedResult)
                {
                    case ACHCreditTransferRegistrationVO result:
                        {
                            if (message.RsCode == 1)
                            {
                                dispatcherMessage.EndPointResponse = new
                                {
                                    IsSuccess = true,
                                    Message = message.FaMessage,
                                    message.RsCode,
                                    Amount = result.cts.CTRequestReturnResult.amount,
                                    RecieverFullNam = result.cts.CTRequestReturnResult.receiverFullName,
                                    DestinationIban = result.cts.CTRequestReturnResult.destinationIBAN,
                                    Description = result.cts.CTRequestReturnResult.transferDescription,
                                    TransactionDate = result.cts.CTRequestReturnResult.dueDate.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),
                                    TransactionId = dispatcherMessage.GetExtraValue<string>("TransactionId"),
                                    EndToEndId = result.cts.CTRequestReturnResult.endToEndId.ToString(),
                                    TransactionCode = result.transactionCode
                                }.ToJson();
                            }
                            else
                            {
                                dispatcherMessage.EndPointResponse = new
                                {
                                    IsSuccess = false,
                                    Message = result.errorMessage,
                                    message.RsCode,
                                    TransactionCode = result.transactionCode
                                }.ToJson();
                            }
                            break;
                        }
                    case GeneralVO model:
                        {
                            if (model.rsCode.ToLower() == "ge_98")
                            {
                                dispatcherMessage.EndPointResponse = new
                                {
                                    IsSuccess = true,
                                    Message = message.FaMessage,
                                    message.RsCode,
                                    TransactionCode = model.transactionCode,
                                    TransactionDate = model.requestDateTime.ToDateTimeStringWithFormat("yyyy/MM/dd-HH:mm.ss.fff", "yyyy/MM/dd HH:mm:ss"),

                                }.ToJson();


                            }
                            else
                            {
                                dispatcherMessage.EndPointResponse = new
                                {
                                    IsSuccess = false,
                                    Message = model.errorMessage,
                                    message.RsCode
                                }.ToJson();
                                dispatcherMessage.FlowState = false;

                            }
                            break;
                        }
                }
            }
            else
            {
                
            }

            dispatcherMessage.IsPreMediationStep = true;
        }


        public class TransferPayaRequest
        {
            private string detailType;

           
            public long Amount { get; set; }
            public string TransactionBillNumber { get; set; } = "";

        
            public string DestinationIban { get; set; }

         
            public string RecieverFullName { get; set; }

           
            public string TransactionDate { get; set; }

            public string SourceDepNum { get; set; }

         
            public string Description { get; set; }

            public string SrcComment { get; set; }

            public string DestComment { get; set; }

          
            public string TransactionId { get; set; }

            public string NationalCode { get; set; }

            public string PhoneNumber { get; set; }

            public string MobileNumber { get; set; }

            public string Address { get; set; }
            public string CommissionDepositNumber { get; set; }

            public string DestBankCode
            {
                get
                {
                    return DestinationIban.Substring(5, 2);
                }
            }

            public string DetailType
            {
                get => Enum.TryParse<DetailTypeEnum>(detailType, out var _detailType) ? ((int)_detailType).ToString() : "";
                set => detailType = value;
            }


            public bool IsAutoVerify { get; set; }
            public bool Reversible { get; set; } = true;
            public string CustomerNumber { get; set; } = "";
            public string SourceTMBillNumber { get; set; } = "";
            public string SenderReturnDepositNumber { get; set; } = "";
            public string UserName { get; set; }
            public string Password { get; set; }
            public string CurrentBranch { get; set; }
            public string Client { get; set; }
            public string FullName { get; set; }
            public string ShahabCode { get; set; }
            public string PostalCode { get; set; }
            public string Nationality { get; set; }
            public string SentToCentralBankIban { get; set; }
            public bool IsFromBox { get; set; }
            public string TransactionChannelType { get; set; }
        }

        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
        [System.Xml.Serialization.XmlRootAttribute("com.fanap.business.ach.valueobjects.ACHCreditTransferRegistrationVO", Namespace = "", IsNullable = false)]
        public partial class ACHCreditTransferRegistrationVO : GeneralVO
        {
            public ACHCreditTransferRegistrationVOCts cts { get; set; }
        }

        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
        public partial class ACHCreditTransferRegistrationVOCts
        {

            [System.Xml.Serialization.XmlElementAttribute("com.fanap.business.ach.valueobjects.CTRequestReturnResult")]
            public CTRequestReturnResult CTRequestReturnResult { get; set; }
        }

        [System.SerializableAttribute()]
        [System.ComponentModel.DesignerCategoryAttribute("code")]
        [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true)]
        public partial class CTRequestReturnResult : GeneralVO
        {
            public ulong id { get; set; }
            public string transferMoneyBillNumber { get; set; }
            public ulong endToEndId { get; set; }
            public string registerDate { get; set; }
            public string address { get; set; }
            public string customerNumber { get; set; }
            public string postalCode { get; set; }
            public string destinationIBAN { get; set; }
            public string emailAddress { get; set; }
            public string transferDescription { get; set; }
            public string nationalCode { get; set; }
            public string registrantBranchCode { get; set; }
            public string dueDate { get; set; }
            public long amount { get; set; }
            public string sourceDepositNumber { get; set; }
            public string senderReturnDepositNumber { get; set; }
            public string registerTime { get; set; }
            public string receiverFullName { get; set; }
            public string fullName { get; set; }
            public string phoneNumber { get; set; }
            public string depositIBAN { get; set; }
            public long destinationBankCode { get; set; }
            public string destinationBankName { get; set; }
            public string state { get; set; }
            public string requestId { get; set; }
        }
    }
}
