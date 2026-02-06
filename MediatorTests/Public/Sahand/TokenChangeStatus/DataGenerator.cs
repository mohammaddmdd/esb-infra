using Mediator.Ex.Sahand.TokenChangeStatus.Models;
using Xunit;

namespace MediatorTests.Public.Sahand.TokenChangeStatus
{
    public class DataGenerator
    {

        public static TheoryData<InputRequest> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest> {
                    new InputRequest
                {
                    Status = 1,
                    TokenRequestorId = 12345678900,
                    TokenUniqueReference ="Test23154165",
                    Trace = 1245678
                },
                     new InputRequest
                {
                    CorrelationId = "test CorrelationId",
                    Status = 1,
                    TokenRequestorId = 12345678900000,
                    TokenUniqueReference ="Test23154165",
                    Trace = 1245678
                },
                    new InputRequest
                {
                    CorrelationId = "test CorrelationId",
                    Status = 1,
                    TokenUniqueReference ="Test23154165",
                    Trace = 1245678
                },
                    new InputRequest
                {
                    CorrelationId = "test CorrelationId",
                    Status = 1,
                    TokenRequestorId = 12345678900,
                    Trace = 1245678
                },
                    new InputRequest
                {
                    CorrelationId = "test CorrelationId-test CorrelationId-test CorrelationId-test CorrelationId-test CorrelationId",
                    Status = 111,
                    TokenRequestorId = 123456789,
                    TokenUniqueReference ="Test23154165Test23154165Test23154165Test23154165Test23154165Test23154165",
                    Trace = 124567800
                }
                };
                return data;
            }
        }

        public static TheoryData<InputRequest> ValidInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest> {
                    new InputRequest
                {
                    CorrelationId = "test CorrelationId",
                    Status = 1,
                    TokenRequestorId = 12345678900,
                    TokenUniqueReference ="Test23154165",
                    Trace = 1245678
                }
                };
                return data;
            }
        }
    }
}
