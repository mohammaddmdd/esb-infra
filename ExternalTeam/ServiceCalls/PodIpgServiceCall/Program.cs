using Newtonsoft.Json;
using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace PodIpgServiceCall
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var podIpgService = new PodIpgService();
            await podIpgService.SendHttpRequset();
            Console.ReadKey();
        }
    }
}
