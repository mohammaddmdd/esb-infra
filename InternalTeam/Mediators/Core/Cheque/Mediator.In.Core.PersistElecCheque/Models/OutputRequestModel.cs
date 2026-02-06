using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using System.Linq;

namespace Mediator.In.Core.PersistElecCheque.Models
{
    public class OutputRequestModel
    {
        public static string Create(DispatcherMessage dispatcherMessage, InputRequestModel inputRequestModel)
        {
            var username = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerUsername"];
            var password = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerPassword"];
            var ip = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerIP"];
            var currentBranch = dispatcherMessage.ApiOptions["CoreHttpUsecaseRunnerCurrentBranch"];

            AccountOwnerJoins(inputRequestModel, out string accountOwnerNames, out string accountOwnerIdCodes, out string accountOwnerShahabIds, out string accountOwnerIdentifierTypes);
            ReceiverJoins(inputRequestModel, out string receiverNames, out string receiverIdCodes, out string receiverShahabIds, out string receiverIdentifierTypes);
            SignerJoins(inputRequestModel, out string signerNames, out string signerIdCodes, out string signerShahabIds, out string legalStamps, out string signers, out string signerIdentifierTypes);

            return $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                    <list version=""2"">
                        <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                            <usecase name=""persist-elec-cheque-response"">
                                <parameter key=""accountOwnerName"" value=""{accountOwnerNames}"" type=""constant""/>
                                <parameter key=""accountOwnerIdCode"" value=""{accountOwnerIdCodes}"" type=""constant""/>
                                <parameter key=""accountOwnerShahabId"" value=""{accountOwnerShahabIds}"" type=""constant""/>
                                <parameter key=""accountOwnerIdentifierType"" value=""{accountOwnerIdentifierTypes}"" type=""constant""/>
                                <parameter key=""receiverName"" value=""{receiverNames}"" type=""constant""/>
                                <parameter key=""receiverIdCode"" value=""{receiverIdCodes}"" type=""constant""/>
                                <parameter key=""receiverShahabId"" value=""{receiverShahabIds}"" type=""constant""/>
                                <parameter key=""receiverIdentifierType"" value=""{receiverIdentifierTypes}"" type=""constant""/>
                                <parameter key=""signerName"" value=""{signerNames}"" type=""constant""/>
                                <parameter key=""signerIdCode"" value=""{signerIdCodes}"" type=""constant""/>
                                <parameter key=""signerShahabId"" value=""{signerShahabIds}"" type=""constant""/>
                                <parameter key=""legalStamp"" value=""{legalStamps}"" type=""constant""/>
                                <parameter key=""signer"" value=""{signers}"" type=""constant""/>
                                <parameter key=""signerIdentifierType"" value=""{signerIdentifierTypes}"" type=""constant""/>
                                <parameter key=""serialNo"" value=""{inputRequestModel.SerialNo}"" type=""constant""/>
                                <parameter key=""seriesNo"" value=""{inputRequestModel.SeriesNo}"" type=""constant""/>
                                <parameter key=""fromIban"" value=""{inputRequestModel.FromIban}"" type=""constant""/>
                                <parameter key=""Amount"" value=""{inputRequestModel.Amount}"" type=""constant""/>
                                <parameter key=""dueDate"" value=""{inputRequestModel.DueDate}"" type=""constant""/>
                                <parameter key=""description"" value=""{inputRequestModel.Description}"" type=""constant""/>
                                <parameter key=""toIban"" value=""{inputRequestModel.ToIban}"" type=""constant""/>
                                <parameter key=""brancheCode"" value=""{inputRequestModel.BrancheCode}"" type=""constant""/>
                                <parameter key=""chequeType"" value=""{inputRequestModel.ChequeType}"" type=""constant""/>
                                <parameter key=""chequeMedia"" value=""{inputRequestModel.ChequeMedia}"" type=""constant""/>
                                <parameter key=""currency"" value=""{inputRequestModel.Currency}"" type=""constant""/>
                                <parameter key=""reason"" value=""{inputRequestModel.Reason}"" type=""constant""/>
                                <parameter key=""sayadNo"" value=""{inputRequestModel.SayadId}"" type=""constant""/>
                            </usecase>
                        </usecases>
                    </list>";
        }

        private static void SignerJoins(InputRequestModel inputRequestModel, out string signerNames, out string signerIdCodes, out string signerShahabIds, out string legalStamps, out string signers, out string signerIdentifierTypes)
        {
            signerNames = string.Empty;
            signerIdCodes = string.Empty;
            signerShahabIds = string.Empty;
            legalStamps = string.Empty;
            signers = string.Empty;
            signerIdentifierTypes = string.Empty;
            if (inputRequestModel.Signers != null && inputRequestModel.Signers.Any(signer => !string.IsNullOrWhiteSpace(signer.SignerName)))
            {
                signerNames = string.Join("#", inputRequestModel.Signers.Select(signer => signer.SignerName));
            }
            if (inputRequestModel.Signers != null && inputRequestModel.Signers.Any(signer => !string.IsNullOrWhiteSpace(signer.SignerIdCode)))
            {
                signerIdCodes = string.Join("#", inputRequestModel.Signers.Select(signer => signer.SignerIdCode));
            }
            if (inputRequestModel.Signers != null && inputRequestModel.Signers.Any(signer => !string.IsNullOrWhiteSpace(signer.SignerShahabId)))
            {
                signerShahabIds = string.Join("#", inputRequestModel.Signers.Select(signer => signer.SignerShahabId));
            }
            if (inputRequestModel.Signers != null && inputRequestModel.Signers.Any(signer => signer.LegalStamp != null))
            {
                legalStamps = string.Join("#", inputRequestModel.Signers.Select(signer => signer.LegalStamp?.ToString().ToLower()));
            }
            if (inputRequestModel.Signers != null && inputRequestModel.Signers.Any(signer => signer.Signer != null))
            {
                signers = string.Join("#", inputRequestModel.Signers.Select(signer => signer.Signer?.ToString().ToLower()));
            }
            if (inputRequestModel.Signers != null && inputRequestModel.Signers.Any(signer => !string.IsNullOrWhiteSpace(signer.SignerIdentifierType)))
            {
                signerIdentifierTypes = string.Join("#", inputRequestModel.Signers.Select(signer => signer.SignerIdentifierType));
            }
        }

        private static void ReceiverJoins(InputRequestModel inputRequestModel, out string receiverNames, out string receiverIdCodes, out string receiverShahabIds, out string receiverIdentifierTypes)
        {
            receiverNames = string.Empty;
            receiverIdCodes = string.Empty;
            receiverShahabIds = string.Empty;
            receiverIdentifierTypes = string.Empty;
            if (inputRequestModel.Receivers != null && inputRequestModel.Receivers.Any(receiver => !string.IsNullOrWhiteSpace(receiver.ReceiverName)))
            {
                receiverNames = string.Join("#", inputRequestModel.Receivers.Select(receiver => receiver.ReceiverName));
            }
            if (inputRequestModel.Receivers != null && inputRequestModel.Receivers.Any(receiver => !string.IsNullOrWhiteSpace(receiver.ReceiverIdCode)))
            {
                receiverIdCodes = string.Join("#", inputRequestModel.Receivers.Select(receiver => receiver.ReceiverIdCode));
            }
            if (inputRequestModel.Receivers != null && inputRequestModel.Receivers.Any(receiver => !string.IsNullOrWhiteSpace(receiver.ReceiverShahabId)))
            {
                receiverShahabIds = string.Join("#", inputRequestModel.Receivers.Select(receiver => receiver.ReceiverShahabId));
            }
            if (inputRequestModel.Receivers != null && inputRequestModel.Receivers.Any(receiver => !string.IsNullOrWhiteSpace(receiver.ReceiverIdentifierType)))
            {
                receiverIdentifierTypes = string.Join("#", inputRequestModel.Receivers.Select(receiver => receiver.ReceiverIdentifierType));
            }
        }

        private static void AccountOwnerJoins(InputRequestModel inputRequestModel, out string accountOwnerNames, out string accountOwnerIdCodes, out string accountOwnerShahabIds, out string accountOwnerIdentifierTypes)
        {
            accountOwnerNames = string.Empty;
            accountOwnerIdCodes = string.Empty;
            accountOwnerShahabIds = string.Empty;
            accountOwnerIdentifierTypes = string.Empty;
            if (inputRequestModel.AccountOwners != null && inputRequestModel.AccountOwners.Any(accountOwner => !string.IsNullOrWhiteSpace(accountOwner.AccountOwnerName)))
            {
                accountOwnerNames = string.Join("#", inputRequestModel.AccountOwners.Select(accountOwner => accountOwner.AccountOwnerName));
            }
            if (inputRequestModel.AccountOwners != null && inputRequestModel.AccountOwners.Any(accountOwner => !string.IsNullOrWhiteSpace(accountOwner.AccountOwnerIdCode)))
            {
                accountOwnerIdCodes = string.Join("#", inputRequestModel.AccountOwners.Select(accountOwner => accountOwner.AccountOwnerIdCode));
            }
            if (inputRequestModel.AccountOwners != null && inputRequestModel.AccountOwners.Any(accountOwner => !string.IsNullOrWhiteSpace(accountOwner.AccountOwnerShahabId)))
            {
                accountOwnerShahabIds = string.Join("#", inputRequestModel.AccountOwners.Select(accountOwner => accountOwner.AccountOwnerShahabId));
            }
            if (inputRequestModel.AccountOwners != null && inputRequestModel.AccountOwners.Any(accountOwner => !string.IsNullOrWhiteSpace(accountOwner.AccountOwnerIdentifierType)))
            {
                accountOwnerIdentifierTypes = string.Join("#", inputRequestModel.AccountOwners.Select(accountOwner => accountOwner.AccountOwnerIdentifierType));
            }
        }
    }
}
