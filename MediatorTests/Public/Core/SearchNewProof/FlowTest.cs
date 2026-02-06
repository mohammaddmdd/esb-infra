using Mediator.In.Core.SearchNewProof.Models;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.SearchNewProof
{
    public class FlowTest
    {
        public class InflowTest : MediatorInitializer<Mediator.In.Core.SearchNewProof.Mediator>
        {
            [Theory]
            [MemberData(nameof(DataGenerator.ExceptionInFlowData), MemberType = typeof(DataGenerator))]
            public async Task Mediator_InvalidData_ESBThrowException(object input)
            {
                DispatcherMessage.RequestHeaders = new Dictionary<string, string[]>();
                DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(input.ToJson());
                await Assert.ThrowsAsync<MediatorException>(async () =>
                {
                    await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                });
            }
        }
        public class OutflowTest : MediatorInitializer<Mediator.In.Core.SearchNewProof.Mediator>
        {
            [Fact]
            public async Task Mediator_WhenDataIsValid_RerurnSuccess()
            {
                DispatcherMessage.EndPointResponse = GenerateSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.True(result.IsSuccess);
                Assert.Equal(1, result.RsCode);
            }
            [Fact]
            public async Task Mediator_WhenGenerateUnSuccessCoreResponse()
            {
                DispatcherMessage.EndPointResponse = GenerateUnSuccessCoreResponse();
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
                var result = JsonConvert.DeserializeObject<ResultModel>(DispatcherMessage.EndPointResponse);
                Assert.NotNull(result);
                Assert.False(result.IsSuccess);
                Assert.Equal(0, result.RsCode);
            }
        }
        private static string GenerateSuccessCoreResponse()
        {
            return @"<com.fanap.business.newproof.valueObjects.SearchEsbNewProofResultVO>
  <searchEsbNewProofVO>
    <firstName>ليلا</firstName>
    <lastName>مومن زاده</lastName>
    <fatherName>عبداله</fatherName>
    <nationalCode>0505086107</nationalCode>
    <birthCertificateNumber>30947</birthCertificateNumber>
    <birthCertificateSeriaNumber>ا99999999</birthCertificateSeriaNumber>
    <birthDate>1370/09/09</birthDate>
    <cellPhoneNumber>09121112222</cellPhoneNumber>
    <contactNumber>02122555644</contactNumber>
    <address>محل کار - آذربايجان شرقي - تبريز - هفت تير -   پلاک 20</address>
    <postalCode>1915718181</postalCode>
    <type>محل کار</type>
    <state>آذربايجان شرقي</state>
    <city>تبريز</city>
    <mainStreet>هفت تير</mainStreet>
    <plaque>20</plaque>
    <searchEsbNewProofImages>
      <com.fanap.business.newproof.valueObjects.SearchEsbNewProofImages>
        <newProofNumber>1.7575150.191112.2</newProofNumber>
        <message>مدرک با شماره مدرک  : 1.7575150.191112.2فاقد پیوست میباشد.</message>
      </com.fanap.business.newproof.valueObjects.SearchEsbNewProofImages>
      <com.fanap.business.newproof.valueObjects.SearchEsbNewProofImages>
        <newProofNumber>1.9459968.191112.1</newProofNumber>
        <base64ImageList>
          <string>/9j/4AAQSkZJRgABAQEAYABgAAD/4Qd4RXhpZgAATU0AKgAAAAgABQEyAAIAAAAUAAAASgE7AAIA&#x0D;
AAAHAAAAXkdGAAMAAAABAAQAAEdJAAMAAAABAD8AAIdpAAQAAAABAAAAZgAAAMYyMDA5OjAzOjEy&#x0D;
IDEzOjQ2OjQyAENvcmJpcwAAAASQAwACAAAAFAAAAJyQBAACAAAAFAAAALCSkQACAAAAAzU0AACS&#x0D;
kgACAAAAAzU0AAAAAAAAMjAwODowMzoxNCAxMzo1OToyNgAyMDA4OjAzOjE0IDEzOjU5OjI2AAAA&#x0D;
AAYBAwADAAAAAQAGAAABGgAFAAAAAQAAARQBGwAFAAAAAQAAARwBKAADAAAAAQACAAACAQAEAAAA&#x0D;
AQAAASQCAgAEAAAAAQAABksAAAAAAAAAYAAAAAEAAABgAAAAAf/Y/9sAQwAIBgYHBgUIBwcHCQkI&#x0D;
CgwUDQwLCwwZEhMPFB0aHx4dGhwcICQuJyAiLCMcHCg3KSwwMTQ0NB8nOT04MjwuMzQy/9sAQwEJ&#x0D;
CQkMCwwYDQ0YMiEcITIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIyMjIy&#x0D;
MjIyMjIy/8AAEQgAJwA0AwEhAAIRAQMRAf/EAB8AAAEFAQEBAQEBAAAAAAAAAAABAgMEBQYHCAkK&#x0D;
C//EALUQAAIBAwMCBAMFBQQEAAABfQECAwAEEQUSITFBBhNRYQcicRQygZGhCCNCscEVUtHwJDNi&#x0D;
coIJChYXGBkaJSYnKCkqNDU2Nzg5OkNERUZHSElKU1RVVldYWVpjZGVmZ2hpanN0dXZ3eHl6g4SF&#x0D;
hoeIiYqSk5SVlpeYmZqio6Slpqeoqaqys7S1tre4ubrCw8TFxsfIycrS09TV1tfY2drh4uPk5ebn&#x0D;
6Onq8fLz9PX29/j5+v/EAB8BAAMBAQEBAQEBAQEAAAAAAAABAgMEBQYHCAkKC//EALURAAIBAgQE&#x0D;
AwQHBQQEAAECdwABAgMRBAUhMQYSQVEHYXETIjKBCBRCkaGxwQkjM1LwFWJy0QoWJDThJfEXGBka&#x0D;
JicoKSo1Njc4OTpDREVGR0hJSlNUVVZXWFlaY2RlZmdoaWpzdHV2d3h5eoKDhIWGh4iJipKTlJWW&#x0D;
l5iZmqKjpKWmp6ipqrKztLW2t7i5usLDxMXGx8jJytLT1NXW19jZ2uLj5OXm5+jp6vLz9PX29/j5&#x0D;
+v/aAAwDAQACEQMRAD8AghuXWNbgpG0Ny8nYHzVHQ464AGOapSlLaK/juHJ+18IXPMfbB9hx+H0r&#x0D;
42N4u39bn6hCN3p/Vn/SIrC8nsNNt3vIy0YJEJLjns2R6DA61YMsElpdQQbHubxtoHBZgw4z7DP6&#x0D;
VUovm5o7X/UcoJ69Bl/Yx6bLCss1nPlfKEc6nbGSRgjGScAHP145xWUpfz5pBK9pYgu6TtafIHAZ&#x0D;
cNjkglioJ55ropS54XfU53NtcyXn/WxUuI5ElxLFqNrwNqGBGJHrnjPfGAOAKK2SdtEn82UpO27/&#x0D;
AANNbm9ZTNayKWt9sLtyViB2rkEdCxxwBwB9ayr28cyymVlbywyg53A7gcYPTIz+lZU6cW9N/wCv&#x0D;
87mqnFJsqfb5WRIHbcqv8m7kA9Og/lU+m3bJcOsZ/eSJtQu33Scc59q3lSXK0ONXmdjqLprS2jup&#x0D;
mia7klVI4Sw3uB0ZlUdO5H+ArDlu5f8ARba4gk022YMyooOTnGdw67O3vkn2rmopST19F6Ixbakr&#x0D;
/wBehNLJqVw+DaymOL91F9nlZECA8YByfU/jRWinBK3N+Bqo2Wy+8h1KVJbKG3LzpeRY3R78DgY+&#x0D;
Uf8AfWCc+g4Irn5jJIqbi7FnYb3fqcD19ABnPrW+HVlY5q+1yF/Ke5eFV2YB+c/X9Ks2XyXO5sFc&#x0D;
nYo53NjIBx+FdFVe7Y58P8aa72/r1NqzkmhVZrc4Lr5cTqoLFwBn8Pc9ulbdjoMsOpJe3t0t0+w7&#x0D;
4pBhueOc54615dWcYX01enp/TPQqPZmbea9qEF5KltKUtw37oMisSvqTiitY0KbSuiVFdTO0/ct7&#x0D;
NJJZtKJ0bKNHt5POcnhfrWfc5M77ImWPcQq4PC8Zx64A6e/XvXRBrn3Mq0Hye6VmmjUYwVkUcYBP&#x0D;
/wBf86tWkJ2ySmPzC0gQKSwHX1xyeorWo2o6mVFqc7Lp6/1+p1FtOtkk6ylri9Q4EQAEcTMByR7d&#x0D;
OPTHFLc6VNdqbma8+2SqvzW4ARiAM7QR045xxn1rzFJQnzNb/gdk725tzEXVNJG4Jb3sQBI2NL93&#x0D;
9SfzorsdCpfocsMRDlR0d6ZHt7W6u7llkuioCBfliQsDuAGMnjvz6+lZ1/c2l4i2czkeRI2wrECX&#x0D;
DfkASTn0/lXJTTbvHp/wx0x+HbQSHQrmTTyUuVjJldWj5OUwGzu9OOgpo082dwkDQrMY7p1diQq7&#x0D;
hwBxzg9Tx6Vo6yl7q0HG3MTWNotxBK0V2ba+txskgjjwAueeejDPuOnas/UEuLe4dkuHF6rgMHxI&#x0D;
DnoykjgcdMDHFVTcXNpr/hjOcnLyIbeVWV2uriUTs5LkRq2Se+TRVSUr6L8WXGmkkrH/2QD/7AAR&#x0D;
RHVja3kAAQAEAAAAZAAA/+EQFGh0dHA6Ly9ucy5hZG9iZS5jb20veGFwLzEuMC8APD94cGFja2V0&#x0D;
IGJlZ2luPSLvu78iIGlkPSJXNU0wTXBDZWhpSHpyZVN6TlRjemtjOWQiPz4NCjx4OnhtcG1ldGEg&#x0D;
eG1sbnM6eD0iYWRvYmU6bnM6bWV0YS8iIHg6eG1wdGs9IkFkb2JlIFhNUCBDb3JlIDQuMi1jMDIw&#x0D;
IDEuMTI0MDc4LCBUdWUgU2VwIDExIDIwMDcgMjM6MjE6NDAgICAgICAgICI+DQoJPHJkZjpSREYg&#x0D;
eG1sbnM6cmRmPSJodHRwOi8vd3d3LnczLm9yZy8xOTk5LzAyLzIyLXJkZi1zeW50YXgtbnMjIj4N&#x0D;
CgkJPHJkZjpEZXNjcmlwdGlvbiByZGY6YWJvdXQ9IiIgeG1sbnM6eGFwUmlnaHRzPSJodHRwOi8v&#x0D;
bnMuYWRvYmUuY29tL3hhcC8xLjAvcmlnaHRzLyIgeG1sbnM6ZXhpZj0iaHR0cDovL25zLmFkb2Jl&#x0D;
LmNvbS9leGlmLzEuMC8iIHhtbG5zOnRpZmY9Imh0dHA6Ly9ucy5hZG9iZS5jb20vdGlmZi8xLjAv&#x0D;
IiB4bWxuczpjcnM9Imh0dHA6Ly9ucy5hZG9iZS5jb20vY2FtZXJhLXJhdy1zZXR0aW5ncy8xLjAv&#x0D;
IiB4bWxuczpwaG90b3Nob3A9Imh0dHA6Ly9ucy5hZG9iZS5jb20vcGhvdG9zaG9wLzEuMC8iIHht&#x0D;
bG5zOnhhcD0iaHR0cDovL25zLmFkb2JlLmNvbS94YXAvMS4wLyIgeG1sbnM6TWljcm9zb2Z0UGhv&#x0D;
dG9fMV89Imh0dHA6Ly9ucy5taWNyb3NvZnQuY29tL3Bob3RvLzEuMC8iIHhtbG5zOmRjPSJodHRw&#x0D;
Oi8vcHVybC5vcmcvZGMvZWxlbWVudHMvMS4xLyIgeGFwUmlnaHRzOk1hcmtlZD0iVHJ1ZSIgeGFw&#x0D;
UmlnaHRzOldlYlN0YXRlbWVudD0iaHR0cDovL3Byby5jb3JiaXMuY29tL3NlYXJjaC9zZWFyY2hy&#x0D;
ZXN1bHRzLmFzcD90eHQ9NDItMTcxNjcyMjImYW1wO29wZW5JbWFnZT00Mi0xNzE2NzIyMiIgZXhp&#x0D;
ZjpFeGlmVmVyc2lvbj0iMDIyMSIgZXhpZjpQaXhlbFhEaW1lbnNpb249IjEwMjQiIGV4aWY6UGl4&#x0D;
ZWxZRGltZW5zaW9uPSI3NjgiIGV4aWY6Q29sb3JTcGFjZT0iNjU1MzUiIGV4aWY6RGF0ZVRpbWVE&#x0D;
aWdpdGl6ZWQ9IjIwMDgtMDMtMTRUMTE6MzE6NDguOTgtMDc6MDAiIHRpZmY6T3JpZW50YXRpb249&#x0D;
IjEiIHRpZmY6SW1hZ2VXaWR0aD0iMTAyNCIgdGlmZjpJbWFnZUxlbmd0aD0iNzY4IiB0aWZmOlBo&#x0D;
b3RvbWV0cmljSW50ZXJwcmV0YXRpb249IjIiIHRpZmY6U2FtcGxlc1BlclBpeGVsPSIzIiB0aWZm&#x0D;
OlhSZXNvbHV0aW9uPSI5Ni8xIiB0aWZmOllSZXNvbHV0aW9uPSI5Ni8xIiB0aWZmOlJlc29sdXRp&#x0D;
b25Vbml0PSIyIiBjcnM6QWxyZWFkeUFwcGxpZWQ9IlRydWUiIHBob3Rvc2hvcDpMZWdhY3lJUFRD&#x0D;
RGlnZXN0PSI1N0ZFN0I2Njg0QjFGNThEQzEzNUM4MEMxRTJGMTY3QSIgcGhvdG9zaG9wOkNvbG9y&#x0D;
TW9kZT0iMyIgcGhvdG9zaG9wOklDQ1Byb2ZpbGU9IiIgeGFwOk1ldGFkYXRhRGF0ZT0iMjAwOS0w&#x0D;
Mi0wMlQxMTo0NDoxMC0wODowMCIgeGFwOlJhdGluZz0iNCIgeGFwOkNyZWF0ZURhdGU9IjIwMDgt&#x0D;
MDMtMTRUMjA6NTk6MjYuNTM1WiIgeGFwOk1vZGlmeURhdGU9IjIwMDgtMDMtMTRUMTE6MzE6NDgu&#x0D;
OTgtMDc6MDAiIE1pY3Jvc29mdFBob3RvXzFfOlJhdGluZz0iNjMiPg0KCQkJPHRpZmY6Qml0c1Bl&#x0D;
clNhbXBsZT4NCgkJCQk8cmRmOlNlcT4NCgkJCQkJPHJkZjpsaT44PC9yZGY6bGk+DQoJCQkJCTxy&#x0D;
ZGY6bGk+ODwvcmRmOmxpPg0KCQkJCQk8cmRmOmxpPjg8L3JkZjpsaT4NCgkJCQk8L3JkZjpTZXE+&#x0D;
DQoJCQk8L3RpZmY6Qml0c1BlclNhbXBsZT4NCgkJCTxkYzpyaWdodHM+DQoJCQkJPHJkZjpBbHQ+&#x0D;
DQoJCQkJCTxyZGY6bGkgeG1sOmxhbmc9IngtZGVmYXVsdCI+wqkgQ29yYmlzLiAgQWxsIFJpZ2h0&#x0D;
cyBSZXNlcnZlZC48L3JkZjpsaT4NCgkJCQk8L3JkZjpBbHQ+DQoJCQk8L2RjOnJpZ2h0cz4NCgkJ&#x0D;
CTxkYzpjcmVhdG9yPg0KCQkJCTxyZGY6U2VxPg0KCQkJCQk8cmRmOmxpPkNvcmJpczwvcmRmOmxp&#x0D;
Pg0KCQkJCTwvcmRmOlNlcT4NCgkJCTwvZGM6Y3JlYXRvcj4NCgkJPC9yZGY6RGVzY3JpcHRpb24+&#x0D;
DQoJPC9yZGY6UkRGPg0KPC94OnhtcG1ldGE+DQogICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAK&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgCiAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgCiAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAKICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgICAgIAogICAgICAgICAgICAgICAg&#x0D;
ICAgICAgICAgIDw/eHBhY2tldCBlbmQ9J3cnPz7/7QDcUGhvdG9zaG9wIDMuMAA4QklNBAQAAAAA&#x0D;
ADYcAgAAAgACHAJQAAZDb3JiaXMcAnQAH6kgQ29yYmlzLiAgQWxsIFJpZ2h0cyBSZXNlcnZlZC44&#x0D;
QklNBAoAAAAAAAEBADhCSU0ECwAAAAAAVGh0dHA6Ly9wcm8uY29yYmlzLmNvbS9zZWFyY2gvc2Vh&#x0D;
cmNocmVzdWx0cy5hc3A/dHh0PTQyLTE3MTY3MjIyJm9wZW5JbWFnZT00Mi0xNzE2NzIyMjhCSU0E&#x0D;
JQAAAAAAEFf+e2aEsfWNwTXIDB4vFnr/2wBDAAIBAQIBAQICAgICAgICAwUDAwMDAwYEBAMFBwYH&#x0D;
BwcGBwcICQsJCAgKCAcHCg0KCgsMDAwMBwkODw0MDgsMDAz/2wBDAQICAgMDAwYDAwYMCAcIDAwM&#x0D;
DAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAz/wAARCAAnADQD&#x0D;
ASIAAhEBAxEB/8QAHwAAAQUBAQEBAQEAAAAAAAAAAAECAwQFBgcICQoL/8QAtRAAAgEDAwIEAwUF&#x0D;
BAQAAAF9AQIDAAQRBRIhMUEGE1FhByJxFDKBkaEII0KxwRVS0fAkM2JyggkKFhcYGRolJicoKSo0&#x0D;
NTY3ODk6Q0RFRkdISUpTVFVWV1hZWmNkZWZnaGlqc3R1dnd4eXqDhIWGh4iJipKTlJWWl5iZmqKj&#x0D;
pKWmp6ipqrKztLW2t7i5usLDxMXGx8jJytLT1NXW19jZ2uHi4+Tl5ufo6erx8vP09fb3+Pn6/8QA&#x0D;
HwEAAwEBAQEBAQEBAQAAAAAAAAECAwQFBgcICQoL/8QAtREAAgECBAQDBAcFBAQAAQJ3AAECAxEE&#x0D;
BSExBhJBUQdhcRMiMoEIFEKRobHBCSMzUvAVYnLRChYkNOEl8RcYGRomJygpKjU2Nzg5OkNERUZH&#x0D;
SElKU1RVVldYWVpjZGVmZ2hpanN0dXZ3eHl6goOEhYaHiImKkpOUlZaXmJmaoqOkpaanqKmqsrO0&#x0D;
tba3uLm6wsPExcbHyMnK0tPU1dbX2Nna4uPk5ebn6Onq8vP09fb3+Pn6/9oADAMBAAIRAxEAPwDF&#x0D;
8NeOLq00y31p7TT59F8XXt+PliV21iBQpjmWM5dY44kKEPj5icfwg8Tr8lr4H0bx5Za5dSSL44Oy&#x0D;
ye6lPm6Wu0RhHDD5Y0ZowAMnaoB5QCuLtPGni68tZNW8N6hazXHhfydEu7n53t9GjZbeAyJKuVWW&#x0D;
6kEalYlYxJEASDvK+V/E74kXU+t6k2pXFtONJS6gjYymeCXz45NipIqlN8e4HLMP9Xx8wGf43wOR&#x0D;
1pVEqctN2lvo7q17W+ym9munLY/1ow/sYc05tW8rp6O6T6aK3quiVke6fCb4k6z8I/hLoN14qsJL&#x0D;
jTo5Hh0mWS+RWdhhJi6Ln92hVSu/G4qpHHNdBca/oureCPFGjaMtjfeI/Hk7QRoBHJd3EdxEqxeY&#x0D;
cbhCnmMfm+UCPPXOfj0fFrUr7TrTR7q4a4t7e8YWomJkiSVsxgBU3DIDYCAkEkZG3rufBP4hzaV4&#x0D;
nvIbFgt9qlm1taS3VyFNpI4RRMZeB8gOScDGCOteriuGaq5sRtK/NZXUXaV1e70XWXn20NPaYOu2&#x0D;
k9Xr69Umr797fE7vrp9NfFz4V2PwU1jRYNS1bwRrzSQDS47HW4ZPsulyyPF5ciFd8kmyNJVYBVyX&#x0D;
GwBymPLLO4un8S6tex6hfeDvBMc13eWWtzeEh/Z6XcaXcDRXJiLTSRs87QxvL86h9rD7qj1vx9f+&#x0D;
GfA2leKdWm0248aX+rW9np2jNcL9t1BIyqxzzwQLkoxJeRScNnAJCoK8O1z4h6ig8M+Htc0fU/hh&#x0D;
4buEuZ7e0hSbe7SMnm+coxKbTACEfedpXfBA2rGTupVoOE/fa0bdrP7T5Y63a2vyvrc8KtFuahUm&#x0D;
1LTWyVnZJNJJ2X2UtNU3aT1MbxlpF9pes+XqGm/E3wm3kxtBZvoVndSPGVH7wy4iDru3Km2NFESR&#x0D;
qFG2iuy8Q6t4+8Z3+x/DurTWGig6Xpg0LVp7GyitYmbYER1djkszbiRwwAUAAUV61LEUlBKbin2T&#x0D;
p/8At139530sLXUEnNr5z/RWuZPxq8QWviD4e6Lor3WvWPjDRQpubFrwLC3lRiINAgAyN3nlXYsw&#x0D;
wyqSjox+ffE899q9rZfaJb64muLu6jW6u75mWWUJGGxvxgrGkYYMxYh1xyVWvVPg959j4/1e+vvC&#x0D;
lxqkfiSyuPMtZ9NFsGlkO4yhpAFhVfmy+D8rfdJwB594282fxFefY9PurTTxcvDb2+122QkoJNik&#x0D;
kSbIozuXIYmQ/MSAy+1k8Y0Kn1dapa30Vm73Vr3tf10vrfbw8+pzlhudR1vq1rdXurN9bLd6qy0a&#x0D;
1fLagdN1DxddaTDA1ntV83Mu5QcSNgqNwVWG7C9+ADx16T4YodL8WtNceTJarKxsoIwZftM5TzFj&#x0D;
kVWJUZZAy7gME4JxmufvPEtjZReWIprfULeJtgiieRcgk8Ljf0HDSbSQSfU11nw98OMlrf6hLYrq&#x0D;
Ul1fx2kcMkk8KALKMr5m1d7ltyNuI4LYUcFfoMzqr2Fmmk1b5903p/wL7M8PIcPFYuLoSUpJtvl0&#x0D;
tGztGSWuj66Ntp2auetfDfWNW8NW0Oq6FIYpL6E6ZpV3bwxSXEl3HHH5m7IAVCzAhnJYp93nO32v&#x0D;
4Vfskal4b+Lln4v8XeIrfxZetYubzTb2NorhQ4ZVD7mfKMWZQ3XcF4IUiua8F+KLf4Z2GvQ6i134&#x0D;
j8Z2cxij01Y4Y9N0ee4jj3SMqncwiYBCEBwYgpMeclfGvwC1b4gW0mvap4sPjbVreHF1oaLHYXbo&#x0D;
i7zBDKu0KSm51jDIJBubdnNfkuIrTq1nBTjSUk1e15TTtZJtKys924pt32Z99mUnKKm+l9bPtfTl&#x0D;
u7K++uu19Tm/iP8Ata+OPC3jvVbPw/qc1l4fjnP9mLPZW9xPJBwBJI+05ZiGPJJ2leT1JXnFn8ev&#x0D;
hjbGaK20Px3pccMzobS51MhrdgfmUBpGZRnPDMWznPoCvp1lPIlD6re2l3GN35vfXvq9ep4eHzXA&#x0D;
VKaqc0dddWuvrb8kfRnxOlvdT8L+F/EnibX7i31Hxi9qkVpHCPs2j2cs8b+eiRBVdl2Ky78u3yhg&#x0D;
Fyg85+LfjTw18R7G28LapdSRjw3fTraS2+kxzyaik+WGdzRIkjsxYjAQbgc/wKUV4GR0FVi6r0cX&#x0D;
O1rJK0lFW07afO+57mFp81CLb6vorLSW2g3w7+yh4g1j4YSS2fiC20uR9Uu7e408B3L2ixxzmVp+&#x0D;
fkHl7vLVVLAFSDwKrx/ByT4beJrTSLjS7XXJNN8U31rdTyNHa24niVUjVdqs4RyGZwEwcJ1OcFFc&#x0D;
v9sYmpUdObXK76Wt07qz69wwuuLlT6JN/c7Jdklbor763Nf4WfD2Hxj4d1ObT/E0vhXxx4XjFnfa&#x0D;
PYWGyNITMwZi+WjnVmLcF0b5MAKMZ4D4vaVrng/xVeXFrr19D40t72KG5iuzHqMM3mDMU9tLImEj&#x0D;
/d/6tkRo/lALAZBRXuYCo1jpQdmuTm1S6qL5dtY67O787nlYyUptwm2/f5ezs+zVrPrdfMyfCGvw&#x0D;
XtpdXHiTXNYXXLq6kmvHSwt7rz3bDFzI53EnPfpjFFFFetUw6nLnbtfXZf5Hv0ctoxgopaLTp0+R&#x0D;
/9k=</string>
        </base64ImageList>
      </com.fanap.business.newproof.valueObjects.SearchEsbNewProofImages>
   </searchEsbNewProofImages>
  </searchEsbNewProofVO>
  <rsCode>NP_01</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage></errorMessage>
  <responseTimeMillis>2800</responseTimeMillis>
  <requestDateTime>1400/11/23-13:06.19.228</requestDateTime>
  <responseDateTime>1400/11/23-13:06.22.028</responseDateTime>
</com.fanap.business.newproof.valueObjects.SearchEsbNewProofResultVO>";
        }
        private static string GenerateUnSuccessCoreResponse()
        {
            return @"<com.fanap.business.newproof.valueObjects.SearchEsbNewProofResultVO>
  <rsCode>NP_98</rsCode>
  <transactionCode>-1</transactionCode>
  <otherValues/>
  <errorMessage>مشتری با شماره 1911نامعتبر است</errorMessage>
  <responseTimeMillis>2096</responseTimeMillis>
  <requestDateTime>1400/11/23-13:19.05.516</requestDateTime>
  <responseDateTime>1400/11/23-13:19.07.612</responseDateTime>
</com.fanap.business.newproof.valueObjects.SearchEsbNewProofResultVO>";
        }
    }
}