using Mediator.Pichak.InquiryTransfer.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace MediatorTests.Public.Pichak.InquiryTransfer
{
    public class DataGenerator
    {
        public static TheoryData<InputRequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequestModel>
                {
                    new InputRequestModel
                    {
                        IdCode="5399896011",
                        IdType=1,
                        SayadId="4652000001060860"
                    },
                    new InputRequestModel
                    {
                        IdCode="5399896011",
                        IdType=1,
                        SayadId="4652000001060860",
                        ShahabId="10000053998960100000000000000"
                    },
                    new InputRequestModel
                    {
                        IdCode="5399896011",
                        IdType=1,
                        SayadId="4652000001060860",
                        ShahabId="1000005"
                    },
                    new InputRequestModel
                    {
                        IdCode="5399896011",
                        IdType=1,
                        ShahabId="1000005399896010"
                    },
                    new InputRequestModel
                    {
                        IdCode="5399896011",
                        IdType=1,
                        SayadId="46520000010608600000000000000000000000",
                        ShahabId="1000005399896010"
                    },
                    new InputRequestModel
                    {
                        IdType=1,
                        SayadId="4652000001060860",
                        ShahabId="1000005399896010"
                    },
                    new InputRequestModel
                    {
                        IdCode="5399896011",
                        SayadId="4652000001060860",
                        ShahabId="1000005399896010"
                    },
                    new InputRequestModel
                    {
                        IdCode="",
                        SayadId="",
                        ShahabId=""
                    },
                };
                return data;
            }
        }

        public static TheoryData<InputRequestModel> ValidInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequestModel>
                {
                    new InputRequestModel
                    {
                        IdCode="5399896011",
                        IdType=1,
                        SayadId="4652000001060860",
                        ShahabId="1000005399896010"
                    }
                };
                return data;
            }
        }
        public static TheoryData<InputRequestModel> InvalidInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequestModel>
                {
                    new InputRequestModel
                    {
                        IdCode="5399896013",
                        IdType=1,
                        SayadId="4652000001060860",
                        ShahabId="1000005399896010"
                    }
                };
                return data;
            }
        }
    }
}
