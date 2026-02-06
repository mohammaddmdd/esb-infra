using Xunit;
using Mediator.Ex.SamaCheque.SetRule14LetterInfo.Models;

namespace MediatorTests.Public.SamaCheque.SetRule14LetterInfo
{

    internal class DataGenerator
    {

        public static TheoryData<InputRequest> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest>()
                {
                    new InputRequest{ },
                    new InputRequest {
                    RequestInfo="9151711128"
                },
                    new InputRequest {
                        LetterInfo =new LetterInfo
                    {
                        IdCheque=57076,
                        LetterDate="14000423",
                        LetterNumber="654564"
                    }
                    },
                    new InputRequest {
                        LetterInfo =new LetterInfo
                        {
                            IdCheque=57076,
                            LetterNumber="654564"
                        }
                    }
                }
               ;

                return data;
            }
        }

    }
}
