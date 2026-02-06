
using ServiceBus.ApiGateway.BTM.Helpers;
using System.Collections.Generic;
using Test.Unit.Mediators.Core.Inquiry.InquiaryFinalTrxStatusEnd.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Core.InquiaryFinalTrxStatusEnd.Builders
{
    public class SearchGroupPayaDetailsBuilder
    {
        public static string BuildSearchGroupPayaDetails
        {
            get
            {
                return new SearchGroupPayaDetailsResponseModel
                {
                    IsSuccess = RandomGenerator.BoolMaker.Get(),
                    RsCode = RandomGenerator.IntegerMaker.Get(),
                    Message = RandomGenerator.StringMaker.Get(),
                    ResultData = new ResultData
                    {
                        SearchGroupPaya = new List<ResultSearchGroupPaya>
                        {
                            new ResultSearchGroupPaya
                            {
                                EndNew = RandomGenerator.StringMaker.Get(),
                                Amount = RandomGenerator.DecimalMaker.Get(),
                                DestinationIban = RandomGenerator.StringMaker.Get(),
                                TransactionId = RandomGenerator.StringMaker.Get(),
                                NewFormatState = RandomGenerator.StringMaker.Get(),
                                IsSuccess = RandomGenerator.BoolMaker.Get()
                            },
                            new ResultSearchGroupPaya
                            {
                                EndNew = RandomGenerator.StringMaker.Get(),
                                Amount = RandomGenerator.DecimalMaker.Get(),
                                DestinationIban = RandomGenerator.StringMaker.Get(),
                                TransactionId = RandomGenerator.StringMaker.Get(),
                                NewFormatState = RandomGenerator.StringMaker.Get(),
                                IsSuccess = RandomGenerator.BoolMaker.Get()
                            }
                        }
                    }
                }.ToJson();
            }
        }
    }
}
