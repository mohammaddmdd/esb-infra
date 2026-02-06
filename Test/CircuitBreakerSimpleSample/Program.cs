
using Polly;
using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace CircuitBreakerSimpleSample
{
    public interface ICircuitBroker
    {
        Task<HttpStatusCode> ExecuteAsync(Func<Task<HttpStatusCode>> func);
    }

    public class CircuitBroker : ICircuitBroker
    {
        private Polly.CircuitBreaker.AsyncCircuitBreakerPolicy _cb;
        public CircuitBroker()
        {
            _cb = Policy
                      .Handle<Exception>()
                      .CircuitBreakerAsync(
                      exceptionsAllowedBeforeBreaking: 3,
                      durationOfBreak: TimeSpan.FromSeconds(3),
                      onBreak: (ex, breakDelay) =>
                      {
                           Console.WriteLine($"breaked on index: {xxx.counter}");
                      },
                      onReset: () => {
                          Console.WriteLine($"reset on index: {xxx.counter}"); },
                      onHalfOpen: () => { 
                          Console.WriteLine($"onHalfOpen on index: {xxx.counter}"); }
                      );
        }
        public async Task<HttpStatusCode> ExecuteAsync(Func<Task<HttpStatusCode>> func)
        {
            var response = _cb.ExecuteAsync(() => func());
            if (response.Result == HttpStatusCode.ServiceUnavailable)
                throw new Exception();// HttpStatusCode.ServiceUnavailable.ToString);
            return response.Result;
        }
    }


    public class xxx //: HttpClient
    {
        //private HttpClient _httpClient;
        private ICircuitBroker _cb;
        public static int counter = 0;

        public xxx(ICircuitBroker cb)
        {
            //_httpClient = httpClient;
            _cb = cb;
        }


        public Task<HttpStatusCode> SendAsync1(HttpRequestMessage request)
        {
            counter++;
            var result = _cb.ExecuteAsync(() => {
                
                if (counter == 2 ||
                   counter == 3 ||
                   counter == 4 ||
                   counter == 6 ||
                   counter == 7 ||
                   counter == 8 ||
                   counter == 9 ||
                   counter == 11)
                    throw new Exception();//HttpResponseException(HttpStatusCode.GatewayTimeout); 

                Console.WriteLine($"excecuted on index: {counter}");
                return Task.FromResult(HttpStatusCode.OK);
                //return _httpClient.SendAsync(request);
            });
            return result;
        }
    }

    class Program
    {
        
        static void Main(string[] args)
        {
            //GatewayTimeout
            //RequestTimeout
            //ServiceUnavailable

            var circuitBreakerPolicy = new CircuitBroker();
            var xxx = new xxx(circuitBreakerPolicy);

            for (int i = 0; i< 39000; i++)
            {
               
                var response = xxx.SendAsync1(new HttpRequestMessage {});// circuitBreakerPolicy.ExecuteAsync(() => new ); //SendRequestToInitialiseApi());
            }

            

        }

        
       
    }
}
