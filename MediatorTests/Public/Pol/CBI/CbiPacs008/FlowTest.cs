using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Pol.CBI.CbiPacs008
{
    public class FlowTest : MediatorInitializer<Mediator.Pol.CbiPacs008.Mediator>
    {
        public static IEnumerable<object[]> TestData;
        
        static FlowTest()
        {
            TestData = new List<object[]>
            {
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "1", "", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "CreationDateTime", "", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "MessageIdentification", "", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") },
                new object[]{GenerateDataModel( "", "CreationDateTime", "1", "TotalInterBankSettlementCcy", "100", "InterBankSettlementDate", "SettlementMethod","","","", "InstructionIdentification", "EndToEndIdentification", "TransactionIdentification", "ServiceLevelCode", "LocalInstrumentProprietary", "InterBankSettlementCcy", "200", "AcceptanceDateTime", "ChargeBearer", "","","", "DebtorName", "DebtorAddressLine", "DebtorCountry", "DebtorId", "DebtorIdType", "DebtorAccountIBAN", "DebtorAgentBIC", "CreditorAgentBIC", "CreditorName", "CreditorAddressLine", "CreditorCountry", "CreditorAccountIBAN","", "PurposeCode", "RemittanceUnstructured") }
            };
        }

        private static string GenerateDataModel(params string[] parameters)
        {
            return $@"{{
                        ""MessageIdentification"":""{parameters[0]}"",
                        ""CreationDateTime"":""{parameters[1]}"",
                        ""NumberOfTransactions"":{parameters[2]},
                        ""TotalInterBankSettlementCcy"":""{parameters[3]}"",
                        ""TotalInterBankSettlementAmount"":{parameters[4]},
                        ""InterBankSettlementDate"":""{parameters[5]}"",
                        ""SettlementMethod"":""{parameters[6]}"",
                        ""ClearingSystem"":""{parameters[7]}"",
                        ""GroupHeaderInstructingAgentBIC"":""{parameters[8]}"",
                        ""GroupHeaderInstructedAgentBIC"":""{parameters[9]}"",
                        ""InstructionIdentification"":""{parameters[10]}"",
                        ""EndToEndIdentification"":""{parameters[11]}"",
                        ""TransactionIdentification"":""{parameters[12]}"",
                        ""ServiceLevelCode"":""{parameters[13]}"",
                        ""LocalInstrumentProprietary"":""{parameters[14]}"",
                        ""InterBankSettlementCcy"":""{parameters[15]}"",
                        ""InterBankSettlementAmount"":{parameters[16]},
                        ""AcceptanceDateTime"":""{parameters[17]}"",
                        ""ChargeBearer"":""{parameters[18]}"",
                        ""TransactionInfoInstructingAgentBIC"":""{parameters[19]}"",
                        ""TransactionInfoInstructedAgentBIC"":""{parameters[20]}"",
                        ""UltimateDebtorName"":""{parameters[21]}"",
                        ""DebtorName"":""{parameters[22]}"",
                        ""DebtorAddressLine"":""{parameters[23]}"",
                        ""DebtorCountry"":""{parameters[24]}"",
                        ""DebtorId"":""{parameters[25]}"",
                        ""DebtorIdType"":""{parameters[26]}"",
                        ""DebtorAccountIBAN"":""{parameters[27]}"",
                        ""DebtorAgentBIC"":""{parameters[28]}"",
                        ""CreditorAgentBIC"":""{parameters[29]}"",
                        ""CreditorName"":""{parameters[30]}"",
                        ""CreditorAddressLine"":""{parameters[31]}"",
                        ""CreditorCountry"":""{parameters[32]}"",
                        ""CreditorAccountIBAN"":""{parameters[33]}"",
                        ""UltimateCreditorName"":""{parameters[34]}"",
                        ""PurposeCode"":""{parameters[35]}"",
                        ""RemittanceUnstructured"":""{parameters[36]}"",
                      }}";
        }

        private static string GenerateValidDataModel(params string[] parameters)
        {
            return $@"{{
                        ""MessageIdentification"":""{parameters[0]}"",
                        ""CreationDateTime"":""{parameters[1]}"",
                        ""NumberOfTransactions"":{parameters[2]},
                        ""TotalInterBankSettlementCcy"":""{parameters[3]}"",
                        ""TotalInterBankSettlementAmount"":{parameters[4]},
                        ""InterBankSettlementDate"":""{parameters[5]}"",
                        ""SettlementMethod"":""{parameters[6]}"",
                        ""ClearingSystem"":""{parameters[7]}"",
                        ""GroupHeaderInstructingAgentBIC"":""{parameters[8]}"",
                        ""GroupHeaderInstructedAgentBIC"":""{parameters[9]}"",
                        ""InstructionIdentification"":""{parameters[10]}"",
                        ""EndToEndIdentification"":""{parameters[11]}"",
                        ""TransactionIdentification"":""{parameters[12]}"",
                        ""ServiceLevelCode"":""{parameters[13]}"",
                        ""LocalInstrumentProprietary"":""{parameters[14]}"",
                        ""InterBankSettlementCcy"":""{parameters[15]}"",
                        ""InterBankSettlementAmount"":{parameters[16]},
                        ""AcceptanceDateTime"":""{parameters[17]}"",
                        ""ChargeBearer"":""{parameters[18]}"",
                        ""TransactionInfoInstructingAgentBIC"":""{parameters[19]}"",
                        ""TransactionInfoInstructedAgentBIC"":""{parameters[20]}"",
                        ""UltimateDebtorName"":""{parameters[21]}"",
                        ""DebtorName"":""{parameters[22]}"",
                        ""DebtorAddressLine"":""{parameters[23]}"",
                        ""DebtorCountry"":""{parameters[24]}"",
                        ""DebtorId"":""{parameters[25]}"",
                        ""DebtorIdType"":""{parameters[26]}"",
                        ""DebtorAccountIBAN"":""{parameters[27]}"",
                        ""DebtorAgentBIC"":""{parameters[28]}"",
                        ""CreditorAgentBIC"":""{parameters[29]}"",
                        ""CreditorName"":""{parameters[30]}"",
                        ""CreditorAddressLine"":""{parameters[31]}"",
                        ""CreditorCountry"":""{parameters[32]}"",
                        ""CreditorAccountIBAN"":""{parameters[33]}"",
                        ""UltimateCreditorName"":""{parameters[34]}"",
                        ""PurposeCode"":""{parameters[35]}"",
                        ""RemittanceUnstructured"":""{parameters[36]}"",
                        ""OverrideTime"":""false""
                      }}";
        }

        [Theory]
        [MemberData(nameof(TestData))]
        public async Task Mediator_InvalidData_ThrowMediatorException(string testData)
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);
            DispatcherMessage.RequestHeaders=new Dictionary<string, string[]>();
            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            });
        }

        [Fact]
        public async Task Mediator_Success()
        {
            var testData = GenerateValidDataModel(new string[]
            {
                "MessageIdentification",
                "CreationDateTime",
                "1", 
                "TotalInterBankSettlementCcy",
                "100",
                "InterBankSettlementDate",
                "SettlementMethod",
                "", 
                "",
                "",
                "InstructionIdentification",
                "EndToEndIdentification",
                "TransactionIdentification",
                "ServiceLevelCode",
                "LocalInstrumentProprietary",
                "InterBankSettlementCcy",
                "200",
                "AcceptanceDateTime", 
                "ChargeBearer",
                "",
                "",
                "",
                "DebtorName",
                "DebtorAddressLine",
                "DebtorCountry", 
                "DebtorId", 
                "DebtorIdType",
                "DebtorAccountIBAN",
                "DebtorAgentBIC", 
                "CreditorAgentBIC",
                "CreditorName",
                "CreditorAddressLine",
                "CreditorCountry",
                "CreditorAccountIBAN",
                "", 
                "PurposeCode", 
                "RemittanceUnstructured"
            });
            DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(testData);

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

           Assert.True(DispatcherMessage.IsPreMediationStep);
        }
    }
}
