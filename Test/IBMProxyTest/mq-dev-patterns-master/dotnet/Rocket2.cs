using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ibmmq_samples
{
    public class Rocket2
    {
        public string dosth(int msgNumber, string qname, string msg)
        {
            return SimpleProducer2.Put(msgNumber, qname, msg);
		}
        public void dosth(string token)
        {
            switch (token)
            {
                case "put":
                    
                    SimpleProducer.Put();
                    break;
                case "get":
                    SimpleConsumer.Get();
                    break;
                case "sub":
                    SimpleSubscriber.Sub();
                    break;
                case "pub":
                    SimplePublisher.Pub();
                    break;
                case "request":
                    SimpleRequest.Request();
                    break;
                case "response":
                    SimpleResponse.Response();
                    break;
                default:
                    Console.WriteLine("Say which program you want to run; put, get, pub, sub, request, response");
                    break;
            }
        }
    }
}
