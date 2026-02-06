using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace SignTestSample
{

   

    class Program
    {

        private static X509Certificate2 GetCertificate(string certificateFingerPrint)
        {
            try
            {

                X509Certificate2 certificate;


                var certCollectionStore = new X509Store(StoreName.My, StoreLocation.LocalMachine);
                certCollectionStore.Open(OpenFlags.ReadOnly);
                var collection = certCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, certificateFingerPrint, false);
                if (collection.Count == 0)
                {
                    certCollectionStore = new X509Store(StoreName.My, StoreLocation.CurrentUser);
                    certCollectionStore.Open(OpenFlags.ReadOnly);
                    certCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, certificateFingerPrint, false);
                    collection = certCollectionStore.Certificates.Find(X509FindType.FindByThumbprint, certificateFingerPrint, false);
                }

                if (collection.Count == 0)
                    throw new Exception($"Specified certificate not found : {certificateFingerPrint}");

                certificate = collection[0];
                certCollectionStore.Close();
                var cert = certificate.Export(X509ContentType.Pfx, "1qazZAQ!");

                return certificate;
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private static HttpClient _httpClient;
        static void Main(string[] args)
        {
            //SendFile();
            //SendHttpReq();
            var aa = new Uri("http://10.100.8.22:12000/SmsNotifStatus/Upsert/sadsad?q=2&p=1");
            var a1 = string.Join("", aa.Segments);
            var a2 = aa.GetLeftPart(UriPartial.Query);

            try
            {
                var d = new Dictionary<string, string>();
                d.Add("test", "0");
                d.Add("Test", "1");
                d.Add("tEst", "1");

                var a = d.ContainsKey("tEst");
                var aaa = d.ContainsKey("teSt");

                Console.WriteLine("try");
                throw new Exception("aaaaa");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
            finally
            {
                Console.WriteLine("finally");
            }


            var data = @"<?xml version=""1.0"" encoding=""UTF-8""?><Document><pacs.008.001.01><GrpHdr><MsgId>BKBPIRTHXXX14000714000005947</MsgId><CreDtTm>1400-07-14T13:39:55</CreDtTm><NbOfTxs>1</NbOfTxs><TtlIntrBkSttlmAmtCcy=""IRR"">17</TtlIntrBkSttlmAmt><IntrBkSttlmDt>1400-07-14</IntrBkSttlmDt><SttlmInf><SttlmMtd>CLRG</SttlmMtd></SttlmInf></GrpHdr><CdtTrfTxInf><PmtId><InstrId>14000714000005945</InstrId><EndToEndId>14000714573000005945</EndToEndId><TxId>BKBP14000714133955000005945</TxId></PmtId><PmtTpInf><SvcLvl><Cd>SEPA</Cd></SvcLvl><LclInstrm><Prtry>INST</Prtry></LclInstrm></PmtTpInf><IntrBkSttlmAmtCcy=""IRR"">17</IntrBkSttlmAmt><AccptncDtTm>1400-07-14T13:39:55</AccptncDtTm><ChrgBr>SLEV</ChrgBr><Dbtr><Nm>test</Nm><PstlAdr><AdrLine>1234567888</AdrLine><Ctry>IR</Ctry></PstlAdr><Id><PrvtId><OthrId><Id>1454325692</Id><IdTp>B0000001-P01</IdTp></OthrId></PrvtId></Id></Dbtr><DbtrAcct><Id><IBAN>IR310570000115100010220601</IBAN></Id></DbtrAcct><DbtrAgt><FinInstnId><BIC>BKBPIRTHXXX</BIC></FinInstnId></DbtrAgt><CdtrAgt><FinInstnId><BIC>BSIRIRTHXXX</BIC></FinInstnId></CdtrAgt><Cdtr><Nm>داتین</Nm><PstlAdr><Ctry>IR</Ctry></PstlAdr></Cdtr><CdtrAcct><Id><IBAN>IR760190000000100012741009</IBAN></Id></CdtrAcct><Purp><Cd>IPAY</Cd></Purp></CdtTrfTxInf></pacs.008.001.01></Document>";
            //var data = @"<?xml version=""1.0"" encoding=""UTF-8""?><Document><pacs.008.001.01><GrpHdr><MsgId>BKBPIRTHXXX14000714000005945</MsgId><CreDtTm>1400-07-14T13:39:55</CreDtTm><NbOfTxs>1</NbOfTxs><TtlIntrBkSttlmAmtCcy=""IRR"">17</TtlIntrBkSttlmAmt><IntrBkSttlmDt>1400-07-14</IntrBkSttlmDt><SttlmInf><SttlmMtd>CLRG</SttlmMtd></SttlmInf></GrpHdr><CdtTrfTxInf><PmtId><InstrId>14000714000005945</InstrId><EndToEndId>14000714573000005945</EndToEndId><TxId>BKBP14000714133955000005945</TxId></PmtId><PmtTpInf><SvcLvl><Cd>SEPA</Cd></SvcLvl><LclInstrm><Prtry>INST</Prtry></LclInstrm></PmtTpInf><IntrBkSttlmAmtCcy=""IRR"">17</IntrBkSttlmAmt><AccptncDtTm>1400-07-14T13:39:55</AccptncDtTm><ChrgBr>SLEV</ChrgBr><Dbtr><Nm>حميدرضاماينم</Nm><PstlAdr><AdrLine>1234567888</AdrLine><Ctry>IR</Ctry></PstlAdr><Id><PrvtId><OthrId><Id>1454325692</Id><IdTp>B0000001-P01</IdTp></OthrId></PrvtId></Id></Dbtr><DbtrAcct><Id><IBAN>IR310570000115100010220601</IBAN></Id></DbtrAcct><DbtrAgt><FinInstnId><BIC>BKBPIRTHXXX</BIC></FinInstnId></DbtrAgt><CdtrAgt><FinInstnId><BIC>BSIRIRTHXXX</BIC></FinInstnId></CdtrAgt><Cdtr><Nm>کاربرداتین</Nm><PstlAdr><Ctry>IR</Ctry></PstlAdr></Cdtr><CdtrAcct><Id><IBAN>IR760190000000100012741009</IBAN></Id></CdtrAcct><Purp><Cd>IPAY</Cd></Purp></CdtTrfTxInf></pacs.008.001.01></Document>";          
            var sha1Hasher = new SHA1Managed();
            var dataByte = Encoding.UTF8.GetBytes(data);
            var hash = sha1Hasher.ComputeHash(dataByte);

            var cert = GetCertificate("d469e4d6bd00bc1f2075ca3c540460aed2befd2b");
            byte[] signData;

            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString(cert.PrivateKey.ToXmlString(true));
                var vv = CryptoConfig.MapNameToOID("SHA256");
                signData = rsa.SignData(hash, CryptoConfig.MapNameToOID(cert.SignatureAlgorithm.FriendlyName));
            }
            var ppppp= Convert.ToBase64String(signData);

                       
            string p;
            using (var rsa = new RSACryptoServiceProvider())
            {

                rsa.FromXmlString("<RSAKeyValue><Modulus>zrmK8Sn+9OT2twInZGC/UGpGTD1Vn3QnhUj65Cbss81KYMmTqSHy6xkH9cy2J+N4qjN/ySa+qj3SoHlg4nEu3KcVaSmmry6CCOnSsond7ZFZ26jB+RAKDX29dRdRnq7DFoCm3rFm8E4NqOCJiLZdZ7olxZRO50rcHvDYgOjisiZUj+96PThr1hh35A/7VhOIYUxHnbsZI1rMLIu5inmYomGIhzXnZASoZkqbjV6Xy1cLX2RL8KkKoV8V88BTWIGKv5lbqdT6a7dUf9cU8cAnbwA/Wny9UA7Px8GYppg+QKHtxZpZd5KbM1bmO6Akinvp+3jeY8uBxxwTWz2ZjkWJiw==</Modulus><Exponent>AQAB</Exponent><P>87cQYCS6/p3R1jHoyQoVKjByQsb09wnckYTv6oy8q6g+/EbC4UHujKCyVh9lJ1Qkq7ushVxrq0LUS11+wcX9LYdHiOmok+uFf6M0vEbX8aQdDt2TFDy7ovcYb2tcngx9WX4uzdk0Oi0iaDF+7C9f8FqScKbUWptwOwfKl9LaNmM=</P><Q>2SUmcqC6F6sL+15GotVXzGkfbTl0mjjCTctSUJTaiJKa0nNBA5QRj2b44znmPbQwE7j/Gqwg2uFy2wf09btWvrzxtG5ujOXNHtThlqBY9o52Z6nVhtR7UNYpVvsDZu2CKzEha6CeDYmV2XmjmFn1T4cCsKU6o3h5XVNYVGhBlLk=</Q><DP>rzof/ABsskSmamrYBDPLo9nRTVHfLv9YJwh9txYZURJWtuvpkivlaBbiIinQgMZu10rIb9pTT39tRAKk8I15yxJIzJezLSdZhLvDXttQx9xHSDjnVtWT00f1uaZnoPs55O5kmHxioLFy25c6unYVdKqqP3SzmbHIr6iacS6Y1iE=</DP><DQ>nks9tuxCHITdbDYyqft6UJIFjdsHjHF5+7oPXJzWnh65bFcGevRSxMYdA5AurqaPMaF3nlsCbG1TDCbFxOj3eH5GePDT+DSBjktD1Ek58SqzWChvdyWoa6pjYnwD4+GaNaBQK6Rf86Brs6i/wI07jeju5hTdJVPqrUTXrFiADkk=</DQ><InverseQ>vc0h6rebg7BhDYbidwOSph83xqvB5DP2xuv7TxcZavzWtyP4NjSDcVQ6rsgGKDLBrigXx4V8A6Pxe9I9tlONxITfiqvtqofcSynNB9shFaBcx6lFx6ia+1GD4p7Spl0cQAP5uHolSI4l1ONCWld65v1EC7tvpZwWcUH1DbhohQs=</InverseQ><D>d7TdjjUhXDJR4zuuD+QuJKTFvFQwBru+PuI51m/r1VplXZKcnO35usWt5Fn8iTChqP1VW+fBtNdD5oUi4z1jQ4bFUTY7PWoTBpJP3e8TwgPPIvGgEVeGWrWbRfiQ3PCaK6en+YCE+VZZdpc/TRk9EVmrkbQF1M12lbwlwtAYpcudgSbGYwWLvtJdimiY6r4d4KheL00M/8gSqqUsPBQMzB6+KuJwtEhR+GEW/sy3MlFcILl7YldRKRb5M0+NVpcmFI9ePztOjKcQ+YBXXMICfj0INaKNChL5YR8vYtyr3gkiDTQzPj9mmN1Mshbs1n3LNl64Gsyg/t2WeEL6ZxPfIQ==</D></RSAKeyValue>");           
                signData = rsa.SignData(hash, CryptoConfig.MapNameToOID("SHA256"));
                 p = Convert.ToBase64String(signData);
            }
           

             //signData= Convert.FromBase64String("eqNCRCgjAIyWRAnBfbR3jI2EfaZMd+R/EpS64tZRijigySRsugEbDMfggGqvDyHtqh26/stblP8v5pU9MC8EORQz3SaKyvYDV9tq6a/AKmoMYShDV9BoT/SmNrRERL+DTeA5OPXqwit0j1/XsaU9cSjewerg6fRFg8S4EVAdD8duKoCi7R5pw2rK9R31ufq/m6SnL94DwxePPqSkSVBg3rIV8dQzlbK18DlIQOPzj1mcuHrJCIF8KeO0Rf8kOJnzH0djtl56Ax2vCiajNim1KsIo3gYR6G8ArAhuScvvvB77LV4YdNr0UQdEFYLTmaBN1eZlPoFNr8GPAFyrJEpsow==");
             signData = Convert.FromBase64String(p);
            //var f = signData1.SequenceEqual(signData);
            using (var rsa = new RSACryptoServiceProvider())
            {
                rsa.FromXmlString("<RSAKeyValue><Modulus>zrmK8Sn+9OT2twInZGC/UGpGTD1Vn3QnhUj65Cbss81KYMmTqSHy6xkH9cy2J+N4qjN/ySa+qj3SoHlg4nEu3KcVaSmmry6CCOnSsond7ZFZ26jB+RAKDX29dRdRnq7DFoCm3rFm8E4NqOCJiLZdZ7olxZRO50rcHvDYgOjisiZUj+96PThr1hh35A/7VhOIYUxHnbsZI1rMLIu5inmYomGIhzXnZASoZkqbjV6Xy1cLX2RL8KkKoV8V88BTWIGKv5lbqdT6a7dUf9cU8cAnbwA/Wny9UA7Px8GYppg+QKHtxZpZd5KbM1bmO6Akinvp+3jeY8uBxxwTWz2ZjkWJiw==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>");
                var flagData = rsa.VerifyData(hash, new SHA256CryptoServiceProvider(), signData);
                var flagHash = rsa.VerifyHash(hash, CryptoConfig.MapNameToOID("SHA256"), signData);

            }

            using (var rsa = new RSACryptoServiceProvider())
            {

                rsa.FromXmlString("<RSAKeyValue><Modulus>zrmK8Sn+9OT2twInZGC/UGpGTD1Vn3QnhUj65Cbss81KYMmTqSHy6xkH9cy2J+N4qjN/ySa+qj3SoHlg4nEu3KcVaSmmry6CCOnSsond7ZFZ26jB+RAKDX29dRdRnq7DFoCm3rFm8E4NqOCJiLZdZ7olxZRO50rcHvDYgOjisiZUj+96PThr1hh35A/7VhOIYUxHnbsZI1rMLIu5inmYomGIhzXnZASoZkqbjV6Xy1cLX2RL8KkKoV8V88BTWIGKv5lbqdT6a7dUf9cU8cAnbwA/Wny9UA7Px8GYppg+QKHtxZpZd5KbM1bmO6Akinvp+3jeY8uBxxwTWz2ZjkWJiw==</Modulus><Exponent>AQAB</Exponent><P>87cQYCS6/p3R1jHoyQoVKjByQsb09wnckYTv6oy8q6g+/EbC4UHujKCyVh9lJ1Qkq7ushVxrq0LUS11+wcX9LYdHiOmok+uFf6M0vEbX8aQdDt2TFDy7ovcYb2tcngx9WX4uzdk0Oi0iaDF+7C9f8FqScKbUWptwOwfKl9LaNmM=</P><Q>2SUmcqC6F6sL+15GotVXzGkfbTl0mjjCTctSUJTaiJKa0nNBA5QRj2b44znmPbQwE7j/Gqwg2uFy2wf09btWvrzxtG5ujOXNHtThlqBY9o52Z6nVhtR7UNYpVvsDZu2CKzEha6CeDYmV2XmjmFn1T4cCsKU6o3h5XVNYVGhBlLk=</Q><DP>rzof/ABsskSmamrYBDPLo9nRTVHfLv9YJwh9txYZURJWtuvpkivlaBbiIinQgMZu10rIb9pTT39tRAKk8I15yxJIzJezLSdZhLvDXttQx9xHSDjnVtWT00f1uaZnoPs55O5kmHxioLFy25c6unYVdKqqP3SzmbHIr6iacS6Y1iE=</DP><DQ>nks9tuxCHITdbDYyqft6UJIFjdsHjHF5+7oPXJzWnh65bFcGevRSxMYdA5AurqaPMaF3nlsCbG1TDCbFxOj3eH5GePDT+DSBjktD1Ek58SqzWChvdyWoa6pjYnwD4+GaNaBQK6Rf86Brs6i/wI07jeju5hTdJVPqrUTXrFiADkk=</DQ><InverseQ>vc0h6rebg7BhDYbidwOSph83xqvB5DP2xuv7TxcZavzWtyP4NjSDcVQ6rsgGKDLBrigXx4V8A6Pxe9I9tlONxITfiqvtqofcSynNB9shFaBcx6lFx6ia+1GD4p7Spl0cQAP5uHolSI4l1ONCWld65v1EC7tvpZwWcUH1DbhohQs=</InverseQ><D>d7TdjjUhXDJR4zuuD+QuJKTFvFQwBru+PuI51m/r1VplXZKcnO35usWt5Fn8iTChqP1VW+fBtNdD5oUi4z1jQ4bFUTY7PWoTBpJP3e8TwgPPIvGgEVeGWrWbRfiQ3PCaK6en+YCE+VZZdpc/TRk9EVmrkbQF1M12lbwlwtAYpcudgSbGYwWLvtJdimiY6r4d4KheL00M/8gSqqUsPBQMzB6+KuJwtEhR+GEW/sy3MlFcILl7YldRKRb5M0+NVpcmFI9ePztOjKcQ+YBXXMICfj0INaKNChL5YR8vYtyr3gkiDTQzPj9mmN1Mshbs1n3LNl64Gsyg/t2WeEL6ZxPfIQ==</D></RSAKeyValue>");
                signData = rsa.SignData(dataByte, new SHA1CryptoServiceProvider());
                p = Convert.ToBase64String(signData);
            }

            using (var rsa = new RSACryptoServiceProvider())
            {
                var mm = SHA1.Create();
                hash = mm.ComputeHash(dataByte);
                rsa.FromXmlString("<RSAKeyValue><Modulus>zrmK8Sn+9OT2twInZGC/UGpGTD1Vn3QnhUj65Cbss81KYMmTqSHy6xkH9cy2J+N4qjN/ySa+qj3SoHlg4nEu3KcVaSmmry6CCOnSsond7ZFZ26jB+RAKDX29dRdRnq7DFoCm3rFm8E4NqOCJiLZdZ7olxZRO50rcHvDYgOjisiZUj+96PThr1hh35A/7VhOIYUxHnbsZI1rMLIu5inmYomGIhzXnZASoZkqbjV6Xy1cLX2RL8KkKoV8V88BTWIGKv5lbqdT6a7dUf9cU8cAnbwA/Wny9UA7Px8GYppg+QKHtxZpZd5KbM1bmO6Akinvp+3jeY8uBxxwTWz2ZjkWJiw==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>");
                var flagData = rsa.VerifyData(dataByte, CryptoConfig.MapNameToOID("SHA1"), signData);
                var flagHash = rsa.VerifyHash(hash, "SHA1", signData);
                var flag = rsa.VerifyData(dataByte, SHA1.Create(), signData);
            }

            //GetCards();
            //ReadDeathFile();
            //var res = ValidateNationalCode("7731689951");
            //GenerateBillNumber();
            //SendHttpReq();
            //SendFile();
            Console.ReadKey();
        }

        private const string PrivateKey = "<RSAKeyValue><Modulus>o05KQRmveMpsLf2Fh1EK2zpp9jeQFPsdL4FB5jbOIj+72jW4zVG66ppctrxIenNDuM6DIM2se2NkgOjzUvQYNm0W8dQxL720BIB5XUDjS66fvy/seL1O4qLXsf/veHAxTns6IsJMwINwmX3d/1Bkgn4ZMP2LCKREofuIT9ZywHs=</Modulus><Exponent>AQAB</Exponent><P>zzYuQtNd/cYf6XqyT03MlX2fpC9FAvQXDzdWG9La8W1230BrdK4LPHF9pdtDcb8nzhcJDOsNa3RidbJWonfvTQ==</P><Q>ycGoIF4pv29GmifooOTutimvPACpsvKtcfUoPI5iDJ9l1NOR/mv82qWoghCpJK55OnwsnumYBR1qW8I6p5wa5w==</Q><DP>gGh+EJF1rL8rpX+Qok5/GqDH3nIgnSzwYVCUfxeS8Iw6Xy1Hqf31HpbiG3cee43POArUY/oBzfZI0dEbmQEj/Q==</DP><DQ>HTGLbVuSuOOWGLpLm/RkYjF37Lu/0mfxFvs9Xj3QDDmIV5phlqnzhYPQ9TkJ8IfafM74+emdGKhf+nUJXbVl4w==</DQ><InverseQ>we3/3g+gUE1fp9g4BFA1jOI/vcKcX62RGFzb1P2ZvDCxz4bGvHwxU7L5sGbHV4eC82/ln/iBHytfo0b+Pqw9kg==</InverseQ><D>RXJfxXuE0ZtTkeNES509PqmCskBCt4lqie8v9RTNaGcuHcfGxRnCoU3vq446TEiEPi0kOmj8tqQ381IdV+OR/7VNXUAamHlNXyZMtenWjDBqcmiWRySLNHUg9yCELeeGdBQ6tpcNfLwm9hNQlIIc6RgvWAcRxvIPVPNF3jyXcnE=</D></RSAKeyValue>";
        private const string Url = "http://localhost:12000/Charging/reverse";
        private const string ApiKey = "11111111-1111-1111-1111-111111111111";
        private static Dictionary<string, string> dictionary;
        public static void GetCards()
        {
            var lines = File.ReadAllLines("D:\\Cards.cs");
            dictionary = lines
                .ToDictionary(item => item.Split(',')[0].Replace("\"", ""),
                    item => item.Split(',')[1].Replace("\"", ""));
            //dictionary["5022291071012049"] = "1";
            var myCardNum = dictionary["5022291071012049"];
            while (true)
            {
                var thread = new Thread(SecondFoo);
                var thread2 = new Thread(FirstFoo);
                var thread3 = new Thread(SecondFoo);
                var thread4 = new Thread(FirstFoo);
                var thread5 = new Thread(SecondFoo);
                var thread6 = new Thread(FirstFoo);
                thread.Start();
                thread2.Start();
                thread3.Start();
                thread4.Start();
                thread5.Start();
                thread6.Start();
            }



        }


        public static void SecondFoo()
        {
            try
            {
                var myCardNum = dictionary["5022291071012049"];
                var s = dictionary[DateTime.Now.Hour.ToString()];
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
        public static void FirstFoo()
        {
            try
            {
                dictionary[DateTime.Now.Hour.ToString()] = Guid.NewGuid().ToString();
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        public static bool ValidateNationalCode(string input)
        {
            if (!int.TryParse(input, out _))
                return false;

            input = input.PadLeft(10, '0');
            var sum = input.Substring(0, 9)
                .Select((a, index) => Math.Abs(int.Parse(a.ToString()) * (index - 10)))
                .Aggregate((a, b) => a + b);

            var controllingData = int.Parse(input.Substring(9, 1));
            var mod = sum % 11;
            var x = mod < 2 ? controllingData == mod : controllingData == 11 - mod;


            return x;
        }
        private static void GenerateBillNumber()
        {

            int GetStringCheckSum(string input)
            {
                return input.Sum(c => c - 48);
            }

            //var randomUniqueValue = Guid.NewGuid().ToString().Replace("-", string.Empty);
            var uniqueValue = $"1003C3d3fc4cf2d1e4d229c3fc9dd17bcfebc";
            var checkSumValue = GetStringCheckSum(uniqueValue);
            //var billSerialNumber = $"{1003}/{uniqueValue}/{checkSumValue + 1}";
        }

        private static void ReadDeathFile()
        {
            var files = File.ReadAllLines("D:\\DeathInquiry-139800801-13990531.txt");
            var period = files.Select(a => a.Split(',')[0]);
            var dist = period.Distinct();

            var selectedDist = dist.Select(a => new
            {
                Date = a.Substring(0, 8),
                year = a.Substring(0, 4),
                Month = a.Substring(4, 2),
                Day = a.Substring(6, 2)
            });
            var ss = selectedDist.GroupBy(a => new { a.year, a.Month, }).Select(a => new
            {
                a.Key.year,
                a.Key.Month,
                count = a.Count()
            });
            File.WriteAllLines("D:\\TotalDist.txt", dist);
        }


        private static void SendHttpReq()
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;
            var body1 = "   " + JsonConvert.SerializeObject(new { Guid = "esbfn22020040212493338760bc6c5d92ea4c92942f4d3b78a0537e", ProductItems = "6846", TraceNo = "2", ReferenceNo = "11" }) + "   ttttttt";
            var body2 = "   " + JsonConvert.SerializeObject(new { Guid = "esbfn22020040212493338760bc6c5d92ea4c92942f4d3b78a0537e", ProductItems = "6846", TraceNo = "2", ReferenceNo = "11" }) + "   ttttttt";
            var body = body1 +"#"+ body2;

            var bodyBytes = Encoding.UTF8.GetBytes(body);
            var uri = new Uri(Url);
            var pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
            var dataToSign = Encoding.UTF8.GetBytes($"POST#{pathAndQuery}#{ApiKey}#").Concat(bodyBytes).ToArray();
            //var stringData = Encoding.UTF8.GetString(Encoding.UTF8.GetBytes($"POST#{pathAndQuery}#{ApiKey}#").Concat(bodyBytes).ToArray());
            var rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(PrivateKey);
            var rsaParams = rsa.ExportParameters(true);
            var signedData = SignWithRsa.HashAndSignBytes(dataToSign, rsaParams);

            var strSignedData = Convert.ToBase64String(signedData);

            var headers = new Dictionary<string, string> { { "ApiKey", ApiKey }, { "Signature", strSignedData } };

            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 |
                                                   SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            using (_httpClient = new HttpClient())
            using (var httpRequest = CreateHttpRequest(headers, uri))
            {
                if (httpRequest.Method != HttpMethod.Get)
                {
                    //var fileContents = bodyBytes;
                    //var byteArrayContent = new ByteArrayContent(fileContents);

                     //byteArrayContent.Headers.Add("Content-Type", "application/json");
                    //httpRequest.Content = byteArrayContent;
                        

                }

                var httpResponse = _httpClient.SendAsync(httpRequest).Result;
                var responseBody = httpResponse.Content.ReadAsStringAsync().Result;

                Console.WriteLine(responseBody);
            }

        }

        private static void SendFile()
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, cert, chain, sslPolicyErrors) => true;

            var body1 = File.ReadAllText("D:\\test.txt");
            var body2 = File.ReadAllText("D:\\test2.txt");
            var body = body1 + "#" + body2;
            //body.Trim();
            var bodyBytes = Encoding.UTF8.GetBytes(body);
            var uri = new Uri(Url);
            var pathAndQuery = Regex.Replace(uri.ToString(), uri.Scheme + "://" + uri.Authority, "");
            var dataToSign =
                Encoding.UTF8
                    .GetBytes($"POST#{pathAndQuery}#{ApiKey}#")
                    .Concat(bodyBytes).ToArray();

            var rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(PrivateKey);
            var rsaParams = rsa.ExportParameters(true);
            var signedData = SignWithRsa.HashAndSignBytes(dataToSign, rsaParams);

            var strSignedData = Convert.ToBase64String(signedData);


            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 |
                                                   SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;

            using (_httpClient = new HttpClient())
            {
                var form = new MultipartFormDataContent();
                var filesBytes1 = Encoding.UTF8.GetBytes(body1);
                var filesBytes2 = Encoding.UTF8.GetBytes(body2);
                form.Headers.Add("ApiKey", ApiKey);
                form.Headers.Add("Signature", strSignedData);
                form.Add(new ByteArrayContent(filesBytes1, 0, filesBytes1.Length), "cheque", "cheque.json");
                form.Add(new ByteArrayContent(filesBytes2, 0, filesBytes2.Length), "cheque1", "cheque1.json");

                var response = _httpClient.PostAsync(Url, form).Result;
                var responseBody = response.Content.ReadAsStringAsync().Result;

                Console.WriteLine(responseBody);
            }
        }

        private static HttpRequestMessage CreateHttpRequest(Dictionary<string, string> headers, Uri uri)
        {
            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod("POST"),
                RequestUri = uri
            };

            headers.ToList().ForEach(a => { httpRequest.Headers.Add(a.Key, a.Value); });

            return httpRequest;

        }
    }

    class SignWithRsa
    {
        public static byte[] HashAndSignBytes(byte[] dataToSign, RSAParameters key)
        {
            try
            {
                // Create a new instance of RSACryptoServiceProvider using the  
                // key from RSAParameters.  
                var rsAalg = new RSACryptoServiceProvider();

                rsAalg.ImportParameters(key);

                // Hash and sign the data. Pass a new instance of SHA1CryptoServiceProvider 
                // to specify the use of SHA1 for hashing. 
                return rsAalg.SignData(dataToSign, new SHA1CryptoServiceProvider());
            }
            catch (CryptographicException e)
            {
                Console.WriteLine(e.Message);

                return null;
            }
        }
    }
}
