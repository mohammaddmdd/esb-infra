using Xunit;
using Mediator.Ex.SamaCheque.DeleteCustomer.Models;

namespace MediatorTests.Public.SamaCheque.DeleteCustomer
{

    internal class DataGenerator
    {

        public static TheoryData<object> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<object>()
                {
                new {
                    RequestInfo="9151711128"
                },
                new {

                    Customer=new
                    {
                        CustomerType=1,
                        Gender=2,
                        IdCheque=47001,
                        NationalId="1610165330",
                        PersonType=1,
                        ShahabId="1000001610165338"
                    }
                },

                new {
                    Customer=new
                    {
                        Gender=2,
                        IdCheque=47001,
                        NationalId="1610165330",
                        PersonType=1,
                        ShahabId="1000001610165338"
                    },
                    RequestInfo="9151711128"
                },
                new {
                    Customer=new
                    {
                        CustomerType=1,
                        IdCheque=47001,
                        NationalId="1610165330",
                        PersonType=1,
                        ShahabId="1000001610165338"
                    },
                    RequestInfo="9151711128"
                },
                new {
                    Customer=new
                    {
                        CustomerType=1,
                        Gender=2,
                        NationalId="1610165330",
                        PersonType=1,
                        ShahabId="1000001610165338"
                    },
                    RequestInfo="9151711128"
                },
                new {
                    Customer=new
                    {
                        CustomerType=1,
                        Gender=2,
                        IdCheque=47001,
                        PersonType=1,
                        ShahabId="1000001610165338"
                    },
                    RequestInfo="9151711128"
                },

                new {

                    Customer=new
                    {
                        CustomerType=1,
                        Gender=2,
                        IdCheque=47001,
                        NationalId="1610165330",
                        ShahabId="1000001610165338"
                    },
                    RequestInfo="9151711128"
                },
                new {

                    Customer=new
                    {
                        CustomerType=1,
                        Gender=2,
                        IdCheque=47001,
                        NationalId="1610165330",
                        PersonType=1,
                    },
                    RequestInfo="9151711128"
                }
                };

                return data;
            }
        }

        public static TheoryData<InputRequest> ValidInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest>()
                {
                    new InputRequest
                    {
                        Customer = new Customer
                        {
                            CustomerType=1,
                            Gender=2,
                            IdCheque=47001,
                            NationalId="1610165330",
                            PersonType=1,
                            ShahabId="1000001610165338"
                        },
                        RequestInfo = "9151711128"
                    }
                };

                return data;
            }
        }

        public static TheoryData<InputRequest> InvalidInFlowData
        {
            get
            {
                var data = new TheoryData<InputRequest>()
                {
                    new InputRequest
                    {
                        Customer = new Customer
                        {
                            CustomerType=1,
                            Gender=2,
                            IdCheque=47001,
                            NationalId="0017304385",
                            PersonType=1,
                            ShahabId="1000001610165338"
                        },
                        RequestInfo = "9151711128"
                    }
                };

                return data;
            }
        }
    }
}
