
using Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Order.Models;
using Xunit;

namespace MediatorTests.Public.Core.Seporde.NotRegisterDepositInfo.SabteAsnadGetBankCertInfo.GetBankCertInfoOrder
{

    public class DataGenerator
    {
        public static TheoryData<InputRequest> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest>()
                {
                    new InputRequest{ },
                    new InputRequest {
                    CertID="91518"
                    }
                }
               ;

                return data;
            }
        }
    }
}
