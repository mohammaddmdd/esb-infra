using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models;
using Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Models.SubModels;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Chakad.InquiryChequeInfo.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilderSuccess
    {
        public InputTest OutFlowValidListData
        {
            get
            {
                return new InputTest()
                {
                    RsCode = new[] { RsCodeResource.SuccessResult.ToInt() },
                    RequestBody = BuildValidModel().ToJson()
                };
            }
        }

        #region PrivateMethods

        private ResponseTest BuildValidModel()
        {
            return new ResponseTest
            {
                Amount = RandomGenerator.LongMaker.Get(),
                BankCode = RandomGenerator.StringMaker.Get(),
                BlockStatus = RandomGenerator.IntegerMaker.Get(),
                BranchCode = RandomGenerator.StringMaker.Get(),
                ChequeStatus = RandomGenerator.IntegerMaker.Get(),
                Currency = RandomGenerator.IntegerMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(),
                DueDate = RandomGenerator.StringMaker.GetDateTimeNow(),
                FromIban=RandomGenerator.StringMaker.Get(),  
                IssueDate=RandomGenerator.StringMaker.GetDateTimeNow(),
                SayadId=RandomGenerator.StringMaker.Get(),
                Reason=RandomGenerator.IntegerMaker.Get(),
                SerialNo=RandomGenerator.StringMaker.Get(),
                SeriesNo=RandomGenerator.StringMaker.Get(),
                GuaranteeStatus=RandomGenerator.IntegerMaker.Get(),
                Locked=RandomGenerator.IntegerMaker.Get(),
                Chain=new List<ChainResponseTest>
                {
                    new ChainResponseTest
                    {
                        Customers = new List<CustomerResponseTest>
                        {
                            new CustomerResponseTest
                            {
                                IdCode=RandomGenerator.StringMaker.Get(),
                                IdType=RandomGenerator.IntegerMaker.Get(),
                                Name=RandomGenerator.StringMaker.Get(),
                                ShahabId=RandomGenerator.StringMaker.Get()
                            }
                        },
                        RoleType=RandomGenerator.IntegerMaker.Get(),
                    }
                },
                Holders=new List<HolderResponseTest>
                {
                    new HolderResponseTest
                    {
                        IdCode= RandomGenerator.StringMaker.Get(),
                        Name = RandomGenerator.StringMaker.Get(),
                        IdType = RandomGenerator.IntegerMaker.Get(),
                    },                  
                },
                Signers=new List<SignerResponseTest>
                {
                    new SignerResponseTest
                    {
                        LegalStamp=RandomGenerator.IntegerMaker.Get(),
                        Name= RandomGenerator.StringMaker.Get(),
                    }
                }
            };

        }

        #endregion
    }
}
