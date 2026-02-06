using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace ServiceBus.ApiGateway.Business.MessageQueue
{
    public class CircuitBreakerFailureHttpStatusCodeExtractor
    {
        public static List<int> Extract(string codes)
        {
            if (string.IsNullOrWhiteSpace(codes))
                throw ServiceBusServerException.NotConfigedProperlyCircuitBreakerFailingCodes();

            var extractedCodes = new List<int>();
            try
            {
                var codeRanges = codes.Split(",");
                foreach (var codeRange in codeRanges)
                {
                    if (string.IsNullOrWhiteSpace(codeRange))
                        continue;

                    var fromToRange = codeRange.Split(":");
                    if (fromToRange.Length == 1)
                        extractedCodes.Add(Convert.ToInt32(fromToRange[0]));
                    else if (fromToRange.Length == 2)
                    {
                        var start = Convert.ToInt32(fromToRange[0]);
                        var end = Convert.ToInt32(fromToRange[1]);
                        for (int i = start; i <= end; i++)
                            extractedCodes.Add(i);
                    }
                    else
                        throw ServiceBusServerException.NotConfigedProperlyCircuitBreakerFailingCodes();
                }
            }
            catch
            {
               throw ServiceBusServerException.NotConfigedProperlyCircuitBreakerFailingCodes();
            }

            return extractedCodes;
        }
    }
}

