using Google.Protobuf.WellKnownTypes;
using Mediator.In.Core.GroupPaymentRegister.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Renci.SshNet;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mediator.In.Core.GroupPaymentRegister.Helper
{
    public static class Validation
    {

        public static void IsValidRequest(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            if (string.IsNullOrEmpty(inputRequest.CustomerNumber))
                throw new MediatorException("Invalid CustomerNumber", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "CustomerNumber", ParamPath = "CustomerNumber" } });

            if (string.IsNullOrEmpty(inputRequest.SourceDeposit))
                throw new MediatorException("Invalid SourceDeposit", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "SourceDeposit", ParamPath = "SourceDeposit" } });

            if (string.IsNullOrEmpty(inputRequest.TransactionId))
                throw new MediatorException("Invalid TransactionId", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "TransactionId", ParamPath = "TransactionId" } });

            if (string.IsNullOrEmpty(inputRequest.DiscountPercent) || !decimal.TryParse(inputRequest.DiscountPercent, out decimal percent))
                throw new MediatorException("Invalid DiscountPercent", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "DiscountPercent", ParamPath = "DiscountPercent" } });

            if (percent > 100 || percent < 0)
                throw new MediatorException("Invalid DiscountPercent", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "DiscountPercent", ParamPath = "DiscountPercent" } });

            if (dispatcherMessage.ApiOptions["BankName"].ToLower() == "sepah")
            {
                inputRequest.RefundDeposit = !string.IsNullOrEmpty(inputRequest.RefundDeposit) ? inputRequest.RefundDeposit : inputRequest.SourceDeposit;
                inputRequest.SourceDepositCommission = !string.IsNullOrEmpty(inputRequest.SourceDepositCommission) ? inputRequest.SourceDepositCommission : inputRequest.SourceDeposit;

            }
            else
            {
                if (string.IsNullOrEmpty(inputRequest.RefundDeposit))
                    throw new MediatorException("Invalid RefundDeposit", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "RefundDeposit", ParamPath = "RefundDeposit" } });

                if (string.IsNullOrEmpty(inputRequest.SourceDepositCommission))
                    throw new MediatorException("Invalid SourceDepositCommission", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "SourceDepositCommission", ParamPath = "SourceDepositCommission" } });
            }

            if(!string.IsNullOrEmpty(inputRequest.SourceDescription) && inputRequest.SourceDescription.Length> 255 ||
                (!string.IsNullOrEmpty(inputRequest.SourceDescription) && !Regex.IsMatch(inputRequest.SourceDescription, "^[^٪\"'%]*$")))
                throw new MediatorException("Invalid SourceDescription", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "SourceDescription", ParamPath = "SourceDescription" } });

            if (!string.IsNullOrEmpty(inputRequest.Billnumber) && inputRequest.Billnumber.Length > 255 ||
                (!string.IsNullOrEmpty(inputRequest.Billnumber) && !Regex.IsMatch(inputRequest.Billnumber, "^[^٪\"'%]*$")))
                throw new MediatorException("Invalid Billnumber", 1038, new List<ErrorItem> { new ErrorItem { Code = 1038, Desc = "", ParamName = "Billnumber", ParamPath = "Billnumber" } });


        }

        public static string SignatureHeader(DispatcherMessage dispatcherMessage)
        {
            if (dispatcherMessage.RequestHeaders.ContainsKey("Signature"))
            {
                return dispatcherMessage.RequestHeaders.GetValue("Signature").FirstOrDefault();
            }
            else
                throw new MediatorException("NoSignatureHeader", 815);
        }


        public static async Task<bool> VerifySignature(DispatcherMessage dispatcherMessage, IRequestManager requestManager, InputRequestModel requestItem, ILogger logger, int totalCount, long totalAmount, string signature)
        {
            try
            {
                var dataStringToVerify = @$"{dispatcherMessage.HttpMethod.ToString().ToUpper()}#{dispatcherMessage.RequestResponse.RequestUrl}#{dispatcherMessage.Client.ApiKey}#{requestItem.SourceDeposit}#{totalCount}#{totalAmount}";
                var dataBytesToVerify = Encoding.UTF8.GetBytes(dataStringToVerify);
                using var rsa = new RSACryptoServiceProvider();
                {
                    rsa.FromXmlString(dispatcherMessage.Client.PublicKey);
                }
                return rsa.VerifyData(dataBytesToVerify, new SHA1CryptoServiceProvider(), Convert.FromBase64String(signature));

            }
            catch (Exception ex)
            {
                logger.LogError("SignatureVerificationExc", ex);
                throw new MediatorException("SignatureVerificationExc", 1115);
            }
        }

        public static void ValidateSourceDeposit(InputRequestModel inputRequest, DispatcherMessage dispatcherMessage)
        {
            bool depositIsInList = false;
            if (dispatcherMessage.StaticValues.TryGetValue("Esb-In-SourceDepositListForGroupPaymentRegister", out var configValue) && !string.IsNullOrWhiteSpace(configValue))
            {                 
                var configValueList = configValue.Split(',').Select(item => item.Trim()).ToList();
                if (configValueList.Contains(inputRequest.SourceDeposit))
                    depositIsInList= true;
            }
            else
                depositIsInList = true;

            if (!depositIsInList)
                throw new MediatorException("Source deposit is not in config list", 1490);
        }

    }

    public static class CommonHelper
    {
        public static async Task<StreamConvertResult> DesrializeStreamToRequestModel(DispatcherMessage dispatcherMessage, ILogger logger)
        {
            try
            {

                ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

                var fileName = Guid.NewGuid().ToString("N") + ".txt";
                string ipAddress = dispatcherMessage.ApiOptions["ESB-In-GroupPaymentDestinationPath"];
                string basePath =  dispatcherMessage.ApiOptions["ESB-In-groupPaymentBasePath"]; /* sample windows:  "/cygdrive/d/GroupPaymentTestFile/";*/
                string userName = dispatcherMessage.ApiOptions["ESB-In-TrustFtpUserName"];
                string password = dispatcherMessage.ApiOptions["ESB-IN-TrustFtpPassword"];
                string port = dispatcherMessage.ApiOptions["ESB-IN-TrustFtpPort"];
                bool LogInputDocumentItem = dispatcherMessage.ApiOptions.ContainsKey("ESB-In-GroupPaymentLogDocumentItem") && dispatcherMessage.ApiOptions["ESB-In-GroupPaymentLogDocumentItem"].ToSafeBool();
                var bankList = dispatcherMessage.ApiOptions["BankList"].ToLower().Split(',');
                var bankName = dispatcherMessage.ApiOptions["BankName"].ToLower();
                int batchSize = 50;
                List<byte> batchBuffer = new List<byte>();
                var arrayDetected = false;
                int counter = 1;
                int errorLineCount = 0;
                long totalAmount = 0;
                var inputDic = new Dictionary<string, object>();
                var errorItems = new List<ErrorItem>();


                var sftpClient = new SftpClient(ipAddress, port.ToSafeInt(), userName, password);
                sftpClient.Connect();


                logger.LogInformation("SFtp Credentialed");
                var path = $"{basePath}/{fileName}";

                if(!sftpClient.Exists(basePath))
                {
                    sftpClient.CreateDirectory(basePath);
                    sftpClient.ChangeDirectory(basePath);
                }
                else
                {
                    sftpClient.ChangeDirectory(basePath);
                }

                JsonSerializer serializer = new JsonSerializer();
                using (MemoryStream requestStream = new MemoryStream())
                {

                    using (StreamReader sr = new StreamReader(dispatcherMessage.RequestBodyStream))
                    {
                        using (JsonReader reader = new JsonTextReader(sr))
                        {

                            int tempCounter = 0;
                            while (reader.Read())
                            {

                                if (reader.TokenType == JsonToken.StartObject && arrayDetected)
                                {

                                    var obj = serializer.Deserialize<DocumentItem>(reader);
                                    if (LogInputDocumentItem)
                                        logger.MediatorInFlowData($"DocumentItemData:{obj.ToSafeJson()}");

                                    var validateResult = ValidateItem(obj, counter, dispatcherMessage, logger);
                                    if (validateResult.isSuccess)
                                    {
                                        byte[] bytes = CreateFileRecord(bankList, bankName, obj);
                                        batchBuffer.AddRange(bytes);

                                        if (tempCounter <= batchSize)
                                            tempCounter++;

                                        else
                                        {
                                            // await requestStream.WriteAsync(batchBuffer.ToArray(), 0, batchBuffer.Count);
                                            sftpClient.AppendAllText(path, batchBuffer.ToArray().ConvertToString(), Encoding.UTF8);
                                            tempCounter = 0;
                                            batchBuffer = new List<byte>();
                                            tempCounter++;
                                        }

                                    }
                                    else
                                    {
                                        errorItems.AddRange(validateResult.errorItems);
                                        errorLineCount++;

                                    }

                                    counter++;
                                    totalAmount += obj.Amount.ToSafeLong();
                                    continue;
                                }
                                if (reader.TokenType == JsonToken.String || reader.TokenType == JsonToken.Integer || reader.TokenType == JsonToken.Float || reader.TokenType == JsonToken.Boolean)
                                {
                                    inputDic.Add(reader.Path, reader.Value);
                                }
                                if (reader.TokenType == JsonToken.StartArray)
                                {
                                    arrayDetected = true;
                                }

                                if (reader.TokenType == JsonToken.EndArray)
                                {
                                    arrayDetected = false;
                                }
                                if (reader.TokenType == JsonToken.Null && arrayDetected)
                                {
                                    if (LogInputDocumentItem)
                                        logger.MediatorInFlowData($"DocumentItemData:ItemNotDetected");
                                    var validateResult = ValidateItem(null, counter, dispatcherMessage,logger);
                                    errorItems.AddRange(validateResult.errorItems);
                                    errorLineCount++;
                                    counter++;
                                }
                            }
                            if (batchBuffer.Count > 0)
                            {
                                // await requestStream.WriteAsync(batchBuffer.ToArray(), 0, batchBuffer.Count);
                                sftpClient.AppendAllText(path, batchBuffer.ToArray().ConvertToString(), Encoding.UTF8);
                            }

                        }
                    }
                }
                sftpClient.Disconnect();
                return new StreamConvertResult
                {
                    Errors = errorItems,
                    MainObject = inputDic,
                    FilePath = path,
                    FileName = fileName,
                    TotalCount = counter - 1,
                    TotalAmount = totalAmount,
                    ErrorLineCount = errorLineCount
                };

            }
            catch (Exception ex)
            {
                logger.LogError(ex, "DesrializeStreamToRequestExc");
                throw new MediatorException("DesrializeStreamToRequestExc", 0);
            }
        }

        private static byte[] CreateFileRecord(string[] bankList, string bankName, DocumentItem obj)
        {
            var content = $"{obj.LineNumber}#{obj.Amount}#{obj.DestinationIban}#{obj.TransactionDate}#{(string.IsNullOrEmpty(obj.TransactionBillNumber) ? "0" : obj.TransactionBillNumber)}#{obj.RecieverFullName}#{obj.Description}";
            if (bankList.Any(x => x == bankName))
                content += $"#{obj.CauseType}";
            content += $"\n";

            var bytes = Encoding.UTF8.GetBytes(content);
            return bytes;
        }

        private static (bool isSuccess, List<ErrorItem> errorItems) ValidateItem(DocumentItem item, int counter, DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var result = true;
            var erorrItems = new List<ErrorItem>();
            if (item == null ||
                (string.IsNullOrEmpty(item.LineNumber) && string.IsNullOrEmpty(item.Amount) && string.IsNullOrEmpty(item.RecieverFullName)
               && string.IsNullOrEmpty(item.DestinationIban) && string.IsNullOrEmpty(item.TransactionDate)
               && string.IsNullOrEmpty(item.TransactionBillNumber) && string.IsNullOrEmpty(item.Description)))
            {
                erorrItems.Add(new ErrorItem
                {
                    Code = 1038,
                    Desc = $"آیتم سطر {counter} وارد نشده است",
                    ParamName = $"DocumentItems[{counter}]",
                    ParamPath = $"DocumentItems[{counter}]"
                });
                result = false;
            }
            else
            {
                if (string.IsNullOrEmpty(item.LineNumber) || counter.ToString() != item.LineNumber || item.LineNumber?.Length > 9)
                {
                    erorrItems.Add(new ErrorItem
                    {
                        Code = 1038,
                        Desc = "شماره سطر به درستی وارد نشده است",
                        ParamName = "LineNumber",
                        ParamPath = $"DocumentItems[{counter}].LineNumber"
                    });
                    result = false;
                }
                long amount = 0;
                var isValidAmount = long.TryParse(item.Amount, out amount);
                //if (string.IsNullOrEmpty(item.Amount) || item.Amount.ToSafeLong() < 0 || item.Amount.Contains('.') || item.Amount?.Length >= 18 || !isValidAmount)
                if (!isValidAmount || (isValidAmount && (amount < 0 || item.Amount?.Length >= 18)))
                {
                    erorrItems.Add(new ErrorItem
                    {
                        Code = 1038,
                        Desc = "مبلغ به درستی وارد نشده است.",
                        ParamName = "Amount",
                        ParamPath = $"DocumentItems[{counter}].Amount"
                    });
                    result = false;
                }
                if (isValidAmount && !dispatcherMessage.ApiOptions["Esb-In-GroupPaymentApikeyWhiteList"].Contains(dispatcherMessage.ApiKey) && amount > dispatcherMessage.ApiOptions["Esb-In-MaxValidAmount"].ToSafeLong())
                {
                    erorrItems.Add(new ErrorItem
                    {
                        Code = 1038,
                        Desc = "مبلغ به درستی وارد نشده است.",
                        ParamName = "Amount",
                        ParamPath = $"DocumentItems[{counter}].Amount"
                    });
                    result = false;
                }

                if (string.IsNullOrEmpty(item.DestinationIban) || item.DestinationIban?.Length != 26 || !item.DestinationIban.StartsWith("ir", StringComparison.OrdinalIgnoreCase))
                {
                    erorrItems.Add(new ErrorItem
                    {
                        Code = 1038,
                        Desc = ".شبا مقصد نامعتبر است",
                        ParamName = "DestinationIban",
                        ParamPath = $"DocumentItems[{counter}].DestinationIban"
                    });
                    result = false;
                }

                if (string.IsNullOrEmpty(item.TransactionDate) || item.TransactionDate?.Length != 8 || item.TransactionDate.ToSafeInt().ToString() != item.TransactionDate)
                {
                    erorrItems.Add(new ErrorItem
                    {
                        Code = 1038,
                        Desc = "فرمت تاریخ نامعتبر است.",
                        ParamName = "TransactionDate",
                        ParamPath = $"DocumentItems[{counter}].TransactionDate"
                    });
                    result = false;
                }

                if (item.TransactionBillNumber.ToSafeString().Length >= 31)
                {
                    erorrItems.Add(new ErrorItem
                    {
                        Code = 1038,
                        Desc = "طول شناسه واریز نامعتبر است.",
                        ParamName = "TransactionBillNumber",
                        ParamPath = $"DocumentItems[{counter}].TransactionBillNumber"
                    });
                    result = false;
                }
                if (!string.IsNullOrEmpty(item.TransactionBillNumber) && !Regex.IsMatch(item.TransactionBillNumber, "^[^#$:]*$"))
                {
                    erorrItems.Add(new ErrorItem
                    {
                        Code = 1038,
                        Desc = " شناسه واریز نامعتبر است.",
                        ParamName = "TransactionBillNumber",
                        ParamPath = $"DocumentItems[{counter}].TransactionBillNumber"
                    });
                    result = false;
                }

                if (string.IsNullOrEmpty(item.RecieverFullName) || item.RecieverFullName?.Length > 50 ||
                    (!string.IsNullOrEmpty(item.RecieverFullName) && !Regex.IsMatch(item.RecieverFullName, "^[^#$:]*$")))
                {
                    erorrItems.Add(new ErrorItem
                    {
                        Code = 1038,
                        Desc = "فیلد نام و نام خانوادگی نامعتبر است.",
                        ParamName = "RecieverFullName",
                        ParamPath = $"DocumentItems[{counter}].RecieverFullName"
                    });
                    result = false;
                }


                if (!string.IsNullOrEmpty(item.Description) && item.Description?.Length > 50 || (!string.IsNullOrEmpty(item.Description) && !Regex.IsMatch(item.Description, "^[^#$:]*$")))
                {
                    erorrItems.Add(new ErrorItem
                    {
                        Code = 1038,
                        Desc = "شرح سند نامعتبر است.",
                        ParamName = "Description",
                        ParamPath = $"DocumentItems[{counter}].Description"
                    });
                    result = false;
                }

                if (!string.IsNullOrEmpty(item.CauseType) && !System.Enum.TryParse(item.CauseType, out CauseType type))
                {
                    erorrItems.Add(new ErrorItem
                    {
                        Code = 1038,
                        Desc = "فیلد بابت نامعتبر است.",
                        ParamName = "CauseType",
                        ParamPath = $"DocumentItems[{counter}].CauseType"
                    });
                    result = false;
                }

            }

            return (result, erorrItems);
        }
    }

    public class StreamConvertResult
    {
        public List<ErrorItem> Errors { get; set; }
        public Dictionary<string, object> MainObject { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public int TotalCount { get; set; }
        public long TotalAmount { get; set; }
        public int ErrorLineCount { get; set; }
    }
}
