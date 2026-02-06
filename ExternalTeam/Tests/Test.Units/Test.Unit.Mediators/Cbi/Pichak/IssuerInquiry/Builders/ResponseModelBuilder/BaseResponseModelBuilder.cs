using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Pichak.IssuerInquiry.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public ResponseTest ValidModel { get; }

        public BaseResponseModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        private ResponseTest BuildValidModel()
        {
            return new ResponseTest
            {
                Amount = RandomGenerator.StringMaker.Get(),
                BankCode= RandomGenerator.StringMaker.Get(),
                BlockStatus= RandomGenerator.IntegerMaker.Get(),
                BranchCode= RandomGenerator.StringMaker.Get(),
                ChequeMedia= RandomGenerator.IntegerMaker.Get(),
                ChequeStatus=RandomGenerator.IntegerMaker.Get(),
                ChequeType=RandomGenerator.IntegerMaker.Get(),
                Currency=RandomGenerator.StringMaker.Get(),
                Description=RandomGenerator.StringMaker.Get(),
                DueDate=RandomGenerator.StringMaker.Get(),
                FromIban=RandomGenerator.StringMaker.Get(),
                GuaranteeStatus=RandomGenerator.IntegerMaker.Get(),
                IssueDate=RandomGenerator.StringMaker.Get(),
                Locked=RandomGenerator.IntegerMaker.Get(),
                Reason=RandomGenerator.StringMaker.Get(),
                SayadId=RandomGenerator.StringMaker.Get(),
                SerialNo=RandomGenerator.StringMaker.Get(),
                SeriesNo=RandomGenerator.StringMaker.Get(),
                Receivers=new List<Receiver>
                { 
                    new Receiver()
                    { 
                        IdCode= RandomGenerator.StringMaker.Get(),
                        IdType= RandomGenerator.IntegerMaker.Get(),
                        Name= RandomGenerator.StringMaker.Get(),
                        ShahabId= RandomGenerator.StringMaker.Get(),
                    }
                }
            };
        }                
    }            
}
