using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Microsoft.Extensions.Configuration;
using Oracle.ManagedDataAccess.Client;
using SiaghEsbCall.Models;
using Newtonsoft.Json;
using System.Text;
using System.Data;
using Dapper;
using SiaghEsbCall.Models.ResultModels;


public static class Program
{
    private static HttpClient _httpClient;
    static async Task Main(string[] args)
    {
        var basePath = AppContext.BaseDirectory;
        IConfigurationRoot config = new ConfigurationBuilder().SetBasePath(basePath).AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).Build();

        string privateKey = config["PrivateKey"];
        string apiKey = config["ApiKey"];
        string filePath = config["FilePath"];

        string content = File.ReadAllText(filePath, Encoding.UTF8);

        var headers = new Dictionary<string, string>
        {
            { "ApiKey", apiKey },
            { "Accept-version" , "7" }
        };

        if (!Directory.Exists(config["LogFolder"]))
            Directory.CreateDirectory(config["LogFolder"]);

        var logPath = Path.Combine(config["LogFolder"], config["LogFileName"]);

        try
        {
            #region Samat

            var isActiveSamat = config["isActiveSamat"].ToSafeBool();
            if (isActiveSamat)
            {                
                string samatSuccessFilePath = config["SamatSuccessRequestFileName"];
                string samatUnsuccessFilePath = config["SamatUnsuccessRequestFileName"];
                string samatUrl = config["SamatUrl"];

                var context = content.Trim().Replace("\r\n", "").Split(',', StringSplitOptions.RemoveEmptyEntries);

                foreach (var item in context)
                {
                    var detail = item.Trim().Split(":");

                    var list = new
                    {
                        EstlmId = detail[0],
                        CstmrShenase = detail[1],
                        CstmrType = detail[2],
                    };

                    string samatBody = JsonConvert.SerializeObject(list);
                    File.AppendAllText(logPath, $"{DateTime.Now} --- samat Body Is: {samatBody.ToSafeJson()}" + Environment.NewLine);

                    var samatResult = await SendAsync(headers, samatBody, $"{Guid.NewGuid().ToString().Replace("-", "")}", samatUrl, logPath);
                    File.AppendAllText(logPath, $"{DateTime.Now} --- samat Result Is: {samatResult.ToSafeJson()}" + Environment.NewLine);

                    var response = JsonConvert.DeserializeObject<SamatResult>(samatResult);

                    if (response?.ResultData != null && response.IsSuccess)
                    {
                        if (response.ResultData.EstelamAsliRows is null)
                        {
                            var newFilteredList = new NewResultEstelamAsli();
                            newFilteredList.RequestNum = detail[0];

                            File.AppendAllText(samatSuccessFilePath, newFilteredList.ToSafeJson() + "," + Environment.NewLine);

                            File.AppendAllText(logPath, $"{DateTime.Now} -------------- Success EstlmId : {detail[0]}! --------------" + Environment.NewLine);
                        }
                        else
                        {
                            var filteredList = response.ResultData.EstelamAsliRows?
                                                    .Where(x => x.RequestNum == detail[0]).FirstOrDefault();

                            if (filteredList is null)
                            {
                                var newFilteredList = new NewResultEstelamAsli();
                                newFilteredList.RequestNum = detail[0];
                                filteredList = newFilteredList;
                            }

                            File.AppendAllText(samatSuccessFilePath, filteredList.ToSafeJson() + "," + Environment.NewLine);

                            File.AppendAllText(logPath, $"{DateTime.Now} -------------- Success EstlmId : {detail[0]}! --------------" + Environment.NewLine);
                        }                                                
                    }
                    else
                    {
                        var unsuccess = $"{detail[0]}:{detail[1]}:{detail[2]},";
                        File.AppendAllText(samatUnsuccessFilePath, unsuccess);
                        File.AppendAllText(logPath, $"{DateTime.Now} --------------  Unsuccess EstlmId : {detail[0]}! --------------" + Environment.NewLine);
                    }
                }
            }

            #endregion

            #region Siagh

            var isActiveSiagh = config["isActiveSiagh"].ToSafeBool();
            if (isActiveSiagh)
            {
                string getBlockInfoUrl = config["GetBlockInfoUrl"];
                string unblockUrl = config["UnblockUrl"];
                var context = content.Split(':');
                foreach (var item in context)
                {
                    var data = item.Split(',');

                    var letterCause = config["LetterCause"];
                    var organization = data[0];
                    var iban = data[1];
                    var letterNumber = data[2];
                    var blockLetterNumber = data[3];


                    var getBlockInfoBody = JsonConvert.SerializeObject(new { Offset = config["Offset"], Size = config["Size"], Iban = iban, BlockLetterNumber = blockLetterNumber });
                    File.AppendAllText(logPath, $"{DateTime.Now} --- GetBlockInfo Body Is: {getBlockInfoBody.ToSafeJson()}" + Environment.NewLine);

                    var blockInfoResult = await SendAsync(headers, getBlockInfoBody, $"{Guid.NewGuid().ToString().Replace("-", "")}", getBlockInfoUrl, logPath);
                    File.AppendAllText(logPath, $"{DateTime.Now} --- GetBlockInfo Result Is: {blockInfoResult.ToSafeJson()}" + Environment.NewLine);

                    var response = JsonConvert.DeserializeObject<SiaghResult>(blockInfoResult);

                    var parentItem = response.ResultData.Result
                                    .FirstOrDefault(r =>
                                        r.UnblockInfoList != null &&
                                        r.UnblockInfoList.Any(u =>
                                            string.Equals(u.UnblockInfoLetter?.CauseValue, letterCause, StringComparison.OrdinalIgnoreCase)
                                            && u.UnblockInfoLetter?.Number == letterNumber
                                            && u.UnblockInfoLetter?.Organization == organization
                                        )
                                    );

                    if (parentItem != null)
                    {
                        var unblockAmount = parentItem.UnblockAmount;
                        File.AppendAllText(logPath, $"{DateTime.Now} --- Found! unblockAmount = {unblockAmount}" + Environment.NewLine);

                        var letterTitle = config["LetterTitle"];
                        var currency = config["Currency"];
                        var dateNow = PersianDateTimeHelper.Now.ToString("yyyy/MM/dd");

                        var transactionId = $"{organization}/{iban}/{blockLetterNumber}/Unblock";
                        var trxId = GenerateTransactionIdBySpecialNumber(config["Client"], transactionId);

                        var podAccountBlock = PodAccountBlockUnblock.Set(currency, letterTitle, dateNow, letterCause);
                        var UnblockBody = OutputRequest.Create(organization, iban, letterNumber, blockLetterNumber, unblockAmount, podAccountBlock, trxId);

                        File.AppendAllText(logPath, $"{DateTime.Now} --- Unblock Body Is :{UnblockBody.ToSafeJson()}" + Environment.NewLine);

                        var unblockResult = await SendAsync(headers, UnblockBody.ToSafeJson(), $"{Guid.NewGuid().ToString().Replace("-", "")}", unblockUrl, logPath);
                        File.AppendAllText(logPath, $"{DateTime.Now} --- Unblock Result Is :{unblockResult.ToSafeJson()}" + Environment.NewLine);
                    }
                    else
                    {
                        File.AppendAllText(logPath, $"{DateTime.Now} --- No match found letter number :{letterNumber}" + Environment.NewLine);
                    }

                }
            }

            #endregion

            #region Pol

            var isActivePol = config["isActivePol"].ToSafeBool();
            if (isActivePol)
            {
                string polInquiryUrl = config["PolInquiryUrl"];
                var context = content.Split(',');

                foreach (var item in context)
                {
                    var polDebtorTransactionReportBody = JsonConvert.SerializeObject(new { PaymentOrderIdentity = item.Trim() });
                    File.AppendAllText(logPath, $"{DateTime.Now} --- PolDebtorTransactionReport Body Is: {polDebtorTransactionReportBody.ToSafeJson()}" + Environment.NewLine);

                    var polDebtorResult = await SendAsync(headers, polDebtorTransactionReportBody, $"{Guid.NewGuid().ToString().Replace("-", "")}", polInquiryUrl, logPath);
                    File.AppendAllText(logPath, $"{DateTime.Now} --- PolDebtorTransactionReport Result Is: {polDebtorResult.ToSafeJson()}" + Environment.NewLine);

                    var response = JsonConvert.DeserializeObject<PolResult>(polDebtorResult);

                    if (response != null)
                    {
                        var state = response.ResultData?.Transactions?.FirstOrDefault()?.State;

                        File.AppendAllText(logPath, $"{DateTime.Now} --- Found polDebtor TrxId = {item.Trim()}" + Environment.NewLine);

                        var connectionString = config["ConnectionString"];
                        var unsuccessRsCodes = config["UnsuccessRsCodes"].Split(",");

                        using IDbConnection db = new OracleConnection(connectionString);

                        try
                        {
                            db.Open();

                            var commandTxt = @$" BEGIN 
                                            UPDATE TRANSACTION.TRANSACTIONS
                                            SET STATE =:STATE, UPDATEDDATETIME = (SELECT SYSDATE FROM DUAL)
                                            WHERE TRANSACTIONID = :trxId;

                                            INSERT INTO TRANSACTION.POLPAYMENTORDERTRANSACTIONS 
                                                    (
                                                        ID, ERRORCODE, IDENTIFIER, IDENTIFIERTYPE, CUSTOMERNUMBER, AMOUNT, DESTIBAN, TERMINALTYPE, DESCRIPTION, REFERENCENUMBER, PURPOSECODE, WITHOUTINQUIRY, 
                                                        CREDITORFULLNAME, PAYMENTID, EFFECTIVEDATE, INSERTDATE, TRANSACTIONID, ISSUCCESS, TRANSACTIONTYPE, REQUESTZONE, DESTINATIONZONE, RSCODE, MESSAGE,
                                                        CREATEDATETIME, REQUESTID, BASEDATETIME, ENDPOINTADDRESS, FLOWINDEX
                                                    ) 
                                                    VALUES 
                                                    (
                                                        TRANSACTION.POLPAYMENTORDERTRANSACTIONS_SEQ.NEXTVAL, :ERRORCODE, :IDENTIFIER, :IDENTIFIERTYPE, :CUSTOMERNUMBER, :AMOUNT, :DESTIBAN, :TERMINALTYPE, :DESCRIPTION,
                                                        :REFERENCENUMBER, :PURPOSECODE, :WITHOUTINQUIRY, :CREDITORFULLNAME, :PAYMENTID, :EFFECTIVEDATE, :INSERTDATE, :TRANSACTIONID, :ISSUCCESS, :TRANSACTIONTYPE,
                                                        :REQUESTZONE, :DESTINATIONZONE, :RSCODE, :MESSAGE, :CREATEDATETIME, :REQUESTID, :BASEDATETIME, :ENDPOINTADDRESS, :FLOWINDEX
                                                    );

                                            Commit; END;
                                            ";

                            if (state == 0)
                            {
                                var parameters = new
                                {
                                    STATE = 1,
                                    trxId = item.Trim(),
                                    ERRORCODE = "Success-General",
                                    IDENTIFIER = response.ResultData?.Transactions?.FirstOrDefault()?.IBAN,
                                    IDENTIFIERTYPE = "1",
                                    CUSTOMERNUMBER = response.ResultData?.Transactions?.FirstOrDefault()?.CustomerNumber,
                                    AMOUNT = response.ResultData?.Transactions?.FirstOrDefault()?.Amount,
                                    DESTIBAN = response.ResultData?.Transactions?.FirstOrDefault()?.DestIBAN,
                                    TERMINALTYPE = response.ResultData?.Transactions?.FirstOrDefault()?.TerminalType,
                                    DESCRIPTION = response.ResultData?.Transactions?.FirstOrDefault()?.Description,
                                    REFERENCENUMBER = response.ResultData?.Transactions?.FirstOrDefault()?.DestIBAN,
                                    PURPOSECODE = "",
                                    WITHOUTINQUIRY = "",
                                    CREDITORFULLNAME = response.ResultData?.Transactions?.FirstOrDefault()?.CreditorName,
                                    PAYMENTID = "",
                                    EFFECTIVEDATE = $"{response.ResultData?.Transactions?.FirstOrDefault()?.Date}-{response.ResultData?.Transactions?.FirstOrDefault()?.Time}",
                                    INSERTDATE = DateTime.Now,
                                    TRANSACTIONID = item.Trim(),
                                    ISSUCCESS = 1,
                                    TRANSACTIONTYPE = "10030",
                                    REQUESTZONE = "",
                                    DESTINATIONZONE = config["PolDestinationZone"],
                                    RSCODE = 1,
                                    MESSAGE = "عمليات با موفقيت انجام شد",
                                    CREATEDATETIME = DateTime.Now,
                                    REQUESTID = Guid.NewGuid().ToString().Replace("-", ""),
                                    BASEDATETIME = DateTime.Now,
                                    ENDPOINTADDRESS = config["PolEndpointAddress"],
                                    FLOWINDEX = 0
                                };

                                int rowsAffected = db.Execute(commandTxt, parameters);

                                File.AppendAllText(logPath, $"{DateTime.Now} -------------- inserted ***Success*** trxId : {item.Trim()}! --------------" + Environment.NewLine);
                            }
                            else if (state == 1 || state == 3)
                            {
                                var parameters = new
                                {
                                    STATE = 2,
                                    trxId = item.Trim(),
                                    ERRORCODE = "",
                                    IDENTIFIER = response.ResultData?.Transactions?.FirstOrDefault()?.IBAN,
                                    IDENTIFIERTYPE = "1",
                                    CUSTOMERNUMBER = response.ResultData?.Transactions?.FirstOrDefault()?.CustomerNumber,
                                    AMOUNT = response.ResultData?.Transactions?.FirstOrDefault()?.Amount,
                                    DESTIBAN = response.ResultData?.Transactions?.FirstOrDefault()?.DestIBAN,
                                    TERMINALTYPE = response.ResultData?.Transactions?.FirstOrDefault()?.TerminalType,
                                    DESCRIPTION = response.ResultData?.Transactions?.FirstOrDefault()?.Description,
                                    REFERENCENUMBER = response.ResultData?.Transactions?.FirstOrDefault()?.DestIBAN,
                                    PURPOSECODE = "",
                                    WITHOUTINQUIRY = "",
                                    CREDITORFULLNAME = response.ResultData?.Transactions?.FirstOrDefault()?.CreditorName,
                                    PAYMENTID = "",
                                    EFFECTIVEDATE = $"{response.ResultData?.Transactions?.FirstOrDefault()?.Date}-{response.ResultData?.Transactions?.FirstOrDefault()?.Time}",
                                    INSERTDATE = DateTime.Now,
                                    TRANSACTIONID = item.Trim(),
                                    ISSUCCESS = 0,
                                    TRANSACTIONTYPE = "10030",
                                    REQUESTZONE = "",
                                    DESTINATIONZONE = config["PolDestinationZone"],
                                    RSCODE = 0,
                                    MESSAGE = "",
                                    CREATEDATETIME = DateTime.Now,
                                    REQUESTID = Guid.NewGuid().ToString().Replace("-", ""),
                                    BASEDATETIME = DateTime.Now,
                                    ENDPOINTADDRESS = config["PolEndpointAddress"],
                                    FLOWINDEX = 0
                                };

                                int rowsAffected = db.Execute(commandTxt, parameters);
                                File.AppendAllText(logPath, $"{DateTime.Now} -------------- inserted ***Unsuccess*** trxId : {item.Trim()}! --------------" + Environment.NewLine);
                            }
                            else if (unsuccessRsCodes.Any(s => s.Equals(response.RsCode.ToString())))
                            {
                                commandTxt = @$"BEGIN 
                                                UPDATE TRANSACTION.TRANSACTIONS
                                                SET STATE =:STATE, UPDATEDDATETIME = (SELECT SYSDATE FROM DUAL)
                                                WHERE TRANSACTIONID = :trxId;                                           
                                                Commit; END;
                                            ";

                                var parameters = new
                                {
                                    STATE = 2,
                                    trxId = item.Trim()
                                };

                                int rowsAffected = db.Execute(commandTxt, parameters);
                                File.AppendAllText(logPath, $"{DateTime.Now} -------------- inserted ***Unsuccess*** trxId : {item.Trim()} With RsCode : {response.RsCode} --------------" + Environment.NewLine);
                            }
                            else
                                File.AppendAllText(logPath, $"{DateTime.Now} --------------  ***Skip*** trxId : {item.Trim()} With State : {state} --------------" + Environment.NewLine);
                        }
                        catch (Exception ex)
                        {
                            File.AppendAllText(logPath, $"{DateTime.Now} --------------  Error:{ex.Message}" + Environment.NewLine);
                            throw;
                        }
                    }
                    else
                    {
                        File.AppendAllText(logPath, $"{DateTime.Now} -------------- Not Found TrxId :{item.Trim()} --------------" + Environment.NewLine);
                    }
                }
            }

            #endregion

            #region Car

            var isActiveCar = config["isActiveCar"].ToSafeBool();
            if (isActiveCar)
            {
                string successFilePath = config["SuccessRequestFileName"];
                string unsuccessFilePath = config["UnsuccessRequestFileName"];
                string carUrl = config["CarUrl"];

                var context = content.Trim().Replace("\r\n", "").Split(',', StringSplitOptions.RemoveEmptyEntries);

                foreach (var item in context)
                {
                    var detail = item.Trim().Split("_");

                    var list = new List<object>
                                {
                                    new
                                    {
                                        Nationalcode = detail[0],
                                        Grade = detail[1],
                                        DateTime = detail[2],
                                        Status = detail[3]
                                    }
                                };

                    string carBody = JsonConvert.SerializeObject(list);
                    File.AppendAllText(logPath, $"{DateTime.Now} --- Car Body Is: {carBody.ToSafeJson()}" + Environment.NewLine);

                    var carResult = await SendAsync(headers, carBody, $"{Guid.NewGuid().ToString().Replace("-", "")}", carUrl, logPath);
                    File.AppendAllText(logPath, $"{DateTime.Now} --- Car Result Is: {carResult.ToSafeJson()}" + Environment.NewLine);

                    var response = JsonConvert.DeserializeObject<Result>(carResult);
                    if (response != null && response.IsSuccess)
                    {
                        var success = $"{detail[0]}_{detail[1]}_{detail[2]}_{detail[3]},";
                        File.AppendAllText(successFilePath, success);
                        File.AppendAllText(logPath, $"{DateTime.Now} --------------  Success Nationalcode : {detail[0]}! --------------" + Environment.NewLine);
                    }
                    else
                    {
                        var unsuccess = $"{detail[0]}_{detail[1]}_{detail[2]}_{detail[3]},";
                        File.AppendAllText(unsuccessFilePath, unsuccess);
                        File.AppendAllText(logPath, $"{DateTime.Now} --------------  Unsuccess Nationalcode : {detail[0]}! --------------" + Environment.NewLine);
                    }
                }
            }

            #endregion            

            File.AppendAllText(logPath, $"{DateTime.Now} ***************  End Process  ***************" + Environment.NewLine);
            Console.WriteLine("***************  End Process  ***************");
            Console.ReadLine();
        }
        catch (Exception ex)
        {
            File.AppendAllText(logPath, $"{DateTime.Now} - Error Is: {ex.Message}" + Environment.NewLine);
            throw;
        }
    }

    private static async Task<string> SendAsync(Dictionary<string, string> headers, string body, string rid, string url, string logPath)
    {
        try
        {
            using (_httpClient = new HttpClient())
            using (var httpRequest = CreateHttpRequest(headers, new Uri(url)))
            {
                if (httpRequest.Method != HttpMethod.Get)
                {
                    var byteArrayContent = new ByteArrayContent(Encoding.UTF8.GetBytes(body));
                    byteArrayContent.Headers.Add("Content-Type", "application/json");
                    byteArrayContent.Headers.Add("RequestGUID", rid);
                    httpRequest.Content = byteArrayContent;
                }

                var httpResponse = await _httpClient.SendAsync(httpRequest);
                var responseBody = await httpResponse.Content.ReadAsStringAsync();
                File.AppendAllText(logPath, $"{DateTime.Now} --- Header Is: {httpResponse.Headers.ToSafeJson()}" + Environment.NewLine);
                Console.WriteLine(responseBody);
                return responseBody;
            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    private static HttpRequestMessage CreateHttpRequest(Dictionary<string, string> headers, Uri uri)
    {
        var httpRequest = new HttpRequestMessage
        {
            Method = new HttpMethod("POST"),
            RequestUri = uri
        };

        headers.ToList().ForEach(a => { httpRequest.Headers.Add(a.Key, a.Value); });

        return httpRequest;

    }

    public static string GenerateTransactionIdBySpecialNumber(string client, string specialNumber)
    {
        string TrxId;

        var code = 'C' + client;
        var randomPart = specialNumber.Replace("-", "").Replace("_", "").Replace(".", "").Replace(":", "");
        TrxId = $"{code}-E{randomPart}-{("E" + code + randomPart).GetStringCheckSum()}";

        return TrxId;
    }
}
