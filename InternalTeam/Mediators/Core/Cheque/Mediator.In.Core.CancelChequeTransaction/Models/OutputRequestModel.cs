namespace Mediator.In.Core.CancelChequeTransaction.Models
{
    public class OutputRequest
    {
        /// <summary>
        /// OutputModels : ChequeType => chequeType , ChequeNumber => chequeNumber , OwnerBankCode => ownerBankCode,
        /// OutputModels : PayeeDepositNumber => payeeDepositNumber , TransferMoneyBillNumber => transferMoneyBillNumber,
        /// OutputModels : TransactionCode => transactionCode
        /// </summary>
        public static string Create(InputRequest inputRequest, string username, string password, string ip, string currentBranch )
        {
            string xml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""api-cancel-cheque-transaction"">
                                        <parameter key=""chequeType"" value=""{inputRequest.ChequeType}"" type=""constant""/>
                                        <parameter key=""chequeNumber"" value=""{inputRequest.ChequeNumber}"" type=""constant""/>
                                        <parameter key=""ownerBankCode"" value=""{inputRequest.OwnerBankCode}"" type=""constant""/>
                                        <parameter key=""payeeDepositNumber"" value=""{inputRequest.PayeeDepositNumber}"" type=""constant""/>
                                        <parameter key=""transferMoneyBillNumber"" value=""{inputRequest.TransferMoneyBillNumber}"" type=""constant""/>
                                        <parameter key=""transactionCode"" value=""{inputRequest.TransactionCode}"" type=""constant""/>
                                ";

            xml += @"</usecase>
                </usecases>
            </list>";

            return xml;
        }
    }
}