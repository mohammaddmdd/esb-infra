using BTM.Domain.GroupPaymentTransactions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Renci.SshNet;
using Serilog.Context;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Models;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ORMProvider.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.GrouPaymentJobs.Jobs
{
    public class GroupPaymentLogicProcessor : ServiceLogicProcessorWithHeartBeatTemplateMethod<GroupPaymentJobOptions, GroupPaymentLogicProcessor>
    {
        #region properties & constructors
        private readonly Configs.Options _options;
        private readonly IDataBaseEngineHandler _dataBaseEngineHandler;

        public GroupPaymentLogicProcessor(ILogger<GroupPaymentLogicProcessor> logger, TransactionsContext dbContext,
                                 NodeActiveRetainer nodeActiveRetainer, IActiveMqHandler activeMqHandler, Configs.Options options, IDataBaseEngineHandler dataBaseEngineHandler)
            : base(dbContext, nodeActiveRetainer, logger, activeMqHandler)
        {
            _options = options;
            _dataBaseEngineHandler = dataBaseEngineHandler;

        }

        #endregion

        public async override Task Process(object state)
        {
            using (LogContext.PushProperty("JobId", "GroupPaymentJob"))
                Logger.LogDebug("GroupPaymentManager DoAct func started.");
            try
            {
                var groupPayments = await DataContext.GroupPaymentTransactions
                           .Where(a => a.JobState == GroupPymentJobState.Active)
                           .ToListAsync();
                foreach (var item in groupPayments)
                {
                    await HandleGroupPaymnetRequest(item.TransactionId, item.RequestId);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "GroupPaymentManagerExc");
            }
            Logger.LogDebug("GroupPaymentManager DoAct finished.");
        }

        private async Task HandleGroupPaymnetRequest(string transactionId, string reqId)
        {


            using (var DataContext = new TransactionsContext())
            {
                using (LogContext.PushProperty("JobId", $"{reqId}_GPJob"))
                {
                    try
                    {
                        Logger.LogInformation($"Start GroupPaymentJob TrxId: {transactionId}");
                        var transaction = await DataContext.Transactions.FirstOrDefaultAsync(a => a.TransactionId == transactionId);
                        var groupPaymentTransaction = await DataContext.GroupPaymentTransactions.FirstOrDefaultAsync(a => a.TransactionId == transactionId);
                        if (transaction != null && transaction.State != TransactionState.Success)
                        {
                            Logger.LogInformation($"Trx State is: {transaction.State} and job can't continiue");
                            if (transaction.State == TransactionState.Verified)
                            {
                                groupPaymentTransaction.JobState = GroupPymentJobState.Done;
                                if (await DataContext.SaveChangesAsync() > 0)
                                    Logger.LogInformation($"JobState set to Done for TrxId:{transactionId}.");
                            }
                            return;
                        }


                        if (groupPaymentTransaction.RetryCount >= _options.Job.GroupPayment.MaxTryCount || groupPaymentTransaction.CreateDateTime.Add(_options.Job.GroupPayment.MaxJobDurationTime) < DateTime.Now)
                        {
                            Logger.LogWarning($"Trx: {transactionId},reached to max allowed try count or time");
                            return;
                        }
                        if (groupPaymentTransaction != null)
                        {
                            bool downloadResult = false;
                            bool GroupPaymentProcedureResult = false;
                            bool InitGroupPaymentSqlLoaderResult = false;
                            bool AddGroupPaymentInfoResult = false;
                            groupPaymentTransaction.DestinationFilePath = _options.Job.GroupPayment.DestinationPath + @"/" + groupPaymentTransaction.TransactionId + @"/" + groupPaymentTransaction.FileName;



                            Logger.LogInformation($"OsDesc: {RuntimeInformation.OSDescription}");
                            Logger.LogInformation($"OsArch: {RuntimeInformation.OSArchitecture.ToString()}");
                            Logger.LogInformation($"Osplatform: {RuntimeInformation.IsOSPlatform(OSPlatform.Linux)}");
                            Logger.LogInformation($"osVer: {Environment.OSVersion.Platform.ToString()}");


                            if (groupPaymentTransaction.ProgressState == ProgressState.Init)
                                downloadResult = await ReadFromFtpAndWrite(groupPaymentTransaction, DataContext);

                            if (downloadResult || groupPaymentTransaction.ProgressState == ProgressState.Downloaded)
                                InitGroupPaymentSqlLoaderResult = await InitGroupPaymentSqlLoader(groupPaymentTransaction, DataContext);

                            if (InitGroupPaymentSqlLoaderResult || groupPaymentTransaction.ProgressState == ProgressState.Loaded)
                                GroupPaymentProcedureResult = await GroupPaymentProcedures(groupPaymentTransaction, DataContext);

                            if (GroupPaymentProcedureResult || groupPaymentTransaction.ProgressState == ProgressState.InfoInserted)
                                AddGroupPaymentInfoResult = await AddGroupPaymentInfo(groupPaymentTransaction, DataContext);

                            if (AddGroupPaymentInfoResult || groupPaymentTransaction.ProgressState == ProgressState.Ready)
                                groupPaymentTransaction.JobState = GroupPymentJobState.Done;

                            else
                                if (groupPaymentTransaction.JobState == GroupPymentJobState.Active)
                            {
                                groupPaymentTransaction.RetryCount++;

                                var result = await DataContext.SaveChangesAsync() > 0;

                            }

                        }
                        else
                            Logger.LogWarning($"GroupPaymentTransaction with TId-{transactionId} - not found");

                    }
                    catch (Exception ex)
                    {
                        DataContext.ChangeTracker.Clear();
                        Logger.LogError(ex, "Handle groupPayment exc");
                    }
                }
            }
        }

        #region Private methods

        private async Task<string> GetLine(TextReader reader)
        {
            try
            {
                return await reader?.ReadLineAsync();
            }
            catch
            {
                return null;
            }
        }
        public async Task<bool> ReadFromFtpAndWrite(GroupPaymentTransaction groupPaymentTransaction, TransactionsContext DataContext)
        {
            var watcher = new Stopwatch();
            watcher.Start();
            try
            {
                var dir = _options.Job.GroupPayment.DestinationPath + @"/" + groupPaymentTransaction.TransactionId;
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                if (File.Exists(groupPaymentTransaction.DestinationFilePath))
                    File.Delete(groupPaymentTransaction.DestinationFilePath);

                var userName = _options.Job.GroupPayment.UserName;
                var password = _options.Job.GroupPayment.Password;
                var baseUrl = _options.Job.GroupPayment.SftpUrl;
                int port = _options.Job.GroupPayment.SftpPort;
                //FtpWebRequest ftpReader = (FtpWebRequest)(WebRequest.Create(groupPaymentTransaction.SourceFilePath));
                //ftpReader.Credentials = new NetworkCredential(userName, password);
                //ftpReader.KeepAlive = true;
                //ftpReader.UseBinary = true;
                //ftpReader.Method = WebRequestMethods.Ftp.DownloadFile;

                var sftpClient = new SftpClient(baseUrl, port, userName, password);
                sftpClient.Connect();

                // var path = $"{sftpClient.WorkingDirectory}/{dir}";
                using FileStream fs = File.Create(groupPaymentTransaction.DestinationFilePath);
                using var sr = new StreamWriter(fs);
                // using (Stream requestStream = ftpReader.GetResponse().GetResponseStream())
                using (Stream requestStream = sftpClient.OpenRead(groupPaymentTransaction.SourceFilePath))
                // using (Stream requestStream = new MemoryStream())
                {
                    // await sftpClient.DownloadAsync(groupPaymentTransaction.SourceFilePath, requestStream);
                    using (TextReader tmpReader = new StreamReader(requestStream))
                    {
                        string line;
                        while ((line = await GetLine(tmpReader)) != null)
                        {
                            sr.WriteLine(line);
                        }
                    }
                }


                var checksum = MD5FileHasher.MD5HashFile(groupPaymentTransaction.TransactionId);

                groupPaymentTransaction.ProgressState = ProgressState.Downloaded;
                groupPaymentTransaction.Checksum = checksum;
                var saveChangeResult = await DataContext.SaveChangesAsync() > 0;

                if (saveChangeResult)
                {
                    Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId}, ProgressState updated.");
                    Logger.LogInformation($"GroupPaymentDownloadFtp Response: true");

                    Logger.LogInformation($"GroupPaymentDownloadFtp finished ResTime:{watcher.ElapsedMilliseconds}ms ");
                    watcher.Stop();

                    return true;
                }
                else
                {
                    Logger.LogError($@"TrxId {groupPaymentTransaction.TransactionId}, ProgressState update failed!");
                    groupPaymentTransaction.ProgressState = ProgressState.Init;

                    Logger.LogInformation($"GroupPaymentDownloadFtp finished ResTime:{watcher.ElapsedMilliseconds}ms ");
                    watcher.Stop();

                    return false;
                }

            }
            catch (Exception ex)
            {
                Logger.LogError(ex, ex.Message);
                Logger.LogInformation($"GroupPaymentDownloadFtp failed: false");
                groupPaymentTransaction.ProgressState = ProgressState.Init;
                watcher.Stop();
                Logger.LogError(ex, $"GroupPaymentDownloadFtp - Error . ResTime:{watcher.ElapsedMilliseconds}ms");

                return false;
            }

        }

        private async Task<bool> InitGroupPaymentSqlLoader(GroupPaymentTransaction groupPaymentTransaction, TransactionsContext DataContext)
        {
            var watcher = new Stopwatch();
            watcher.Start();
            bool result;
            var lineCount = groupPaymentTransaction.LineCount - groupPaymentTransaction.ErrorCount;
            string errorfileAddress;
            string ctlAddress;
            string logFileAddress;
            errorfileAddress = _options.Job.GroupPayment.DestinationPath + "/" + groupPaymentTransaction.TransactionId + "/" + groupPaymentTransaction.FileName.Replace(".txt", "") + "-error.txt";
            ctlAddress = _options.Job.GroupPayment.DestinationPath + "/" + groupPaymentTransaction.TransactionId + "/" + groupPaymentTransaction.TransactionId + ".ctl";
            logFileAddress = _options.Job.GroupPayment.DestinationPath + "/" + groupPaymentTransaction.TransactionId + "/" + groupPaymentTransaction.TransactionId + ".log";
            try
            {
                Logger.LogInformation($"Try to get CoreGroupPayment table Count before sqlLoader execution with trxId: {groupPaymentTransaction.TransactionId}");

                var res = await GetCoreGroupPaymentTableCount(groupPaymentTransaction);

                if (!res.IsSuccess || string.IsNullOrEmpty(res.Body))
                {
                    Logger.LogInformation($"Failed to execute sqlLoader because cannot get CoreGroupPaymentTableCount. result:{res.ToSafeJson()}");
                    return false;
                }

                var totalCount = double.Parse(res.Body);
                if (totalCount != 0 && totalCount == lineCount)
                {
                    Logger.LogInformation($"Do not need to execute sqlLoader.Inserted before. result:{res.ToSafeJson()}");
                    groupPaymentTransaction.ProgressState = ProgressState.Loaded;

                    if (await DataContext.SaveChangesAsync() > 0)
                    {
                        Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId}, ProgressState updated.");
                        return true;
                    }
                    else
                    {
                        groupPaymentTransaction.ProgressState = ProgressState.Downloaded;
                        Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId}, ProgressState update failed.");
                        return false;
                    }
                }
                else if (totalCount != 0 && (totalCount != lineCount || File.Exists(errorfileAddress)))
                {
                    await WriteErrorFileLogAndExitJob(groupPaymentTransaction, DataContext, errorfileAddress, totalCount);
                    return false;
                }

                if (!File.Exists(groupPaymentTransaction.DestinationFilePath))
                {
                    Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId}, File not exist.");
                    groupPaymentTransaction.ProgressState = ProgressState.Init;

                    if (await DataContext.SaveChangesAsync() > 0)
                    {
                        Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId}, ProgressState updated.");
                    }
                    else
                    {
                        groupPaymentTransaction.ProgressState = ProgressState.Downloaded;
                        Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId}, ProgressState update failed.");
                    }
                    return false;
                }
                Logger.LogInformation($"Try to execute sqlLoader with trxId: {groupPaymentTransaction.TransactionId}");

                string ctl = $@"OPTIONS ( ERRORS=100000000, ROWS=100000000,DISCARDMAX=100000000 , DIRECT=TRUE)
                                LOAD DATA
                                characterset UTF8
                                APPEND
                                INTO TABLE ""T_GROUPPAYMENT""
                                APPEND
                                FIELDS TERMINATED BY '#'
                                TRAILING NULLCOLS
                                (C_ROWNUMBER,
                                C_AMOUNT,
                                C_IBAN,
                                C_DATE,
                                C_BILLNUMBER,
                                C_RECEIVERFULLNAME ,
                                C_COMMENT,
                                C_ENDOFLINE constant ""+"",
                                C_FILENAME constant ""{groupPaymentTransaction.TransactionId}"",
                                C_ORIGINALFILENAME constant ""{groupPaymentTransaction.TransactionId}""
                               {AddOptionalColumn()})";

                Process process;


                if (!File.Exists(ctlAddress))
                    File.WriteAllText(ctlAddress, ctl);

                int exitCode = 0;
                string output = string.Empty;
                string error = string.Empty;


                if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))//_options.Job.GroupPayment.Os.ToLower() == "linux")
                {
                    string command = $@"{_options.Job.GroupPayment.DatabaseAddress} control={ctlAddress} log={logFileAddress} DATA={groupPaymentTransaction.DestinationFilePath} bad={errorfileAddress}";
                    Logger.LogInformation($"OS is :{Environment.OSVersion.Platform.ToString()}. Sql loader command is: {command}");
                    var processInfo = new ProcessStartInfo("sqlldr", command.Replace('"', '\"'))
                    {
                        CreateNoWindow = _options.Job.GroupPayment.BulkInsertConfigurations.CreateNoWindow,
                        UseShellExecute = _options.Job.GroupPayment.BulkInsertConfigurations.UseShellExecute,
                        RedirectStandardError = _options.Job.GroupPayment.BulkInsertConfigurations.RedirectStandardError,
                        RedirectStandardOutput = _options.Job.GroupPayment.BulkInsertConfigurations.RedirectStandardOutput,
                        WindowStyle = ProcessWindowStyle.Hidden,
                    };
                    process = System.Diagnostics.Process.Start(processInfo);
                    process.WaitForExit(_options.Job.GroupPayment.BulkInsertConfigurations.WaitTime);
                    exitCode = process.ExitCode;
                    output = process.StandardOutput.ReadToEnd();
                    error = process.StandardError.ReadToEnd();
                }
                else
                {
                    string command = "sqlldr " + $@"{_options.Job.GroupPayment.DatabaseAddress} control=""{ctlAddress}"" log=""{logFileAddress}"" DATA=""{groupPaymentTransaction.DestinationFilePath}"" bad=""{errorfileAddress}""";
                    Logger.LogInformation($"OS is :{Environment.OSVersion.Platform.ToString()}. Sql loader command is: {command}");
                    var processInfo = new ProcessStartInfo("cmd.exe", "/c " + command + " & exit")
                    {
                        CreateNoWindow = _options.Job.GroupPayment.BulkInsertConfigurations.CreateNoWindow,
                        UseShellExecute = _options.Job.GroupPayment.BulkInsertConfigurations.UseShellExecute,
                        // *** Redirect the output ***
                        RedirectStandardError = _options.Job.GroupPayment.BulkInsertConfigurations.RedirectStandardError,
                        RedirectStandardOutput = _options.Job.GroupPayment.BulkInsertConfigurations.RedirectStandardOutput,
                        WindowStyle = ProcessWindowStyle.Hidden,


                    };
                    process = System.Diagnostics.Process.Start(processInfo);
                    process.WaitForExit(_options.Job.GroupPayment.BulkInsertConfigurations.WaitTime);
                    exitCode = process.ExitCode;
                    output = process.StandardOutput.ReadToEnd();
                    error = process.StandardError.ReadToEnd();

                }
                Logger.LogInformation($"ProcessResult:{exitCode},output:{output}, error: {error}");
                if (_options.Job.GroupPayment.StandardProccessFailedCodes.Contains(exitCode))
                    return false;

                var GroupPaymentTableCountRes = await GetCoreGroupPaymentTableCount(groupPaymentTransaction);
                Logger.LogInformation($"CoreGroupPaymentTableCount result is: {GroupPaymentTableCountRes.ToSafeJson()}");

                if (GroupPaymentTableCountRes.IsSuccess && !string.IsNullOrEmpty(GroupPaymentTableCountRes.Body) && double.Parse(GroupPaymentTableCountRes.Body) > 0)
                {
                    var totalCountInserted = double.Parse(GroupPaymentTableCountRes.Body);
                    if (totalCountInserted == lineCount && !File.Exists(errorfileAddress))
                    {
                        Logger.LogInformation("ProcessSucceded");
                        result = true;

                        groupPaymentTransaction.ProgressState = ProgressState.Loaded;

                        if (await DataContext.SaveChangesAsync() > 0)
                        {
                            Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId}, ProgressState updated.");
                        }
                        else
                        {
                            result = false;
                            groupPaymentTransaction.ProgressState = ProgressState.Downloaded;
                            Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId}, ProgressState update failed.");
                        }
                    }
                    else
                    {
                        Logger.LogWarning("ProcessFailed.CheckSqlLoader");
                        await WriteErrorFileLogAndExitJob(groupPaymentTransaction, DataContext, errorfileAddress, totalCountInserted);
                        result = false;
                    }

                }
                else
                {
                    //CAUTION : RETRY NOT IN ALL FALIED
                    Logger.LogWarning("ProcessFailed.CheckSqlLoader");
                    await WriteErrorFileLogAndExitJob(groupPaymentTransaction, DataContext, errorfileAddress);

                    result = false;
                }
            }
            catch (Exception ex)
            {
                await WriteErrorFileLogAndExitJob(groupPaymentTransaction, DataContext, errorfileAddress);
                Logger.LogError(ex, "SqlLoaderStepExc");
                groupPaymentTransaction.ProgressState = ProgressState.Downloaded;
                watcher.Stop();
                Logger.LogError(ex, $"GroupPaymentSqlLoader - Error . ResTime:{watcher.ElapsedMilliseconds}ms");
                result = false;
            }
            Logger.LogInformation($"GroupPaymentSqlLoader finished ResTime:{watcher.ElapsedMilliseconds}ms ");
            watcher.Stop();
            return result;
        }

        private string AddOptionalColumn()
        {
            var bankList = _options.Job.GroupPayment.BankList.ToLower().Split(',');
            var bankName = _options.Job.GroupPayment.BankName.ToLower();
            if (bankList.Any(x => x == bankName))
                return ",C_CAUSETYPE ";
            return "";
        }

        private async Task<bool> WriteErrorFileLogAndExitJob(GroupPaymentTransaction groupPaymentTransaction, TransactionsContext DataContext, string errorfileAddress, double? totalCountInserted = null)
        {
            bool result = false;
            if (File.Exists(errorfileAddress))
            {
                string errorText = File.ReadAllText(errorfileAddress, Encoding.UTF8);
                Logger.LogError(errorText, "SqlLoaderStepExc");
            }
            var lineCount = groupPaymentTransaction.LineCount - groupPaymentTransaction.ErrorCount;
            if (File.Exists(errorfileAddress) && (totalCountInserted != null && totalCountInserted > 0 && lineCount != totalCountInserted))
            {
                groupPaymentTransaction.JobState = GroupPymentJobState.Failed;
                var transaction = await DataContext.Transactions.FirstOrDefaultAsync(a => a.TransactionId == groupPaymentTransaction.TransactionId);
                transaction.State = TransactionState.Failed;
                if (await DataContext.SaveChangesAsync() > 0)
                {
                    Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId}, JobState updated to Failed.");
                    result = true;
                }
                else
                    Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId},Failed to update JobState.");
            }
            return result;
        }


        private async Task<IQueueResponseModel> GetCoreGroupPaymentTableCount(GroupPaymentTransaction groupPaymentTransaction)
        {
            IQueueResponseModel res = new QueueResponseModel();
            try
            {
                Logger.LogInformation($"Start Select Result  t_grouppayment");
                var query = DbRequestModel.Create(
                                                     requestId: groupPaymentTransaction.RequestId,
                                                     connectionName: "CoreDB",
                                                     timeOut: _options.Job.GroupPayment.ConnectionTimeOut,
                                                     commandText: $"select Count(c_filename) as rowsCount  from t_grouppayment where c_filename = '{groupPaymentTransaction.TransactionId}'",
                                                     maxRetryCount: _options.Job.GroupPayment.ExecuteQueryMaxRetryCount,
                                                     parameters: null,
                                                     commandOperator: DbCommandOperator.ExecuteScalarAsync,
                                                     useSingletonConnection: _options.Job.GroupPayment.UseSingletonConnection,
                                                     dbKind: DbKind.Oracle,
                                                    commandType: CommandType.Text,
                                                     paramList: null
                                                    );

                res = await _dataBaseEngineHandler.ComputeAsync(query);

                Logger.LogInformation($"Select Result of t_grouppayment is: {res.ToJson()}");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, ex.Message);
            }
            return res;
        }

        private async Task<IQueueResponseModel> GetT_GroupPaymentInfoTableCount(GroupPaymentTransaction groupPaymentTransaction)
        {
            IQueueResponseModel res = new QueueResponseModel();
            try
            {
                Logger.LogInformation($"Start Select Result  t_grouppaymentinfo");
                var query = DbRequestModel.Create(
                                                     requestId: groupPaymentTransaction.RequestId,
                                                     connectionName: "CoreDB",
                                                     timeOut: _options.Job.GroupPayment.ConnectionTimeOut,
                                                     commandText: $"select Count(c_filename) as rowsCount  from T_GROUPPAYMENTINFO where c_filename = '{groupPaymentTransaction.TransactionId}'",
                                                     maxRetryCount: _options.Job.GroupPayment.ExecuteQueryMaxRetryCount,
                                                     parameters: null,
                                                     commandOperator: DbCommandOperator.ExecuteScalarAsync,
                                                     useSingletonConnection: _options.Job.GroupPayment.UseSingletonConnection,
                                                     dbKind: DbKind.Oracle,
                                                    commandType: CommandType.Text,
                                                     paramList: null
                                                    );

                res = await _dataBaseEngineHandler.ComputeAsync(query);

                Logger.LogInformation($"Select Result of t_grouppaymentinfo is: {res.ToJson()}");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, ex.Message);
            }
            return res;
        }

        private async Task<bool> GroupPaymentProcedures(GroupPaymentTransaction groupPaymentTransaction, TransactionsContext DataContext)
        {
            var watcher = new Stopwatch();
            watcher.Start();
            try
            {
                Logger.LogInformation($"Try to Execute GpProcedures.TrxId: {groupPaymentTransaction.TransactionId}");

                Dictionary<string, object> ParamList = new Dictionary<string, object>();
                ParamList.Add("TransactionId", groupPaymentTransaction.TransactionId);
                var query = DbRequestModel.Create(
                             requestId: groupPaymentTransaction.RequestId,
                             connectionName: "CoreDB",
                             timeOut: _options.Job.GroupPayment.ConnectionTimeOut,
                             commandText: "",
                             maxRetryCount: _options.Job.GroupPayment.ExecuteQueryMaxRetryCount,
                             parameters: ParamList,
                             commandOperator: DbCommandOperator.ExecuteAsync,
                             useSingletonConnection: _options.Job.GroupPayment.UseSingletonConnection,
                             dbKind: DbKind.Oracle,
                            commandType: CommandType.Text,
                             paramList: null
                            );

                if (groupPaymentTransaction.ThresholdAmount != null)
                {
                    ParamList.Add("ThresholdAmount", groupPaymentTransaction.ThresholdAmount);
                    query.CommandText = $"BEGIN GroupPaymentProcedures(:TransactionId,:ThresholdAmount); END;";
                }
                else
                    query.CommandText = $"BEGIN GroupPaymentProcedures(:TransactionId); END;";



                var res = await _dataBaseEngineHandler.ComputeAsync(query);

                Logger.LogInformation($"GroupPaymentProcedures executed. res: {res.ToJson()}");
                if (res.IsSuccess)
                {
                    groupPaymentTransaction.ProgressState = ProgressState.InfoInserted;
                    if (await DataContext.SaveChangesAsync() > 0)
                        Logger.LogInformation($@"TrxId: {groupPaymentTransaction.TransactionId}, ProgressState updated.");

                    else
                    {
                        Logger.LogInformation($@"TrxId: {groupPaymentTransaction.TransactionId}, ProgressState update failed.");
                        groupPaymentTransaction.ProgressState = ProgressState.Loaded;
                        return false;
                    }
                }
                Logger.LogInformation($"GroupPaymentProcedures finished ResTime:{watcher.ElapsedMilliseconds}ms ");
                watcher.Stop();
                return res.IsSuccess;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "GroupPaymentProceduresExc");
                groupPaymentTransaction.ProgressState = ProgressState.Loaded;

                watcher.Stop();
                Logger.LogError(ex, $"GroupPaymentProcedures - Error . ResTime:{watcher.ElapsedMilliseconds}ms");

                return false;
            }
        }

        private async Task<bool> AddGroupPaymentInfo(GroupPaymentTransaction groupPaymentTransaction, TransactionsContext DataContext)
        {
            var watcher = new Stopwatch();
            watcher.Start();
            try
            {
                Logger.LogInformation($"Try to get T_GROUPPAYMENTINFO table Count before insertion with trxId: {groupPaymentTransaction.TransactionId}");

                var groupPaymentInfoTableCount = await GetT_GroupPaymentInfoTableCount(groupPaymentTransaction);

                if (!groupPaymentInfoTableCount.IsSuccess || string.IsNullOrEmpty(groupPaymentInfoTableCount.Body))
                {
                    Logger.LogInformation($"cannot get T_GROUPPAYMENTINFOTableCount. result:{groupPaymentInfoTableCount.ToSafeJson()}");
                    return false;
                }

                var totalCount = double.Parse(groupPaymentInfoTableCount.Body);
                if (totalCount > 0)
                {
                    Logger.LogInformation($"Do not need to insert T_GROUPPAYMENTINFO.Inserted before. result:{groupPaymentInfoTableCount.ToSafeJson()}");
                    groupPaymentTransaction.ProgressState = ProgressState.Ready;

                    if (await DataContext.SaveChangesAsync() > 0)
                    {
                        Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId}, ProgressState updated.");
                        return true;
                    }
                    else
                    {
                        groupPaymentTransaction.ProgressState = ProgressState.InfoInserted;
                        Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId}, ProgressState update failed.");
                        return false;
                    }

                }

                Dictionary<string, object> ParamList = new Dictionary<string, object>();
                ParamList.Add("TransactionId", groupPaymentTransaction.TransactionId);
                ParamList.Add("CustomerNumber", groupPaymentTransaction.CustomerNumber);
                ParamList.Add("PersonnelCode", _options.Job.GroupPayment.PersonnelCode);
                ParamList.Add("IpAddress", _options.Job.GroupPayment.IpAddress);
                ParamList.Add("Checksum", groupPaymentTransaction.Checksum);
                var bankList = _options.Job.GroupPayment.BankList.ToLower().Split(',');
                var bankName = _options.Job.GroupPayment.BankName.ToLower();
                if (bankList.Any(x => x == bankName))
                {
                    ParamList.Add("BillNumber", groupPaymentTransaction.Billnumber);
                    ParamList.Add("Description", groupPaymentTransaction.Description);
                }

                Logger.LogInformation($"try to execute group_payment_info.trxId: {groupPaymentTransaction.TransactionId}");
                var query = DbRequestModel.Create(
                                    requestId: groupPaymentTransaction.RequestId,
                                    connectionName: "CoreDB",
                                    timeOut: _options.Job.GroupPayment.ConnectionTimeOut,
                                    commandText: GetGroupPaymentInfoCommandText(),
                                    maxRetryCount: _options.Job.GroupPayment.ExecuteQueryMaxRetryCount,
                                    parameters: ParamList,
                                    commandOperator: DbCommandOperator.ExecuteAsync,
                                    useSingletonConnection: _options.Job.GroupPayment.UseSingletonConnection,
                                    dbKind: DbKind.Oracle,
                                   commandType: CommandType.Text,
                                   paramList: null
                                   );

                var res = await _dataBaseEngineHandler.ComputeAsync(query);

                Logger.LogInformation($"T_GROUPPAYMENTINFO Inserted. res: {res.ToJson()}");

                if (res.IsSuccess)
                {
                    groupPaymentTransaction.ProgressState = ProgressState.Ready;

                    if (await DataContext.SaveChangesAsync() > 0)
                        Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId}, ProgressState updated.");
                    else
                    {
                        Logger.LogInformation($@"TrxId {groupPaymentTransaction.TransactionId}, ProgressState update failed.");
                        groupPaymentTransaction.ProgressState = ProgressState.InfoInserted;
                        return false;
                    }
                }
                Logger.LogInformation($"InsertGroupPaymentInfo finished ResTime:{watcher.ElapsedMilliseconds}ms ");
                watcher.Stop();
                return res.IsSuccess;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "InsertGroupPaymentInfo");
                groupPaymentTransaction.ProgressState = ProgressState.InfoInserted;

                watcher.Stop();
                Logger.LogError(ex, $"InsertGroupPaymentInfo - Error . ResTime:{watcher.ElapsedMilliseconds}ms");

                return false;
            }

        }

        private string GetGroupPaymentInfoCommandText()
        {
            var bankList = _options.Job.GroupPayment.BankList.ToLower().Split(',');
            var bankName = _options.Job.GroupPayment.BankName.ToLower();
            if (bankList.Any(x => x == bankName))
                return $@"BEGIN INSERT INTO T_GROUPPAYMENTINFO(id, C_VERSION,C_ACTIVE, C_ENABLE,C_MANUALID,C_FILENAME, C_CREATIONDATE,C_LASTUPDATEDATE, C_ERRORMESSAGE,C_STATE,C_CUSTOMERNUMBER,C_BRANCH,C_PERSONNELCODE,C_PERSONNELFULLNAME,C_IPADDRESS,C_ORIGINALFILENAME,C_GROUPPAYMENTTYPE,C_SOURCEDEPOSITNUMBER,C_PAYMENTTYPE,C_RETURNDEPOSITNUMBER,C_SOURCEDEPOSITCOMMISSION,C_DISCOUNTPERCENT,C_CHECKSUM,C_RECORDCOUNT,C_SMSDESCRIPTION,C_BLOCKMORTGAGEAMOUNT,C_UNBLOCKIDENTIFIER,C_DESTINATIONDEPOSITNUMBER,C_ISACCOUNT,C_BILLNUMBER,C_DESCRIPTION) VALUES(HIBERNATE_SEQUENCE.NEXTVAL,'0',null,null,null,:TransactionId, TO_CHAR(systimestamp, 'YYYY/MM/DD-HH:MI.SS.FF3','nls_calendar=persian'),TO_CHAR(systimestamp, 'YYYY/MM/DD-HH:MI.SS.FF3','nls_calendar=persian'),null,(select cat.id from T_CONSTANTCATEGORYELEMENT cons inner JOIN T_CATEGORYELEMENT cat on cons.id = cat.id where cons.C_CODE = 'GROUP_PAYMENT_WAITING_STATE'),:CustomerNumber,(select branch.id from T_BRANCH branch inner JOIN T_BASEBRANCH base on branch.id = base.id where base.c_code = '{_options.Core.CurrentBranch}'),:PersonnelCode,(select (person.C_FIRSTNAME || ' ' || person.C_LASTNAME) as fullname from t_Personnel personnel inner JOIN t_Person person on personnel.id = person.id where personnel.C_PERSONNELCODE =:PersonnelCode),:IpAddress,null,(select cat.id from T_CONSTANTCATEGORYELEMENT cons inner JOIN T_CATEGORYELEMENT cat on cons.id = cat.id where cons.C_CODE = 'GROUP_PAYMENT_TYPE'),null,null,null,null,0,:Checksum,null,'EMPTY',null,null,null,null,:BillNumber,:Description);Commit; END;";
            else
                return $@"BEGIN INSERT INTO T_GROUPPAYMENTINFO(id, C_VERSION,C_ACTIVE, C_ENABLE,C_MANUALID,C_FILENAME, C_CREATIONDATE,C_LASTUPDATEDATE, C_ERRORMESSAGE,C_STATE,C_CUSTOMERNUMBER,C_BRANCH,C_PERSONNELCODE,C_PERSONNELFULLNAME,C_IPADDRESS,C_ORIGINALFILENAME,C_GROUPPAYMENTTYPE,C_SOURCEDEPOSITNUMBER,C_PAYMENTTYPE,C_RETURNDEPOSITNUMBER,C_SOURCEDEPOSITCOMMISSION,C_DISCOUNTPERCENT,C_CHECKSUM,C_RECORDCOUNT,C_SMSDESCRIPTION,C_BLOCKMORTGAGEAMOUNT,C_UNBLOCKIDENTIFIER,C_DESTINATIONDEPOSITNUMBER,C_ISACCOUNT) VALUES(HIBERNATE_SEQUENCE.NEXTVAL,'0',null,null,null,:TransactionId, TO_CHAR(systimestamp, 'YYYY/MM/DD-HH:MI.SS.FF3','nls_calendar=persian'),TO_CHAR(systimestamp, 'YYYY/MM/DD-HH:MI.SS.FF3','nls_calendar=persian'),null,(select cat.id from T_CONSTANTCATEGORYELEMENT cons inner JOIN T_CATEGORYELEMENT cat on cons.id = cat.id where cons.C_CODE = 'GROUP_PAYMENT_WAITING_STATE'),:CustomerNumber,(select branch.id from T_BRANCH branch inner JOIN T_BASEBRANCH base on branch.id = base.id where base.c_code = '{_options.Core.CurrentBranch}'),:PersonnelCode,(select (person.C_FIRSTNAME || ' ' || person.C_LASTNAME) as fullname from t_Personnel personnel inner JOIN t_Person person on personnel.id = person.id where personnel.C_PERSONNELCODE =:PersonnelCode),:IpAddress,null,(select cat.id from T_CONSTANTCATEGORYELEMENT cons inner JOIN T_CATEGORYELEMENT cat on cons.id = cat.id where cons.C_CODE = 'GROUP_PAYMENT_TYPE'),null,null,null,null,0,:Checksum,null,'EMPTY',null,null,null,null);Commit; END;";
        }
        #endregion
    }
}

