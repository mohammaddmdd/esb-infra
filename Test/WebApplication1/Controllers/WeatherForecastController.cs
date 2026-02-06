
using Microsoft.AspNetCore.Mvc;
using Oracle.ManagedDataAccess.Client;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ORMProvider.Interfaces;
using System.Data;
using System.Xml;
using System.Xml.Serialization;
using System.Text;
using Core.Paya.Shared.FtpFileModels.Pacs008;
using System.Diagnostics;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Entities;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using TransactionsContext = WebApplication1.Contexts.TransactionsContext;
using System.IO;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly IDataBaseEngineHandler _dataBaseEngineHandler;
        private readonly Configs.Options _options;
        public WeatherForecastController(ILogger<WeatherForecastController> logger, IDataBaseEngineHandler dataBaseEngineHandler, IOptions<Configs.Options> options)
        {
            _logger = logger;
            _dataBaseEngineHandler = dataBaseEngineHandler;
            _options = options.Value;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public async Task<IEnumerable<WeatherForecast>> Get()
        {
            try
            {
                //var filePath = "D:\\result.xml";
                //XElement xmlFromFile = XElement.Load(@"D:\result.xml");

                //using (TextReader textReader = new StreamReader(filePath))
                //using (XmlTextReader reader = new XmlTextReader(textReader))
                //{
                //    reader.Namespaces = false;



                //    Dictionary<string, object> ParamList = new Dictionary<string, object>();
                //    ParamList.Add("xmlName", "1");

                //    DynamicParameters param = new DynamicParameters();

                //    param.Add("xmlText", xmlFromFile.ToString() ,DbType.Xml,ParameterDirection.Input);

                //    List<object> listparam = new List<object>();
                //    listparam.Add(param);
                //    var query = DbRequestModel.Create(
                //                requestId: Guid.NewGuid().ToString(),
                //                connectionName: "ESBDB",
                //                timeOut: 120,
                //                commandText: GetXmlCommandText(),
                //                maxRetryCount: 2,
                //                parameters: null,
                //                commandOperator: DbCommandOperator.ExecuteAsyncList,
                //                useSingletonConnection: true,
                //               dbKind: DbKind.Oracle,
                //               commandType: CommandType.Text,
                //                paramList: listparam
                //               );

                //    var res = await dataBaseEngineHandler.ComputeAsync(query);
                // }

                var watcher = new Stopwatch();
                    watcher.Start();
                var inputFilePath = "D:\\ACHRESA14020706-01-000001.ICT";
                var fileName = "ACHRESA14020706-01-000001";
                var outputFilePath = _options.Job.PayaPaymentOrder.DestinationPath + "/" + fileName + "/" + fileName + ".txt"; 
              
                var document = new Document();
                using (TextReader textReader = new StreamReader(inputFilePath))
                {
                    using (XmlTextReader reader = new XmlTextReader(textReader))
                    {
                        XmlRootAttribute xRoot = new XmlRootAttribute();
                        xRoot.ElementName = "Document";
                        xRoot.IsNullable = true;
                        xRoot.Namespace = "urn:iso:std:iso:20022:tech:xsd:pacs.008.001.01";
                        XmlSerializer serializer = new XmlSerializer(typeof(Document), xRoot);
                         
                        document = (Document)serializer.Deserialize(reader);
                    }
                }
                var dir = _options.Job.PayaPaymentOrder.DestinationPath + "/" + fileName;
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                if (System.IO.File.Exists(outputFilePath))
                    System.IO.File.Delete(outputFilePath);

                if (document != null && document.Pacs008 != null && document.Pacs008.CreditTransferTrxInformations != null)
                {
                    using (StreamWriter outputFile = new StreamWriter(Path.Combine(outputFilePath)))
                    {
                        for (int i = 0; i < document.Pacs008.CreditTransferTrxInformations.Count; i++)
                        {
                            ValidateRequest(document.Pacs008.CreditTransferTrxInformations[i]);
                            var record = CreateFileRecord(document.Pacs008.CreditTransferTrxInformations[i]);

                            outputFile.WriteLine(record);
                        }
                    }
                }
                else
                {
                    _logger.LogInformation("Document or its record is null");
                  // must be return false
                    return null;
                }

                var payaOrder = new PayaPaymentOrder();
                payaOrder.FileName = fileName;
                payaOrder.RequestId = Guid.NewGuid().ToString();
                using (var DataContext = new TransactionsContext())
                {

                    var resultPayaOrder = await AddPayaPaymentOrder(payaOrder, DataContext, document);
                    if (resultPayaOrder)
                    {
                        var result = await AddPayaPaymentOrderDetails(document, payaOrder, DataContext);
                        //if (!result)
                        //    // go to step details 

                    }
                }

                _logger.LogInformation($"PayaPaymentOrderSqlLoader finished ResTime:{watcher.ElapsedMilliseconds}ms ");
                  watcher.Stop();

            }
            catch (Exception ex)
            {

                throw;
            }

            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }

       
        private bool ValidateRequest(CreditTransferTransactionInformation creditTransferTransactionInformation)
        {
            return true;
        }

        private async Task<bool> AddPayaPaymentOrder(PayaPaymentOrder payaPaymentOrder, TransactionsContext DataContext, Document document)
        {
            
            try
            {
                _logger.LogInformation($"Try to get PayaPaymentOrder table Count before insertion with FileName: {payaPaymentOrder.FileName}");

                var payaPaymentOrderTableCount = await GetPayaPaymentOrderTableCount(payaPaymentOrder);

                if (!payaPaymentOrderTableCount.IsSuccess || string.IsNullOrEmpty(payaPaymentOrderTableCount.Body))
                {
                    _logger.LogInformation($"cannot get PayaPaymentOrder. result:{payaPaymentOrderTableCount.ToSafeJson()}");
                    return false;
                }

                var totalCount = double.Parse(payaPaymentOrderTableCount.Body);
                if (totalCount > 0)
                {
                    _logger.LogInformation($"Do not need to insert PayaPaymentOrder.Inserted before. result:{payaPaymentOrderTableCount.ToSafeJson()}");
                    return true;
                }

                Dictionary<string, object> ParamList = new Dictionary<string, object>();
                ParamList.Add("FileName", payaPaymentOrder.FileName);
                ParamList.Add("CreationDateTime", document.Pacs008?.GroupHeader?.CreationDateTime);
                ParamList.Add("RequestId", payaPaymentOrder.RequestId);
                ParamList.Add("MessageIdentification", document.Pacs008?.GroupHeader?.MessageIdentification);
                ParamList.Add("NumberOfTransactions", document.Pacs008?.GroupHeader?.NumberOfTransactions);
                ParamList.Add("TotalInterBankSettlementCcy", document.Pacs008?.GroupHeader?.TotalInterBankSettlement?.Ccy);
                ParamList.Add("TotalInterBankSettlementText", document.Pacs008?.GroupHeader?.TotalInterBankSettlement?.Text);
                ParamList.Add("InterBankSettlementDate", document.Pacs008?.GroupHeader?.InterBankSettlementDate);
                ParamList.Add("SettlementMethod", document.Pacs008?.GroupHeader?.SettlementInformation?.SettlementMethod);
                ParamList.Add("PaymentTypeServiceLevel", document.Pacs008?.GroupHeader?.PaymentTypeInformation?.ServiceLevel);

                _logger.LogInformation($"try to add PayaPaymentOrder. FileName: {payaPaymentOrder.FileName}");
                var query = DbRequestModel.Create(
                                    requestId: payaPaymentOrder.RequestId,
                                    connectionName: "ESBDB",
                                    timeOut: _options.Job.PayaPaymentOrder.ConnectionTimeOut,
                                    commandText: GetPayaPaymentOrderCommandText(),
                                    maxRetryCount: _options.Job.PayaPaymentOrder.ExecuteQueryMaxRetryCount,
                                    parameters: ParamList,
                                    commandOperator: DbCommandOperator.ExecuteAsync,
                                    useSingletonConnection: _options.Job.PayaPaymentOrder.UseSingletonConnection,
                                    dbKind: DbKind.Oracle,
                                   commandType: CommandType.Text,
                                   paramList: null
                );

                var res = await _dataBaseEngineHandler.ComputeAsync(query);
                if (res.IsSuccess)
                {
                    payaPaymentOrder = await DataContext.PayaPaymentOrder.FirstOrDefaultAsync(a => a.FileName == payaPaymentOrder.FileName);
                    _logger.LogInformation($"PayaPaymentOrder Inserted. res: {res.ToJson()}");

                }
                else
                    _logger.LogInformation($"Could not Insert PayaPaymentOrder. res: {res.ToJson()}");

                return res.IsSuccess;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "InsertPayaPaymentOrder");
                 
                return false;
            }

        }

        private static string GetPayaPaymentOrderCommandText()
        {
            return $@"BEGIN INSERT INTO TRANSACTION.PayaPaymentOrder(FileName,RequestId,CreationDateTime,FileState,MessageIdentification,NumberOfTransactions,TotalInterBankSettlementCcy,TotalInterBankSettlementText,InterBankSettlementDate,SettlementMethod,PaymentTypeServiceLevel)
         VALUES(:fileName,:RequestId,:CreationDateTime,0,:MessageIdentification,:NumberOfTransactions,:TotalInterBankSettlementCcy,:TotalInterBankSettlementText,:InterBankSettlementDate,:SettlementMethod,:PaymentTypeServiceLevel);Commit; END;";

        }

        private async Task<IQueueResponseModel> GetPayaPaymentOrderTableCount(PayaPaymentOrder payaPaymentOrder)
        {
            IQueueResponseModel res = new QueueResponseModel();
            try
            {
                _logger.LogInformation($"Start Select Result PayaPaymentOrder");
                var query = DbRequestModel.Create(
                                                     requestId: payaPaymentOrder.RequestId,
                                                     connectionName: "ESBDB",
                                                     timeOut: _options.Job.PayaPaymentOrder.ConnectionTimeOut,
                                                     commandText: $"select Count(FileName) as rowsCount  from Transaction.PayaPaymentOrder where FileName = '{payaPaymentOrder.FileName}'",
                                                     maxRetryCount: _options.Job.PayaPaymentOrder.ExecuteQueryMaxRetryCount,
                                                     parameters: null,
                                                     commandOperator: DbCommandOperator.ExecuteScalarAsync,
                                                     useSingletonConnection: _options.Job.PayaPaymentOrder.UseSingletonConnection,
                                                     dbKind: DbKind.Oracle,
                                                    commandType: CommandType.Text,
                                                     paramList: null
                                                    );

                res = await _dataBaseEngineHandler.ComputeAsync(query);

                _logger.LogInformation($"Select Result of PayaPaymentOrder is: {res.ToJson()}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return res;
        }


        private async Task<IQueueResponseModel> GetPayaPaymentOrderDetailTableCount(PayaPaymentOrder payaPaymentOrder)
        {
            IQueueResponseModel res = new QueueResponseModel();
            try
            {
                _logger.LogInformation($"Start Select Result PayaPaymentOrderDetails");
                var query = DbRequestModel.Create(
                                                     requestId: payaPaymentOrder.RequestId,
                                                     connectionName: "ESBDB",
                                                     timeOut: _options.Job.PayaPaymentOrder.ConnectionTimeOut,
                                                     commandText: $"select Count(FileName) as rowsCount  from TRANSACTION.PayaPaymentOrderDetails where FileName = '{payaPaymentOrder.FileName}'",
                                                     maxRetryCount: _options.Job.PayaPaymentOrder.ExecuteQueryMaxRetryCount,
                                                     parameters: null,
                                                     commandOperator: DbCommandOperator.ExecuteScalarAsync,
                                                     useSingletonConnection: _options.Job.PayaPaymentOrder.UseSingletonConnection,
                                                     dbKind: DbKind.Oracle,
                                                    commandType: CommandType.Text,
                                                     paramList: null
                                                    );

                res = await _dataBaseEngineHandler.ComputeAsync(query);

                _logger.LogInformation($"Select Result of PayaPaymentOrderDetails is: {res.ToJson()}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }
            return res;
        }


        private static string CreateFileRecord(CreditTransferTransactionInformation obj)
        {
            var content = $"{obj.PaymentIdentification?.InstructionIdentification}#" +
                $"{obj.PaymentIdentification?.EndToEndIdentification}#" +
                $"{obj.PaymentIdentification?.TransactionIdentification}#" +
                $"{obj.InterBankSettlementAmount?.Ccy}#" +
                $"{obj.InterBankSettlementAmount?.Text}#" +
                $"{obj.ChargeBearer}#" +
                $"{obj.Debtor?.Name}#" +
                $"{obj.Debtor?.PostalAddress?.AddressLine}#" +
                $"{obj.Debtor?.PostalAddress?.Country}#" +
                $"{obj.Debtor?.Identification?.PrivateIdentification?.GenericIdentification?.Id}#" +
                $"{obj.Debtor?.Identification?.PrivateIdentification?.GenericIdentification?.IdType}#" +
                $"{obj.DebtorAccount?.Id?.IBAN}#" +
                $"{obj.DebtorAgent?.FinancialInstitutionIdentification?.BIC}#" +
                $"{obj.CreditorAgent?.FinancialInstitutionIdentification?.BIC}#" +
                $"{obj.Creditor?.Name}#" +
                $"{obj.Creditor?.PostalAddress?.AddressLine}#" +
                $"{obj.Creditor?.PostalAddress?.Country}#" +
                $"{obj.Creditor?.Identification?.PrivateIdentification?.GenericIdentification?.Id}#" +
                $"{obj.Creditor?.Identification?.PrivateIdentification?.GenericIdentification?.IdType}#" +
                $"{obj.CreditorAccount?.Id?.IBAN}#" +
                $"{obj.RemittanceInformation?.Unstructured}#";

            content += $"\n";
            return content;
            //var bytes = Encoding.UTF8.GetBytes(content);
            //return bytes;
        }

        private async Task<bool> AddPayaPaymentOrderDetails(Document document,PayaPaymentOrder payaPaymentOrder, TransactionsContext DataContext)
        {
                var watcher = new Stopwatch();
                watcher.Start();
                bool result;
                _logger.LogInformation($"Try to execute sqlLoader with FileName: {payaPaymentOrder.FileName}");
                
                var lineCount = document.Pacs008?.GroupHeader?.NumberOfTransactions.ToSafeDouble();
                var destinationPath = _options.Job.PayaPaymentOrder.DestinationPath;
                var databaseAddressConfig = _options.Job.PayaPaymentOrder.DatabaseAddress;
                var ctlAddress = destinationPath + "/" + payaPaymentOrder.FileName + "/" + payaPaymentOrder.FileName + ".ctl";
                var logFileAddress = destinationPath + "/" + payaPaymentOrder.FileName + "/" + payaPaymentOrder.FileName + ".log";
                var errorfileAddress = destinationPath + "/" + payaPaymentOrder.FileName + "/" + payaPaymentOrder.FileName + "-error.txt";
                var outputTextFilePath = destinationPath + "/" + payaPaymentOrder.FileName + "/" + payaPaymentOrder.FileName + ".txt";
            try
            {
                _logger.LogInformation($"Try to get PayaPaymentOrderDetails table Count before sqlLoader execution with fileName: {payaPaymentOrder.FileName}");

                var res = await GetPayaPaymentOrderDetailTableCount(payaPaymentOrder);

                if (!res.IsSuccess || string.IsNullOrEmpty(res.Body))
                {
                    _logger.LogInformation($"Failed to execute sqlLoader because cannot get PayaPaymentOrderDetails. result:{res.ToSafeJson()}");
                    return false;
                }

                var totalCountInserted = double.Parse(res.Body);
                if (totalCountInserted != 0 && totalCountInserted == lineCount)
                {
                    _logger.LogInformation($"Do not need to execute sqlLoader.Inserted before. result:{res.ToSafeJson()}");
                     payaPaymentOrder.FileState = FileState.RecordsInserted;
                    
                    if (await DataContext.SaveChangesAsync() > 0)
                    {
                        _logger.LogInformation($@"fileName {payaPaymentOrder.FileName}, FilesState updated.");
                        return true;
                    }
                    else
                    {
                         payaPaymentOrder.FileState = FileState.init;
                        
                        _logger.LogInformation($@"fileName {payaPaymentOrder.FileName}, FilesState update failed.");
                        return false;
                    }
                }
                else if (totalCountInserted != 0 && (totalCountInserted != lineCount || System.IO.File.Exists(errorfileAddress)))
                {
                    await WriteErrorFileLogAndExitJob(payaPaymentOrder, DataContext, errorfileAddress,lineCount, totalCountInserted);
                    return false;
                }

                if (!System.IO.File.Exists(outputTextFilePath))
                {
                    _logger.LogInformation($@"File with fileName {payaPaymentOrder.FileName} not exist.");
                    
                    return false;
                }

                string command = $@"{databaseAddressConfig} control=""{ctlAddress}"" log=""{logFileAddress}"" DATA=""{outputTextFilePath}"" bad=""{errorfileAddress}""";

                string ctl = $@"OPTIONS ( ERRORS=100000000, ROWS=100000000,DISCARDMAX=100000000 , DIRECT=TRUE)
                                LOAD DATA
                                characterset UTF8
                                APPEND
                                INTO TABLE TRANSACTION.PAYAPAYMENTORDERDETAILS
                                APPEND
                                FIELDS TERMINATED BY '#'
                                TRAILING NULLCOLS
                                (INSTRUCTIONIDENTIFICATION,
                                ENDTOENDIDENTIFICATION,
                                TRANSACTIONIDENTIFICATION,
                                CCY,
                                INTERBANKSETTLEMENTAMOUNT,
                                CHARGEBEARER ,
                                DEBTORFULLNAME,
                                DEBTORADDRESSLINE,
                                DEBTORCOUNTRY,
                                DEBTORIDENTIFICATION,
                                DEBTORIDTYPE,
                                DEBTORIBAN,
                                DEBTORBIC,
                                CREDITORBIC,
                                CREDITORFULLNAME,
                                CREDITORADDRESSLINE,
                                CREDITORCOUNTRY,
                                CREDITORIDENTIFICATION,
                                CREDITORIDTYPE,
                                CREDITORIBAN,
                                REMITTANCEINFORMATION,
                                FILENAME constant ""{payaPaymentOrder.FileName}""
                                )";

                Process process;
                _logger.LogInformation($"Sql loader command is: {command}");

                if (!System.IO.File.Exists(ctlAddress))
                    System.IO.File.WriteAllText(ctlAddress, ctl);
                var processInfo = new ProcessStartInfo("cmd.exe", "/c " + command + " & exit")
                {
                    CreateNoWindow = _options.Job.PayaPaymentOrder.BulkInsertConfigurations.CreateNoWindow,
                    UseShellExecute = _options.Job.PayaPaymentOrder.BulkInsertConfigurations.UseShellExecute,
                    // *** Redirect the output ***
                    RedirectStandardError = _options.Job.PayaPaymentOrder.BulkInsertConfigurations.RedirectStandardError,
                    RedirectStandardOutput = _options.Job.PayaPaymentOrder.BulkInsertConfigurations.RedirectStandardOutput,
                    WindowStyle = ProcessWindowStyle.Hidden,


                };
                process = Process.Start(processInfo);
                process.WaitForExit(_options.Job.PayaPaymentOrder.BulkInsertConfigurations.WaitTime);
                var exitCode = process.ExitCode;
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                _logger.LogInformation($"ProcessResult:{exitCode},output:{output}, error: {error}");
                if (_options.Job.PayaPaymentOrder.StandardProccessFailedCodes.Contains(exitCode))
                    return false;

                var PayaPaymentOrderDetailTableCountRes = await GetPayaPaymentOrderDetailTableCount(payaPaymentOrder);
                _logger.LogInformation($"PayaPaymentOrderDetailTableCount result is: {PayaPaymentOrderDetailTableCountRes.ToSafeJson()}");

                if (PayaPaymentOrderDetailTableCountRes.IsSuccess && !string.IsNullOrEmpty(PayaPaymentOrderDetailTableCountRes.Body) && double.Parse(PayaPaymentOrderDetailTableCountRes.Body) > 0)
                {
                    var totalRecordCountInserted = double.Parse(PayaPaymentOrderDetailTableCountRes.Body);
                    if (totalRecordCountInserted == lineCount && !System.IO.File.Exists(errorfileAddress))
                    {
                        _logger.LogInformation("ProcessSucceded");
                        result = true;

                         payaPaymentOrder.FileState = FileState.RecordsInserted;
                      
                        if (await DataContext.SaveChangesAsync() > 0)
                        {
                            _logger.LogInformation($@"FileName {payaPaymentOrder.FileName}, FileState updated.");
                        }
                        else
                        {
                            result = false;
                              payaPaymentOrder.FileState = FileState.init;
                            
                            _logger.LogInformation($@"FileName {payaPaymentOrder.FileName}, FileState update failed.");
                        }
                    }
                    else
                    {
                        _logger.LogWarning("ProcessFailed.CheckSqlLoader");
                        await WriteErrorFileLogAndExitJob(payaPaymentOrder, DataContext, errorfileAddress, lineCount, totalRecordCountInserted);

                        result = false;
                    }

                }
                else
                {
                  
                    _logger.LogWarning("ProcessFailed.CheckSqlLoader");
                    await WriteErrorFileLogAndExitJob(payaPaymentOrder, DataContext, errorfileAddress);

                    result = false;
                }
            }
            catch (Exception ex)
            {
                await WriteErrorFileLogAndExitJob(payaPaymentOrder, DataContext, errorfileAddress);
                _logger.LogError(ex, "SqlLoaderStepExc");
                 payaPaymentOrder.FileState = FileState.FailedRecordsInserted;
               
                watcher.Stop();
                _logger.LogError(ex, $"PayaPaymentOrderSqlLoader - Error . ResTime:{watcher.ElapsedMilliseconds}ms");
                result = false;
            }
            _logger.LogInformation($"PayaPaymentOrderSqlLoader finished ResTime:{watcher.ElapsedMilliseconds}ms ");
            watcher.Stop();
            return result;
        }

        private async Task<bool> WriteErrorFileLogAndExitJob(PayaPaymentOrder payaPaymentOrder, TransactionsContext DataContext, string errorfileAddress,double? lineCount = null, double? totalCountInserted = null)
        {
            bool result = false;
            if (System.IO.File.Exists(errorfileAddress))
            {
                string errorText = System.IO.File.ReadAllText(errorfileAddress, Encoding.UTF8);
                _logger.LogError(errorText, "SqlLoaderStepExc");
            }
            
            if (System.IO.File.Exists(errorfileAddress) && (totalCountInserted != null && totalCountInserted > 0 && lineCount != totalCountInserted))
            {
                 payaPaymentOrder.FileState = FileState.FailedRecordsInserted;
                

                if (await DataContext.SaveChangesAsync() > 0)
                {
                    _logger.LogInformation($@"FileName {payaPaymentOrder.FileName}, FileState updated to Failed.");
                    result = true;
                }
                else
                    _logger.LogInformation($@"FileName {payaPaymentOrder.FileName},Failed to update FileState.");
            }
            return result;
        }


    }
}