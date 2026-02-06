namespace Mediator.Dgt.Core.Cheque.PersistPodElectronicChequeBook.Models
{
    public class OutputRequest
    {
        public static string Create(InputRequest inputRequest,
            string username, string password, string ip, string currentBranch,
            string branchName, bool isSharedAccount, bool isMainCustomer, int shareOfAccount, bool isSignerReal)
        {
            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                        <list version=""2"">
                            <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                <usecase name=""persist-pod-electronic-cheque-book-request"">
                                    <parameter key=""depositNumber"" value=""{inputRequest.DepositNumber}"" type=""constant""/>
                                    <parameter key=""pageCount"" value=""{inputRequest.PageCount}"" type=""constant""/>
                                    <parameter key=""chequeBookTypeCode"" value=""{inputRequest.ChequeBookTypeCode}"" type=""constant""/>
                                    <parameter key=""bankCode"" value=""{inputRequest.BankCode}"" type=""constant""/>
                                    <parameter key=""branchCode"" value=""{inputRequest.BranchCode}"" type=""constant""/>
                                    <parameter key=""currencySwiftCode"" value=""{inputRequest.CurrencySwiftCode}"" type=""constant""/>
                                    <parameter key=""iban"" value=""{inputRequest.Iban}"" type=""constant""/>
                                    <parameter key=""branchName"" value=""{branchName}"" type=""constant""/>
                                    <parameter key=""isSharedAccount"" value=""{isSharedAccount}"" type=""constant""/>
                                    <parameter key=""accountOwnerCustomerNumber"" value=""{inputRequest.CustomerNumber}"" type=""constant""/>
                                    <parameter key=""signerCustomerNumber"" value=""{inputRequest.CustomerNumber}"" type=""constant""/>
                                    <parameter key=""depositOwnerAndSignerCustomerNumber"" value=""{inputRequest.CustomerNumber}"" type=""constant""/>
                                    <parameter key=""isMainCustomer"" value=""{isMainCustomer}"" type=""constant""/>
                                    <parameter key=""shareOfAccount"" value=""{shareOfAccount}"" type=""constant""/>
                                    <parameter key=""isSignerReal"" value=""{isSignerReal}"" type=""constant""/>
                                    <parameter key=""isDepositOwnerAndSignerReal"" value=""{inputRequest.DepositOwnerAndSigner?.IsDepositOwnerAndSignerReal}"" type=""constant""/>
                                    <parameter key=""mainCustomerPostalCode"" value=""{inputRequest.MainCustomerPostalCode}"" type=""constant""/>
                                </usecase>
                            </usecases>
                        </list>";
        }
    }
}