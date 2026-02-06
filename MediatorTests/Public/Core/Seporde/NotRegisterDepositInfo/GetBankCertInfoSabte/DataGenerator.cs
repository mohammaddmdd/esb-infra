using Xunit;
using Mediator.Ex.Core.GetBankCertInfo.Models;

namespace MediatorTests.Public.Core.Seporde.NotRegisterDepositInfo.GetBankCertInfoSabte
{
    public class DataGenerator
    {
        public static TheoryData<InputRequest> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest>()
                {
                    new InputRequest {
                    CertId="91518"
                    },
                    new InputRequest {
                    CertId="915189151812200",
                    },
                }
               ;

                return data;
            }
        }
    }
}
