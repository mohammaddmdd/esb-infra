//using ServiceBus.ApiGateway.Core.Business.Entities;
//using ServiceBus.ApiGateway.Core.Business.Enums;
//using ServiceBus.ApiGateway.Infra.DataContext.EF;
//using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Fresh;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace ServiceBus.ApiGateway.NewWebApi.Tests.Unit.AuthenticationMiddlewareTest.FixtureSetup
//{
//    public class DbContextProviderProvider
//    {
//        internal static BaseContext CreateAndSetup()
//        {
//            var dbContext = InMemoryDbContextProvider.createMock();

//            #region module

//            var module = new Module
//            {
//                Id = 1,
//                IsActive = true,
//                ModuleType = 0,
//                ModuleSection = "ApiCache-New",
//                Name = "ApiCache-New",
//                AuthenticationSchema = "Mediator.Authentication.NoAuth",
//                ESBConnectionType = ESBConnectionType.PassThrough
//            };
//            dbContext.Modules.Add(module);

//            #endregion

//            #region customer

//            var customer = new Customer
//            {
//                Id = 8584,
//                Name = "ali1992",
//                Enabled = true,
//                Clients = new List<Client>
//                {
//                     new Client
//                        {
//                            Id = 5245,
//                            PublicKey = "<RSAKeyValue><Modulus>0K7g5+gbUG7HjzAbZd39W0m3g5CVQA/mTuUbiY44aOkDV9hVCVE2EI3FJAu7RdXq3YERTl+cKlqXL1nKbHnwNRJ3Y9sTcnYLYpr9/3l/NCenBqozW58OBg4uwbTWjMjJAUG28gTrw451KKGJZ+04285/2sPWpelTCYHcGDlIaG8NjpABACaovYdjer8vo1ZgYEAgXSjYrA4iCMn31815zwO16B2nn8mI5XnrBKIxymikW9USTG69EFBaRwxdZIosRcLwOucCUebDxsE31+8tZIXNqpvzUX2TLUIvktpM789QibSafkCSTjjxgZBbgYyDYhya6jRherWmRtp/gEsysw==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>",
//                            CustomerId = 8584,
//                            CryptographyResponsePublicKey = "<RSAKeyValue><Modulus>o05KQRmveMpsLf2Fh1EK2zpp9jeQFPsdL4FB5jbOIj+72jW4zVG66ppctrxIenNDuM6DIM2se2NkgOjzUvQYNm0W8dQxL720BIB5XUDjS66fvy/seL1O4qLXsf/veHAxTns6IsJMwINwmX3d/1Bkgn4ZMP2LCKREofuIT9ZywHs=</Modulus><Exponent>AQAB</Exponent><P>zzYuQtNd/cYf6XqyT03MlX2fpC9FAvQXDzdWG9La8W1230BrdK4LPHF9pdtDcb8nzhcJDOsNa3RidbJWonfvTQ==</P><Q>ycGoIF4pv29GmifooOTutimvPACpsvKtcfUoPI5iDJ9l1NOR/mv82qWoghCpJK55OnwsnumYBR1qW8I6p5wa5w==</Q><DP>gGh+EJF1rL8rpX+Qok5/GqDH3nIgnSzwYVCUfxeS8Iw6Xy1Hqf31HpbiG3cee43POArUY/oBzfZI0dEbmQEj/Q==</DP><DQ>HTGLbVuSuOOWGLpLm/RkYjF37Lu/0mfxFvs9Xj3QDDmIV5phlqnzhYPQ9TkJ8IfafM74+emdGKhf+nUJXbVl4w==</DQ><InverseQ>we3/3g+gUE1fp9g4BFA1jOI/vcKcX62RGFzb1P2ZvDCxz4bGvHwxU7L5sGbHV4eC82/ln/iBHytfo0b+Pqw9kg==</InverseQ><D>RXJfxXuE0ZtTkeNES509PqmCskBCt4lqie8v9RTNaGcuHcfGxRnCoU3vq446TEiEPi0kOmj8tqQ381IdV+OR/7VNXUAamHlNXyZMtenWjDBqcmiWRySLNHUg9yCELeeGdBQ6tpcNfLwm9hNQlIIc6RgvWAcRxvIPVPNF3jyXcnE=</D></RSAKeyValue>",
//                            ApiKey = "a98ceaf5-416d-42c0-ab46-f79c4d5d9a8b",
//                            CIFAuthNickname = "56456456",
//                            CIFAuthPassword = "3FF8C54BC5FAE30F7570CE35F79E26173B977157",
//                            BasicAuthUsername = "ali71",
//                            BasicAuthPassword = "40BD001563085FC35165329EA1FF5C5ECBDBBEEF",
//                            BasicAuthGateIndex = "شاخص",
//                            BasicAuthGateType = "نوع",
//                            RedirectAddresses = string.Empty,
//                            ArdInvoiceVerificationTimeout = null,
//                            Name = "Ali_Test1400",
//                            SharedSecret = string.Empty,
//                            OrganizationCode = "0851" ,
//                            ValidAccounts = "Mojaz",
//                            SSOClientId = string.Empty,
//                            MobileNumber = "09389045275",
//                            CIFStaticPassword = "356A192B7913B04C54574D18C28D46E6395428AB",
//                            Enabled =true
//                        }
//                 }
//            };

//            dbContext.Customers.Add(customer);

//            #endregion

//            dbContext.SaveChanges();
//            return dbContext;
//        }

//    }
//}
