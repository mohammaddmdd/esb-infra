using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;

namespace Test.Unit.Mediators.Cbi.Mana.CardModify.Models.SubModels
{
    public class CardInfoOutputRequestTest
    {
        [JsonProperty("pan")]
        public long Pan { get; set; }

        public static CardInfoOutputRequestTest Create(string pan)
        {
            return !string.IsNullOrWhiteSpace(pan)
                ? new CardInfoOutputRequestTest()
                {
                    Pan = pan.ToSafeLong()
                } 
                : null;
        }
    }
}
