using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Pichak.InquiryCheque.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Pichak.InquiryCheque.Builders.ResponseModelBuilder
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
                requestTraceId= RandomGenerator.StringMaker.Get(),
                bankCode= RandomGenerator.StringMaker.Get(),
                amount= RandomGenerator.StringMaker.Get(),
                blockStatus= RandomGenerator.IntegerMaker.Get(),
                branchCode= RandomGenerator.StringMaker.Get(),
                chequeMedia= RandomGenerator.IntegerMaker.Get(),
                chequeStatus= RandomGenerator.IntegerMaker.Get(),
                chequeType= RandomGenerator.IntegerMaker.Get(),
                currency= RandomGenerator.IntegerMaker.Get(),
                description= RandomGenerator.StringMaker.Get(),
                dueDate= RandomGenerator.StringMaker.Get(),
                fromIban= RandomGenerator.StringMaker.Get(),
                guaranteeStatus= RandomGenerator.IntegerMaker.Get(),
                holders= new List<PichakHolder>
                { 
                    new PichakHolder
                    { 
                        idCode= RandomGenerator.StringMaker.Get(),
                        idType= RandomGenerator.IntegerMaker.Get(),
                        name= RandomGenerator.StringMaker.Get(),
                    }
                },
                issueDate= RandomGenerator.StringMaker.Get(),
                locked= RandomGenerator.IntegerMaker.Get(),
                lockerBankCode= RandomGenerator.StringMaker.Get(),
                lockerBranchCode= RandomGenerator.StringMaker.Get(),
                reason= RandomGenerator.StringMaker.Get(),
                sayadId= RandomGenerator.StringMaker.Get(),
                serialNo= RandomGenerator.StringMaker.Get(),
                seriesNo= RandomGenerator.StringMaker.Get(),
                signers=new List<PichakSigner>
                { 
                    new PichakSigner
                    { 
                        legalStamp= RandomGenerator.StringMaker.Get(),
                        name=RandomGenerator.StringMaker.Get(),
                    }
                },
                toIban= RandomGenerator.StringMaker.Get(26),
            };
        }
    }
}
