using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Harim.Issuer.v2.Models.SubModels
{
    public static class Card
    {
        private static Dictionary<string, string> _dictionary = new Dictionary<string, string>();

        public static void GetCards()
        {
            if (!File.Exists("D:\\Cards.cs")) return;

            var lines = File.ReadAllLines("D:\\Cards.cs");
            _dictionary = lines.Select(a => new
                {
                    cardNum = a.Split(',')[0].Replace("\"", ""),
                    Mobile = a.Split(',')[1].Replace("\"", "")
                })
                .Where(a => a.Mobile != "0")
                .ToDictionary(item => item.cardNum, item => item.Mobile);
        }

        public static string GetPhoneNumber(string cardNumber)
        {
            string mobileNumber = null;
            try
            {
                mobileNumber = _dictionary[cardNumber];
            }
            catch (Exception e)
            {
            }

            return mobileNumber;
        }

        public static async Task UpdateValue(string cardNum, string mobileNum)
        {
            try
            {
                _dictionary[cardNum] = mobileNum;
            }
            catch (Exception ex)
            {

            }
        }      
    }
}
