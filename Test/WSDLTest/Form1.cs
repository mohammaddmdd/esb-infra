using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using WSDLTest.CardManagerWebService;

namespace WSDLTest
{
    public partial class Form1 : Form
    {
        string userName = "", userPassword = "", iban = "", accountNumber = "", specialNumber = "", paymentId = "", str6 = "", str7 = "", str8 = "", str9 = "", str10 = "";
        int gateIndex = 0, sequence = 0, dateFrom = 0, dateTo = 0, dateState = 0, timeFrom = 0, timeTo = 0, branchCode = 0, int9 = 0, int10 = 0;
        bool gateTypeSpecified = true, dailyBalanceTypeSpecified = true;
        long customerId = 0, nationalCode = 0, contractNum = 0, blockingAmount = 0, amount = 0, long6 = 0, long7 = 0, long8 = 0, long9 = 0, long10 = 0;

        private void WithdrawFreeWayTollsBtn_Click(object sender, EventArgs e)
        {

            gateIndex = 7889;
            sequence = 12886678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            gateTypeSpecified = true;

            var transferManagerWebService = new TransferManagerWebService.TransferManagerWebService();

            var clientInfo = new TransferManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = TransferManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new TransferManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var withdrawTollsFromSepahCardRequest = new TransferManagerWebService.withdrawTollsFromSepahCardRequest()
            {
                transactionDate = 13981123,
                transactionTime = 1558,
                transactionAmount = 100,
                destinationIBAN = "IR780150000001426324811208",
                optionalDescription = "aaa",
                sourceCardNumber = 5022291000002236
            };
            try
            {
                var result = transferManagerWebService.withdrawFreeWayTollsFromSepahCard(clientInfo, withdrawTollsFromSepahCardRequest);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AccountOwnerStatusByCIdBtn_Click(object sender, EventArgs e)
        {

            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            accountNumber = "";
            customerId = 1;
            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };


            try
            {
                var result = accountManagerWebService.checkAccountOwnershipStatusByCId(clientInfo, long.Parse(accountNumber), customerId);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void AccountOwnerStatusByNidBtn_Click(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            accountNumber = "";
            nationalCode = 1;

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = accountManagerWebService.checkAccountOwnershipStatusByNationalCode(clientInfo, accountNumber, nationalCode);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DepositsInquiryByAccountNumberBtn_Click(object sender, EventArgs e)
        {

            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            specialNumber = "123";
            iban = "IR150570000101000006364001";
            dateTo = 13981113;
            dateFrom = 13980213;

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = accountManagerWebService.getStatementBySpecialNumber(clientInfo, iban, specialNumber, dateFrom, dateTo);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FullBlockingAccountBtn_Click(object sender, EventArgs e)
        {

            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var blockingAccountRequest = new AccountManagerWebService.blockingAccountRequest()
            {
                transactionDate = 13981003,
                transactionTime = 083025,
                iban = "IR690570000106300010012001",
                applicant = "ali",
                letterDate = 13981003,
                letterNumber = "1",
                operatorCode = 3,
                reasonBlockAccount = AccountManagerWebService.reasonBlockAccount.PERSONAL_REQUEST,
                reasonBlockAccountSpecified = true,
                terminalNumber = "1"
            };

            try
            {
                var result = accountManagerWebService.fullBlockingAccount(clientInfo, blockingAccountRequest);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void FullUnBlockingAccountBtn_Click(object sender, EventArgs e)
        {


            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var unBlockingAccountRequest = new AccountManagerWebService.unBlockingAccountRequest()
            {
                transactionDate = 13981107,
                transactionTime = 102224,
                iban = "IR690570000102000010003001",
                applicant = "کلی",
                letterDate = 13981107,
                letterNumber = "777",
                operatorCode = 2,
                reasonBlockAccount = AccountManagerWebService.reasonBlockAccount.PERSONAL_REQUEST,
                reasonBlockAccountSpecified = true,
                terminalNumber = "7889",
                traceNumber = 18621419044

            };

            try
            {
                var result = accountManagerWebService.fullUnBlockingAccount(clientInfo, unBlockingAccountRequest);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CIFBtn_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }

        private void GetAccountAvgByDateBtn_Click(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            dateTo = 1;
            dateFrom = 1;
            iban = "";
            dailyBalanceTypeSpecified = true;
            var dailyBalanceType = AccountManagerWebService.dailyBalanceType.MINIMUM;

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = accountManagerWebService.getAccountAverageByDate(clientInfo, iban, dateFrom, dateTo, dailyBalanceType, dailyBalanceTypeSpecified);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnMCI_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.ShowDialog();
        }

        private void InquiryAccountTransaction_Click(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            iban = "IR720570020102000010010001";

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var inquiryAccountTrnRequest = new AccountManagerWebService.inquiryAccountTransactionsServiceRequest()
            {
                iban = "",
                isoProcessType = AccountManagerWebService.isoProcessType.FUND_TRANSFER,
                isoProcessTypeSpecified = true,
                terminalNumber = "0",
                transactionDate = 13991025,
                transactionTime = 121202,
                transactionSequence = 12345678
            };

            try
            {
                var result = accountManagerWebService.inquiryAccountTransaction(clientInfo, inquiryAccountTrnRequest);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSendSMS_Click(object sender, EventArgs e)
        {
            //In Config
            //  <value>https://ibtest.ebanksepah.ir:443/BranchGateWebService/CommonManagerWebService</value>


            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            string sourceNumber = "6715000015";
            string mobileNumber = "989127618784";
            string textMessage = "تست ارسال پیامک";

            var commonManagerWebService = new CommonManagerWebService.CommonManagerWebService();

            var clientInfo = new CommonManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = CommonManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new CommonManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = commonManagerWebService.sendSMS(clientInfo, sourceNumber, mobileNumber, textMessage);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnverifyShetabCard_Click(object sender, EventArgs e)
        {
            //In Config
            //  <value>https://ibtest.ebanksepah.ir:443/BranchGateWebService/CommonManagerWebService</value>
            //<value> https://sh7.ebanksepah.ir/BranchGateWebService/CardManagerWebService?WSDL</value>


            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";

            var cardManagerWebService = new CardManagerWebService.CardManagerWebService();

            var clientInfo = new CardManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = CardManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new CardManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            var shetabCardVerificationRequest = new shetabCardVerificationRequest()
            {

                acquiringInstitutionCountryCode = CardManagerWebService.country.IRAN,
                acquiringInstitutionCountryCodeSpecified = true,
                cardAcceptorCity = CardManagerWebService.city.TEHRAN,
                cardAcceptorCitySpecified = true,
                cardAcceptorCityName = "TEHRAN",
                cardAcceptorCountry = CardManagerWebService.country.IRAN,
                cardAcceptorCountrySpecified = true,
                cardAcceptorIdentificationCode = "7889",
                cardAcceptorName = "فرابوم",
                cardAcceptorState = CardManagerWebService.province.TEHRAN,
                cardAcceptorStateSpecified = true,
                cardCapturable = false,
                cardEntryMode = CardManagerWebService.cardEntryMode.MANUALLY_ENTERED,
                cardEntryModeSpecified = true,
                cardNumber = 5022291000000487,
                cardPassword = "54577",
                clientIP = "1",
                clientPhoneNumber = "989124345650",
                confirmType = CardManagerWebService.confirmType.STATIC_PIN,
                confirmTypeSpecified = true,
                contactInformation = "https://faraboom.co",
                cryptographyMethod = CardManagerWebService.cryptographyMethod.CHANNEL_ENCRYPTION,
                cryptographyMethodSpecified = true,
                cryptographyType = CardManagerWebService.cryptographyType.PKI_ALGORITHM_USED,
                cryptographyTypeSpecified = true,
                currency = CardManagerWebService.currency.IRR,
                currencySpecified = true,
                cvv2 = "751",
                expireDate = "0911",
                localDate = 13981207,
                localDateSpecified = true,
                localTime = 135042,
                localTimeSpecified = true,
                merchantCategoryCode = "6012",
                messageAuthenticationType = CardManagerWebService.messageAuthenticationType.NOT_USED,
                messageAuthenticationTypeSpecified = true,
                networkCommunicationType = CardManagerWebService.networkCommunicationType.OPEN_NETWORK,
                networkCommunicationTypeSpecified = true,
                osName = "WINDOWS",
                osVersion = "1.0",
                pinEntryMode = CardManagerWebService.pinEntryMode.PIN_AND_SECURITY_DATA_ENTERED,
                pinEntryModeSpecified = true,
                pointOfServiceCondition = CardManagerWebService.pointOfServiceCondition.REQUEST_FROM_NOT_PRESENT_TERMINAL,
                pointOfServiceConditionSpecified = true,
                pointOfServiceLanguage = CardManagerWebService.pointOfServiceLanguage.FARSI,
                pointOfServiceLanguageSpecified = true,
                pointOfServicePINcaptureLength = 12,
                postalCode = "1234567890",
                rrn = "320416592717",
                terminalIdentification = "7889",
                transactionDate = 13990311,
                transactionTime = 191842

            };
            try
            {
                var result = cardManagerWebService.verifyShetabCard(clientInfo, shetabCardVerificationRequest);

                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void SearchCustomerByCIdBtn_Click(object sender, EventArgs e)
        {

        }

        private void GetAccountStatusChangeListBtn_Click(object sender, EventArgs e)
        {

            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            iban = "IR720570020102000010010001";

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = accountManagerWebService.getAccountStatusChangeList(clientInfo, iban);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void GetCustomerAccountListBtn_Click(object sender, EventArgs e)
        {

            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            customerId = 2;

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();
            
            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = accountManagerWebService.getCustomerAccountList(clientInfo, customerId);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void TransferSatnaReqBtn_Click(object sender, EventArgs e)
        {

            gateIndex = 7889;
            sequence = 12345678;
            userName = "10017";
            userPassword = "10017";
            gateTypeSpecified = true;

            var transferManagerWebService = new TransferManagerWebService.TransferManagerWebService();

            var clientInfo = new TransferManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = TransferManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new TransferManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var payaSatnaMoneyTransferRequest = new TransferManagerWebService.payaSatnaMoneyTransferRequest()
            {
                transactionDate = 1,
                transactionTime = 2,
                specialNumber = "",
                transactionAmount = 2,
                destinationIBAN = "",
                optionalDescription = "",
                sourceIBAN = "",
                destinationAddress = "",
                destinationBranchCode = 3,
                destinationFirstName = "",
                destinationLastName = "",
                destinationNationalCode = 3,
                destinationPhoneNumber = 7,
                destinationPostalCode = ""
            };
            try
            {
                var result = transferManagerWebService.transferBySatna(clientInfo, payaSatnaMoneyTransferRequest);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void InquiryGovIbanInfoBtn_Click(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            iban = "";
            paymentId = "1";
            amount = 1;

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = accountManagerWebService.inquiryGovernmentalIbanInfo(clientInfo, iban, paymentId, amount);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void InquiryOtherBankIbanInfoBtn_Click(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            iban = "IR690570000102000010003001";
            paymentId = "";

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = accountManagerWebService.inquiryOtherBankIbanInfo(clientInfo, iban, paymentId);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void InquiryPayaSatnaBtn_Click(object sender, EventArgs e)
        {
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            gateTypeSpecified = true;

            var transferManagerWebService = new TransferManagerWebService.TransferManagerWebService();

            var clientInfo = new TransferManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = TransferManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new TransferManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            try
            {
                var result = transferManagerWebService.inquiryPayaSatna(clientInfo);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void InstallmentContractBtn_Click(object sender, EventArgs e)
        {

            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            branchCode = 2;
            contractNum = 2;
            accountNumber = "";

            var creditsManagerWebService = new CreditsManagerWebService.CreditsManagerWebService();

            var clientInfo = new CreditsManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = CreditsManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new CreditsManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                },

            };

            try
            {
                var result = creditsManagerWebService.getStatemantInstallmentsContract(clientInfo, branchCode, contractNum, accountNumber);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void PartialBlockingAccountBtn_Click(object sender, EventArgs e)
        {

            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            blockingAmount = 2;

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var blockingAccountRequest = new AccountManagerWebService.blockingAccountRequest()
            {
                transactionDate = 1,
                transactionTime = 2,
                iban = iban,
                applicant = "",
                letterDate = 2,
                letterNumber = "",
                operatorCode = 2,
                reasonBlockAccount = AccountManagerWebService.reasonBlockAccount.EXECUTION_RULE,
                reasonBlockAccountSpecified = true,
                terminalNumber = ""
            };

            try
            {
                var result = accountManagerWebService.partialBlockingAccount(clientInfo, blockingAmount, blockingAccountRequest);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SuspendAccountBtn_Click(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            blockingAmount = 2;

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var blockingAccountRequest = new AccountManagerWebService.blockingAccountRequest()
            {
                transactionDate = 1,
                transactionTime = 2,
                iban = iban,
                applicant = "",
                letterDate = 2,
                letterNumber = "",
                operatorCode = 2,
                reasonBlockAccount = AccountManagerWebService.reasonBlockAccount.EXECUTION_RULE,
                reasonBlockAccountSpecified = true,
                terminalNumber = ""
            };

            try
            {
                var result = accountManagerWebService.suspendAccount(clientInfo, blockingAccountRequest);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UnBlockingAccountBtn_Click(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            blockingAmount = 2;

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var unBlockingAccountRequest = new AccountManagerWebService.unBlockingAccountRequest()
            {
                transactionDate = 1,
                transactionTime = 2,
                iban = iban,
                applicant = "",
                letterDate = 2,
                letterNumber = "",
                operatorCode = 2,
                reasonBlockAccount = AccountManagerWebService.reasonBlockAccount.EXECUTION_RULE,
                reasonBlockAccountSpecified = true,
                terminalNumber = "",
                traceNumber = 2
            };

            try
            {
                var result = accountManagerWebService.partialUnBlockingAccount(clientInfo, blockingAmount, unBlockingAccountRequest);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void UnSuspendAccountBtn_Click(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var unBlockingAccountRequest = new AccountManagerWebService.unBlockingAccountRequest()
            {
                transactionDate = 1,
                transactionTime = 2,
                iban = iban,
                applicant = "",
                letterDate = 2,
                letterNumber = "",
                operatorCode = 2,
                reasonBlockAccount = AccountManagerWebService.reasonBlockAccount.EXECUTION_RULE,
                reasonBlockAccountSpecified = true,
                terminalNumber = "",
                traceNumber = 2
            };

            try
            {
                var result = accountManagerWebService.unSuspendAccount(clientInfo, unBlockingAccountRequest);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {

        }

        private void GetCustomerListOfAccountBtn_Click_1(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            accountNumber = "1";
            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = accountManagerWebService.getCustomerListOfAccount(clientInfo, accountNumber);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void TransferPayaReqBtn_Click(object sender, EventArgs e)
        {

            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            gateTypeSpecified = true;

            var transferManagerWebService = new TransferManagerWebService.TransferManagerWebService();

            var clientInfo = new TransferManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = TransferManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new TransferManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var payaSatnaMoneyTransferRequest = new TransferManagerWebService.payaSatnaMoneyTransferRequest()
            {
                transactionDate = 1,
                transactionTime = 2,
                specialNumber = "",
                transactionAmount = 2,
                destinationIBAN = "",
                optionalDescription = "",
                sourceIBAN = "",
                destinationAddress = "",
                destinationBranchCode = 3,
                destinationFirstName = "",
                destinationLastName = "",
                destinationNationalCode = 3,
                destinationPhoneNumber = 7,
                destinationPostalCode = ""
            };
            try
            {
                var result = transferManagerWebService.transferByPaya(clientInfo, payaSatnaMoneyTransferRequest);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void SearchRealCustomerResultBtn_Click(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            nationalCode = 3060035245;

            var cifManagerWebService = new CIFManagerWebService.CIFManagerWebService();

            var clientInfo = new CIFManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = CIFManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new CIFManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = cifManagerWebService.searchRealCustomer(clientInfo, nationalCode);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void SearchRealCustomerBtn_Click(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            customerId = 2;

            var cifManagerWebService = new CIFManagerWebService.CIFManagerWebService();

            var clientInfo = new CIFManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = CIFManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new CIFManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = cifManagerWebService.searchCustomerWithCustomerId(clientInfo, customerId);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void IntlAccMoneyXferReqBtn_Click(object sender, EventArgs e)
        {

            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            gateTypeSpecified = true;

            var transferManagerWebService = new TransferManagerWebService.TransferManagerWebService();

            var clientInfo = new TransferManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = TransferManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new TransferManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var internalAccountMoneyTransferRequest = new TransferManagerWebService.internalAccountMoneyTransferRequest()
            {
                transactionDate = 1,
                transactionTime = 2,
                destinationIBAN = "",
                optionalDescription = "",
                sourceIBAN = "",
                specialNumber = "",
                transactionAmount = 2,

            };
            try
            {
                var result = transferManagerWebService.transferInternalSepahAccounts(clientInfo, internalAccountMoneyTransferRequest);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void IntlAccMoneyGroupXferReqBtn_Click(object sender, EventArgs e)
        {
            gateIndex = 7889;
            sequence = 14781206;
            userName = "dotin980724";
            userPassword = "dotin980724";
            gateTypeSpecified = true;

            var transferManagerWebService = new TransferManagerWebService.TransferManagerWebService();

            var clientInfo = new TransferManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = TransferManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new TransferManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var grouptransferInfoRequest = new TransferManagerWebService.groupTransferForPresentRequest
            {
                gateIndex = gateIndex,

                transactionDate = 13981228,
                transactionTime = 1612,
                destinationTransferInfoList = new[]
            {
new TransferManagerWebService.destinationTransferInfo
{
destinationAccountNumber = "IR290570000100800002020002",
destinationAccountType = TransferManagerWebService.accountType.KOOTAH_MODDAT_ABER_BANK,
destinationAccountTypeSpecified = true,
gateSequence = 8,
gateSequenceSpecified = true,
optionalDescription = "?",
specialNumber = "?",
transactionAmount = 12,
transactionAmountSpecified = true
}
},
                gateIndexSpecified = true,
                gateType = TransferManagerWebService.gateType.INTRANET,
                gateTypeSpecified = true,
                sourceAccountNumber = "IR760120000000000000110763",
                sourceAccountType = TransferManagerWebService.accountType.KOOTAH_MODDAT_ABER_BANK,
                sourceAccountTypeSpecified = true,
                totalAmount = 12,
                totalAmountSpecified = true,
                transactionDateSpecified = true,
                transactionTimeSpecified = true
            };
            try
            {
                var result = transferManagerWebService.groupTransferInternalSepahAccounts(clientInfo, grouptransferInfoRequest);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void SearchCustomerByNumberBtn_Click(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 1800;
            sequence = 12345678;
            userName = "test";
            userPassword = "123456";
            customerId = 306034786;

            var cifManagerWebService = new CIFManagerWebService.CIFManagerWebService();

            var clientInfo = new CIFManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = CIFManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new CIFManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = cifManagerWebService.searchCustomerWithCustomerId(clientInfo, customerId);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ReverseTransactionBtn_Click(object sender, EventArgs e)
        {
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            gateTypeSpecified = true;

            var transferManagerWebService = new TransferManagerWebService.TransferManagerWebService();

            var clientInfo = new TransferManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = TransferManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new TransferManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var transferInfoRequest = new TransferManagerWebService.sepahCardToShetabCardReverseRequest()
            {
                acquiringInstitutionCountryCode = TransferManagerWebService.country.IRAN,
                acquiringInstitutionCountryCodeSpecified = true,
                cardAcceptorCityName = "",
                cardAcceptorCountry = TransferManagerWebService.country.IRAN,
                cardAcceptorCountrySpecified = true,
                cardAcceptorIdentificationCode = "",
                cardAcceptorName = "",
                cardAcceptorState = TransferManagerWebService.province.ALBORZ,
                cardAcceptorStateSpecified = true,
                cardCapturable = true,
                cardEntryMode = TransferManagerWebService.cardEntryMode.MANUALLY_ENTERED,
                cardEntryModeSpecified = true,
                clientIP = "",
                clientPhoneNumber = "",
                confirmType = TransferManagerWebService.confirmType.ATM_TOTP,
                confirmTypeSpecified = true,
                contactInformation = "",
                cryptographyMethod = TransferManagerWebService.cryptographyMethod.CHANNEL_AND_END_TO_END_ENCRYPTION,
                cryptographyMethodSpecified = true,
                cryptographyType = TransferManagerWebService.cryptographyType.NOT_USED,
                cryptographyTypeSpecified = true,
                currency = TransferManagerWebService.currency.IRR,
                currencySpecified = true,
                destinationCardNumber = 78678,
                merchantCategoryCode = "",
                messageAuthenticationType = TransferManagerWebService.messageAuthenticationType.NOT_USED,
                messageAuthenticationTypeSpecified = true,
                networkCommunicationType = TransferManagerWebService.networkCommunicationType.OPEN_NETWORK,
                networkCommunicationTypeSpecified = true,
                osName = "",
                osVersion = "",
                pinEntryMode = TransferManagerWebService.pinEntryMode.PIN_AND_SECURITY_DATA_ENTERED,
                pinEntryModeSpecified = true,
                pointOfServiceCondition = TransferManagerWebService.pointOfServiceCondition.CARDHOLDER_AUTHORIZED,
                pointOfServiceConditionSpecified = true,
                pointOfServiceLanguage = TransferManagerWebService.pointOfServiceLanguage.FARSI,
                pointOfServiceLanguageSpecified = true,
                pointOfServicePINcaptureLength = 1,
                postalCode = "",
                rrn = "",
                sourceCardNumber = 12,
                terminalIdentification = "",
                transactionDate = 1,
                transactionTime = 2,
                city = TransferManagerWebService.city.ABADAN,
                citySpecified = true,
                controllingData = "",
                localDate = 1,
                localTime = 2,
                nonFractionalReplacementAmount = 3,
                nonFractionalReplacementAmountSpecified = true,
                specialNumber = "",
                transactionAmount = 2,
                transfereeName = "",
                transfereeSurname = "",
                originalTransactionData = new TransferManagerWebService.originalTransactionData()
                {
                    localDate = 1,
                    localTime = 2,
                    sequence = sequence
                }
            };
            try
            {
                var result = transferManagerWebService.reverseTransferFromSepahCardToShetabCard(clientInfo, transferInfoRequest);
                MessageBox.Show(result.ToJson());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void transferFromSepahCardToShetabCardWithoutCardBtn_Click(object sender, EventArgs e)
        {
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            gateTypeSpecified = true;

            var transferManagerWebService = new TransferManagerWebService.TransferManagerWebService();

            var clientInfo = new TransferManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = TransferManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new TransferManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var transferInfoRequest = new TransferManagerWebService.sepahCardToShetabCardTransferRequest()
            {
                acquiringInstitutionCountryCode = TransferManagerWebService.country.IRAN,
                acquiringInstitutionCountryCodeSpecified = true,
                cardAcceptorCityName = "",
                cardAcceptorCountry = TransferManagerWebService.country.IRAN,
                cardAcceptorCountrySpecified = true,
                cardAcceptorIdentificationCode = "",
                cardAcceptorName = "",
                cardAcceptorState = TransferManagerWebService.province.ALBORZ,
                cardAcceptorStateSpecified = true,
                cardCapturable = true,
                cardEntryMode = TransferManagerWebService.cardEntryMode.MANUALLY_ENTERED,
                cardEntryModeSpecified = true,
                clientIP = "",
                clientPhoneNumber = "",
                confirmType = TransferManagerWebService.confirmType.ATM_TOTP,
                confirmTypeSpecified = true,
                contactInformation = "",
                cryptographyMethod = TransferManagerWebService.cryptographyMethod.CHANNEL_AND_END_TO_END_ENCRYPTION,
                cryptographyMethodSpecified = true,
                cryptographyType = TransferManagerWebService.cryptographyType.NOT_USED,
                cryptographyTypeSpecified = true,
                currency = TransferManagerWebService.currency.IRR,
                currencySpecified = true,
                destinationCardNumber = 78678,
                merchantCategoryCode = "",
                messageAuthenticationType = TransferManagerWebService.messageAuthenticationType.NOT_USED,
                messageAuthenticationTypeSpecified = true,
                networkCommunicationType = TransferManagerWebService.networkCommunicationType.OPEN_NETWORK,
                networkCommunicationTypeSpecified = true,
                osName = "",
                osVersion = "",
                pinEntryMode = TransferManagerWebService.pinEntryMode.PIN_AND_SECURITY_DATA_ENTERED,
                pinEntryModeSpecified = true,
                pointOfServiceCondition = TransferManagerWebService.pointOfServiceCondition.CARDHOLDER_AUTHORIZED,
                pointOfServiceConditionSpecified = true,
                pointOfServiceLanguage = TransferManagerWebService.pointOfServiceLanguage.FARSI,
                pointOfServiceLanguageSpecified = true,
                pointOfServicePINcaptureLength = 1,
                postalCode = "",
                rrn = "",
                sourceCardNumber = 12,
                terminalIdentification = "",
                transactionDate = 1,
                transactionTime = 2,
                cardPassword = "",
                city = TransferManagerWebService.city.ABADAN,
                citySpecified = true,
                controllingData = "",
                cvv2 = "",
                expireDate = "",
                localDate = 1,
                localTime = 2,
                nonFractionalReplacementAmount = 3,
                nonFractionalReplacementAmountSpecified = true,
                specialNumber = "",
                transactionAmount = 2,
                transfereeName = "",
                transfereeSurname = ""
            };
            try
            {
                var result = transferManagerWebService.transferFromSepahCardToShetabCardWithoutCard(clientInfo, transferInfoRequest);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void GetInterestPaidInfoRequestBtn_Click(object sender, EventArgs e)
        {

            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            iban = "IR300570000102000000100003";
            dateFrom = 13981109;
            dateTo = 13981112;

            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = accountManagerWebService.getInterestPaidInfo(clientInfo, iban, dateFrom, dateTo);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void getShetabCardInfoBtn_Click(object sender, EventArgs e)
        {
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            gateTypeSpecified = true;

            var cardManagerWebService = new CardManagerWebService.CardManagerWebService();

            var clientInfo = new CardManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = CardManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new CardManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };
            var shetabCardInquiryInfoRequest = new CardManagerWebService.shetabCardInquiryInfoRequest()
            {
                acquiringInstitutionCountryCode = CardManagerWebService.country.IRAN,
                acquiringInstitutionCountryCodeSpecified = true,
                cardAcceptorCity = CardManagerWebService.city.TEHRAN,
                cardAcceptorCityName = "TEHRAN",
                cardAcceptorCitySpecified = true,
                cardAcceptorCountry = CardManagerWebService.country.IRAN,
                cardAcceptorCountrySpecified = true,
                cardAcceptorIdentificationCode = "7889",
                cardAcceptorName = "TEHRAN",
                cardAcceptorState = CardManagerWebService.province.TEHRAN,
                cardAcceptorStateSpecified = true,
                cardCapturable = false,
                cardEntryMode = CardManagerWebService.cardEntryMode.MANUALLY_ENTERED,
                cardEntryModeSpecified = true,
                clientIP = "10.20.12.73",
                clientPhoneNumber = "0912111111",
                confirmType = CardManagerWebService.confirmType.STATIC_PIN,
                confirmTypeSpecified = true,
                contactInformation = "09122846750",
                cryptographyMethod = CardManagerWebService.cryptographyMethod.CHANNEL_ENCRYPTION,
                cryptographyMethodSpecified = true,
                cryptographyType = CardManagerWebService.cryptographyType.PKI_ALGORITHM_USED,
                cryptographyTypeSpecified = true,
                currency = CardManagerWebService.currency.IRR,
                currencySpecified = true,
                destinationCardNumber = 5892101038910408,
                merchantCategoryCode = "6012",
                messageAuthenticationType = CardManagerWebService.messageAuthenticationType.NOT_USED,
                messageAuthenticationTypeSpecified = true,
                networkCommunicationType = CardManagerWebService.networkCommunicationType.OPEN_NETWORK,
                networkCommunicationTypeSpecified = true,
                osName = "as",
                osVersion = "aa",
                pinEntryMode = CardManagerWebService.pinEntryMode.PIN_NOT_ENTERED,
                pinEntryModeSpecified = true,
                pointOfServiceCondition = CardManagerWebService.pointOfServiceCondition.NORMAL,
                pointOfServiceConditionSpecified = true,
                pointOfServiceLanguage = CardManagerWebService.pointOfServiceLanguage.FARSI,
                pointOfServiceLanguageSpecified = true,
                pointOfServicePINcaptureLength = 12,
                postalCode = "1475773561",
                rrn = "13213-E57415b7073a84c56b57b7ff9f8f50273-2436",
                sourceCardNumber = 5022291000002939,
                terminalIdentification = "7889",
                transactionDate = 13980807,
                transactionTime = 1215
            };

            try
            {
                var result = cardManagerWebService.getShetabCardInfo(clientInfo, shetabCardInquiryInfoRequest);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void getSepahReferenceRetrievalNumberBtn_Click(object sender, EventArgs e)
        {
            gateIndex = 1800;
            sequence = 12345678;
            userName = "test";
            userPassword = "123456";
            gateTypeSpecified = true;
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            var aSManagerWebService = new ASManagerWebService.ASManagerWebService();

            var clientInfo = new ASManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = ASManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new ASManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };


            try
            {
                var result = aSManagerWebService.getSepahReferenceRetrievalNumber(clientInfo);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void InquiryAccountInfoBtn_Click(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            iban = "1.20.10043.4";
            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();
            var a=new ir.ebanksepah.ib.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };


            try
            {
                var result = accountManagerWebService.inquiryAccountInfo(clientInfo, iban);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void getAccountInfoBtn_Click(object sender, EventArgs e)
        {
            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            accountNumber = "IR300570000102000000100003";
            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = accountManagerWebService.getAccountInfo(clientInfo, accountNumber);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void getStateByDateTimeBtn_Click(object sender, EventArgs e)
        {
            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            gateTypeSpecified = true;
            gateIndex = 1800;
            sequence = 12345678;
            userName = "test";
            userPassword = "123456";
            accountNumber = "1074301544706";
            dateState = 13990420;
            timeFrom = 000000;
            timeTo = 235900;
            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = accountManagerWebService.getStatementByDateTime(clientInfo, accountNumber, dateState, timeFrom, timeTo);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        public Form1()
        {
            InitializeComponent();


            ServicePointManager.Expect100Continue = true;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        }

        private void getStatementByDateBtn_Click(object sender, EventArgs e)
        {



            gateTypeSpecified = true;
            gateIndex = 7889;
            sequence = 12345678;
            userName = "dotin980724";
            userPassword = "dotin980724";
            accountNumber = "1.10.6364.1";
            dateFrom = 13981105;
            dateTo = 13981108;
            var accountManagerWebService = new AccountManagerWebService.AccountManagerWebService();

            var clientInfo = new AccountManagerWebService.clientInfo()
            {
                gateIndex = gateIndex,
                gateType = AccountManagerWebService.gateType.INTRANET,
                sequence = sequence,
                gateTypeSpecified = gateTypeSpecified,
                userCredentials = new AccountManagerWebService.userCredentials()
                {
                    userName = userName,
                    userPassword = userPassword,
                }
            };

            try
            {
                var result = accountManagerWebService.getStatementByDate(clientInfo, accountNumber, dateFrom, dateTo);
                MessageBox.Show(result.ToJson());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

    }
}
