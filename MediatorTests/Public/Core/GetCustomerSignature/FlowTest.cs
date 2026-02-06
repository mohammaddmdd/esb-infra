using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Text;
using System.Threading.Tasks;
using UnitTest.Infrastructure;
using Xunit;

namespace MediatorTests.Public.Core.GetCustomerSignature
{
    public class FlowTest : MediatorInitializer<global::Mediator.Core.GetCustomerSignature.Mediator>
    {
        [Fact]
        public async Task GetCustomerSignature_InvalidCustomerNumber_RsCode1132()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber' : '10000'}");
            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.CustomerSignatureVO>
                                                      <rsCode>CU_94</rsCode>
                                                      <transactionCode>-1</transactionCode>
                                                      <otherValues/>
                                                      <errorMessage>شماره مشتری معتبر نیست</errorMessage>
                                                      <responseTimeMillis>25974</responseTimeMillis>
                                                      <requestDateTime>1399/04/17-10:25.32.787</requestDateTime>
                                                      <responseDateTime>1399/04/17-10:25.58.761</responseDateTime>
                                                    </com.fanap.business.deposit.valueobjects.CustomerSignatureVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            Assert.Contains(" RsCode :1132", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }

        [Fact]
        public async Task GetCustomerSignature_validCustomerNumber_SuccessfulTran()
        {
            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber' : '11954'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.CustomerSignatureVO>
                                  <customerSignatures>
                                    <com.fanap.business.deposit.valueobjects.SignatureVO>
                                      <image>/9j/4AAQSkZJRgABAQEAYABgAAD/2wBDAAIBAQIBAQICAgICAgICAwUDAwMDAwYEBAMFBwYHBwcG
                                BwcICQsJCAgKCAcHCg0KCgsMDAwMBwkODw0MDgsMDAz/2wBDAQICAgMDAwYDAwYMCAcIDAwMDAwM
                                DAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAwMDAz/wAARCAAbABsDASIA
                                AhEBAxEB/8QAHwAAAQUBAQEBAQEAAAAAAAAAAAECAwQFBgcICQoL/8QAtRAAAgEDAwIEAwUFBAQA
                                AAF9AQIDAAQRBRIhMUEGE1FhByJxFDKBkaEII0KxwRVS0fAkM2JyggkKFhcYGRolJicoKSo0NTY3
                                ODk6Q0RFRkdISUpTVFVWV1hZWmNkZWZnaGlqc3R1dnd4eXqDhIWGh4iJipKTlJWWl5iZmqKjpKWm
                                p6ipqrKztLW2t7i5usLDxMXGx8jJytLT1NXW19jZ2uHi4+Tl5ufo6erx8vP09fb3+Pn6/8QAHwEA
                                AwEBAQEBAQEBAQAAAAAAAAECAwQFBgcICQoL/8QAtREAAgECBAQDBAcFBAQAAQJ3AAECAxEEBSEx
                                BhJBUQdhcRMiMoEIFEKRobHBCSMzUvAVYnLRChYkNOEl8RcYGRomJygpKjU2Nzg5OkNERUZHSElK
                                U1RVVldYWVpjZGVmZ2hpanN0dXZ3eHl6goOEhYaHiImKkpOUlZaXmJmaoqOkpaanqKmqsrO0tba3
                                uLm6wsPExcbHyMnK0tPU1dbX2Nna4uPk5ebn6Onq8vP09fb3+Pn6/9oADAMBAAIRAxEAPwD9av8A
                                gq18V/EHwO/4Jt/G7xb4V1S50XxHofhK9n0/ULcgTWMpTYJYyejruyp7EA9q/KvUv2Yf2sLu+sXt
                                /iX4gs4LeYvcwv8AtD+OJftiYxsLeWCnrkc1+mH/AAW1Gf8Agkr+0EP+pOvP/Za+Yf23Pitq/wAC
                                v2XfiN4u8PiFdZ0HSZp7OaaISxWTlhH9pdDwyQBzMyngiIg8E19BkeAw+IhVqYi9oJPT53/I+Z4h
                                zLFYWpRp4a15trX/ALdt+Zuf8EZb/wCLvgD9r/4n+AfiN4m1TWtPbwTo3iWxtLjxtq/i2G1lkv8A
                                UbZpUudUVZ4mkWHDRJ+7IiRvvFsfpVEx2fxfnX4O23wl0fwr8WNWtfAOlfEjwn8Rvh7a3uq+J/jL
                                r2s3tvfW4jtpJLS7gn814NSivJAJWgkBt1tYrhJIkYoi/s9+x18WdU/aG/ZG+Fvj7XrCHR9c8ceE
                                NJ1/ULGJWWOzuLqzinljUMSwVXkYAMcgAZ5zXwuUcRYTNpVJYSEoKNnaVr8sr8r0b3SvZ2dmnazT
                                f0NCNSNNKq7y6tKyPHf+C2C7/wDgkz+0F/2J14c/9818C/EP/goheaPqljoXiL4EeL428aTzaVZ6
                                fe6/4ekTVmMbGS32G9Kupj3Aq3ysDt5LAH9hPid8K/D3xs+HWveD/FWlW2t+GfFFjNpeqafcZ8u8
                                tpkKSRnBBGVJ5Ugg8gggGvmO2/4IX/s2aoI5Ljw38QpngbfGz/FXxYTG20rkf8TLg7WYZHZiO9fV
                                YHMq+E5vYu3Na+ie1+/qcWYZThsby/WE3y3tq1va+3ofDv8AwTS/Zg0H9qv9q3xR8OfG2j/FjQ/h
                                R4L8JaZrmnfDfxD4zj1HSbh5b67hEcn2aaV5tPVbaIJZzTsmYnDo8RRB+zMY+QYAwOBx0ryL9mD/
                                AIJ//Cf9iq91u6+HXhu+0u/8TJBDqV9qOvajrd5cRQGQxReffTzSLEjSysI1YJudjjJzXr4XAry4
                                0aUJSlShGPM7vlSSbe7srHdTp8kVBNu3d3f3vc//2Q==</image>
                                      <rsCode>-1</rsCode>
                                      <transactionCode>-1</transactionCode>
                                      <otherValues/>
                                      <errorMessage></errorMessage>
                                      <responseTimeMillis>0</responseTimeMillis>
                                      <requestId></requestId>
                                    </com.fanap.business.deposit.valueobjects.SignatureVO>
                                    <com.fanap.business.deposit.valueobjects.SignatureVO>
                                      <image>iVBORw0KGgoAAAANSUhEUgAAAkwAAAKICAIAAAANfzI2AAAAAXNSR0IArs4c6QAAAARnQU1BAACx
                                jwv8YQUAAAAJcEhZcwAADsMAAA7DAcdvqGQAABKTSURBVHhe7dfbliK3EkXR8/8/7YM7YmAaqrhm
                                JtLWnE9GWe26oIg1+N8/ABBK5ACIJXIAxBI5AGKJHACxRA6AWCIHQCyRAyCWyAEQS+QAiCVyAMQS
                                OQBiiRwAsUQOgFgiB0AskQMglsgBEEvkAIglcgDEEjkAYokcALFEDoBYIgdALJEDIJbIARBL5ACI
                                JXIAxBI5AGKJHACxRA6AWCIHQCyRAyCWyAEQS+QAiCVyAMQSOQBiiRwAsUQOgFgiB0AskQMglsgB
                                EEvkAIglcgDEEjkAYokcALFEDoBYIgdALJEDIJbIARBL5ACIJXIAxBI5AGKJHACxRA6AWCIHQCyR
                                AyCWyAEQS+QAiCVyAMQSOQBiiRwAsUQOgFgiB0AskQMglsgBEEvkAIglcgDEEjkAYokcALFEDoBY
                                IgdALJEDIJbIARBL5ACIJXIAxBI5AGKJHACxRA6AWCIHQCyRAyCWyAEQS+QAiCVyAMQSOQBiiRwA
                                sUQOgFgiB0AskQMglsgBEEvkAIglcgDEEjkAYokcALFEDoBYIgdALJEDIJbIARBL5ACIJXIAxBI5
                                AGKJHACxRA6AWCIHQCyRAyCWyAEQS+QAiCVyAMQSOQBiiRwAsUQOgFgiB0AskQMglsgBEEvkAIgl
                                cgDEEjkAYokcALFEDoBYIgdALJEDIJbIARBL5ACIJXIAxBI5AGKJHACxRA6AWCIHQCyRAyCWyAEQ
                                S+QAiCVyAMQSOQBiiRzwz//+ZxWQyc2G1SkcwVxuWJ3IEczlhqUpHNncb1iXwhHPFYd1iRzxXHFY
                                lMKxArccFiVyrMAth0WJHCtwy2FFCsciXHRYkcixCBcdViRyLMJFhxWJHItw0WE5Csc63HVYjsix
                                DncdliNyrMNdh7UoHEtx3WEtIsdSXHdYi8ixFNcdFqJwrMaNh4WIHKtx42EhIsdq3HhYiMixGjce
                                VqFwLMilh1WIHAty6WEVIseCXHpYgsKxJvceliByrMm9hyWIHGty7yGfwrEsVx/yiRzLcvUhn8ix
                                LFcf8okcy3L1IZzCsTK3H8KJHCtz+yGcyLEytx+SKRyLMwCQTORYnAGAZCLH4gwAxFI4MAMQS+TA
                                DEAskQMzALFEDswAZFI4ODEGkEnk4MQYQCaRgxNjAIEUDopJgEAiB8UkQCCRg2ISII3CwZlhgDQi
                                B2eGAdKIHJwZBkgjcnBmGCCKwsEl8wBRRA4umQeIInJwyTzALk6xOeuj/R35vWAKRgI2UDG71A+O
                                9a3vC8MyEvCaatiVfvZt4/wkMAgjAfdUwy71g/GM/LPBt5gKaNWwK/1sBnP9tHAMU8GiqmGX+sG0
                                An4F2JypIF817Eo/CxL5S8GHTAVpqmGX+kG0RX5NeJXBYGLVsCv9bDHL/uJwn8FgDhWwK/0MkYNf
                                GAxGVA271A/4ib8P/MZs8GXVsCv9jOf4i8FvzAaHqoZd6gd8wJ8RfmM22Es17Eo/Yzv+qnCH8WAb
                                1bBL/YCd+VPDHcaD91XMSh9xOH98uMN4sIHq3KV+wP78teEO48EuKnVnfcrW/G3hPhPCESp1l/oB
                                n/GXhPtMCN9RqTvrU17kTwf3mRCGUKm71A/4nb8SPGRIGFSl7qxPueDPAg8ZEuZQqbvUDxbmjwAP
                                GRJmVak769NlLPgrwxvMCSEqdZf6Qaj4XxA2YU6IVak769MUeb8R7MGcsIpK3VmfTivgV4ADmBMW
                                Vam71A9mMNdPC19kVKBV6s76dEiD/3gwDqMCP6vUXeoHAxjqh4GRGRV4VqXurE8P98VvDdMxLfCm
                                St2lfrCzw74RBDAtsJlK3Vmfbm2//zPkMS2wl0rdpX7wgU3+J7AOAwPHqdSd9ekr3vtXsCwDA19T
                                qbvUD373zNcAZwYGBlKpK330t9/OgR8ZGBhUpe6kXyscvM7MwOgqdaWPgOeYGZhGh07q4GmmBeZw
                                2bZK3Um/Bn5hSGAOPyatUnfSr4G/mQ2Yw/2SSR38yFTABJ4MWKXupF/D8gwDTODVblXqTvo1rMoM
                                wATezlWl7qRfw2JcfRjdJomq1J30a1iDGw+j27ZMlbqTfg3RXHQY3U5BqtSd9GtI5H7D6PbuUKXu
                                pF9DENcahnZkeyp1J/0a5uc2w9C+kpxK3Um/hmm5xDC075amUnfSr2E27i6Ma5y6SB2TcmthXKN1
                                pVJ30q8/0P+j3fS3YXmuAozr4bKuhT6j/gXu6i99pL8afuJ+sLrelHPq3+F7+ud48Sfpf/NIfzV8
                                wDVidL3wDtTf+NvG+UmeUX+6J/W/gf25bXCtN3Go/iVf0f/ykasvrpfwXS4iDGqnTlSBDtPfFb7E
                                FYQRfZiHCsxD/dWQyy2HEf1WoIrTQ/3VsDzDAEPoOj3SXw08x8zAvrpOj/RX/3H1EnibWYJ3VJme
                                0f/gFe/9K+CWWYK/VJke6q/ex97/f1iHWWIVFaeH+qu/Z4SfAWIYJwJVrq70s+FN9KPC+IwTaWaP
                                hMjBhowTaUQOODNORFE44JKJIorIAZdMFDkCCiFysC0TRQiFA24ZKkKIHHDLUJEgIw8iB5szVCTw
                                MQ74kbliej7GAb8xV8wtpg0iB3swV8xN5IA7zBUTUzjgPqPFxEQOuM9oMaukMIgc7MRoMSWFA55h
                                upiSyAHPMF3MJ6wKIgf7MV3Mx8c44EkGjMmcqnDWRzPL+C1gWAaMiVXqbvXjGcz108J0DBiBKnVX
                                +tlghv3BIIMBYxWVulv9+Bu++91hBWaM1VXqrvSznR32jWBZZgx+UKm71Y83svn/ELhixuAFlbor
                                /exFb/9D4HnGDD5VqbvVj3/x8AuAzxkz2Eul7ko/Ezk4hDGDQ1XqbvVjYFNGC77gtmqVuiv9DHiX
                                KYIveDJglbpb/Rh4xLTAF3wYqkrdlX4GXDAYcLSdglSpu9WPYUkGAI52cHgqdVf6GaRz1+FoIzSm
                                UnerH0MKdxoONXhIKnVX+hlMyPWFQ83YjErdrX4MA3NN4VBJbajUXelnMAY3Eo6zQgMqdbf6MRzL
                                zYPjrLzrK3VX+hnsxiWD41jrVyp1t/oxfMxlguNY30+q1F3pZ/AK9wYOYk1/qFJ3qx/DT9wPOIh1
                                vJNK3ZV+xvJcBTiIzXukSt2tfswyvOVwBOt1EJW6K/2MRN5dOIJNOrJK3a1+zMy8i3AEG3NGlbor
                                /YxJeMNgdzZjkkrdrX7MYLwxsDsbcAWVutJHDMCbAbuz9YJV1UofMRLvCuzO+gtTSSt9xKi8Q7Av
                                ezBDJa30ETPwbsG+7MR5VdJKHzEb7xzsy36cSyWt9BEz8y7CjizKKVTSSh+RwjsKO7I0h1VJK31E
                                Iu8u7MgCHUolrfQR6bzTsBebdASVtNJHrMS7DnuxVb+oqnbSr1mVGwB7sWEPVlUrfcTyXAXYi1V7
                                gEpa6SO44FrALuzc/VTSSh/BL1wR2IX9u61KWukjeILrAruwiz9XSSt9BC9ydWB7lvLbKmmlj+AD
                                rhFsz4J+SSWt9BFsxJWC7VnWD1XSSh/BDlwv2Jit/ZtKWukj2JmrBhuzwa9U1U76NRzItYON2eYn
                                VbXSR/AN7h9saeWdXkkrfQTf5i7Cllbb75W00kcwEvcStrTCrq+klT6CUbmjsKXUvV9JK30EM3Bf
                                YTNhAaiklT6C2bi7sJmAGFTSSh/BzNxj2MykYaiklT6CFO40bGO6QlTVTvo1JHK/YRtT1KKqVvoI
                                ornosI1hs1FJK30Ey3DpYQOj9aOSVvoIlmQAYAMjtKSSVvoIlmcYYAPf6kolrfQRcMFgwAaObEwl
                                rfQR8AtDAp86IDaVtNJHwBMMDHxqp/BU0kofAS8yPPCpDSNUSSt9BHzAIMFHNqlRVe2kXwMbMVTw
                                kbfLVFUrfQRszXTBR15KVCWt9BGwJ5MG73umVZW00kfAUUwdvO+3blXSSh8B32AC4X2XDauklT4C
                                vs00wvu6aX/0ETASkwmv6ab90UfAqEwpPNZN+6OP/hz2fwGjMqVwz1XYLokcjM+Uwq/uZEzhYAoG
                                FX4lcjA7gwo/u58xkYMpGFT4gcJBBrMKPxA5yGBW4drDhokczMKswl+eCZjIwSzMKvzFxzhIYlzh
                                Pz7GQRjjCu3JeokcTMS4QvMxDvKYWPiXj3EQycTCC+kSOZiLiQUf4yCWoWV1PsZBMEPL6kQOghla
                                lvZSt0QOpmNoWZfCQTxzy7pEDuKZWxb1arREDmZkblmRwsEijC4rEjlYhNFlOW8US+RgUkaXtSgc
                                LMX0shaRg6WYXhbyXq5EDuZlelnF260SOZiX6WUVPsbBggwwS/AxDtZkgMn3SahEDqZmgMnnYxws
                                ywwTzsc4WJkZJtmHlRI5mJ0ZJpmPcbA4Y0wsH+MAY0ymzxMlchDAGJNJ5IATY0wghQOKSSbNJn0S
                                OchgkkkjcsCZSSaKwgGXDDNRRA64ZJjJsVWcRA5iGGZCKBxwyzwTQuSAW+aZBBuWSeQgiXlmettm
                                SeQgiXlmej7GAb8x0szNxzjgDiPNxDZvkshBGCPNxHyMA+4z1czKxzjgIVPNlPYIkshBHlPNlHyM
                                A55hsJmPj3HAkww2k9mpRiIHkQw2kxE54HkGm5koHPASs8009kuRyEEqs800RA54ldlmDgoHvMF4
                                M4FdOyRyEMx4MwEf44D3mHBGp3DA2ww5Q1M44BPmnKHtlCKFg0UYdcalcMCHTDuDUjjgcwaeQe1R
                                I4WD1Zh5RqRwwCaMPSMSOWATxp7hKBywFZPPWBQO2JDhZyybB0nhYGXmn4EoHLAtK4BRKBywOVuA
                                UWzbJIUDTiwChqBwwB7sAr5P4YCdWAd834ZZUjjgko3AlykcsB9LgW9SOGBX9gLftFWZFA74kdXA
                                1ygcsDfbge9QOOAAFgTfsUmcFA64z47gCxQOOIY1wdEUDjiMTcHRRA44jE3BoRQOOJJlwXEUDjiY
                                fcFxPu+TwgEvsTI4iMIBx7M1OILCAV9hcXCEDxOlcMB77A52p3DAt1gf7EvhgC+yQdjXJ5VSOOBD
                                lgg7Ujjgu+wRdvR2qBQO2IRVwl4UDvg624RdKBwwAguFXbzXKoUDtmWnsD2FAwZhrbAxhQPGYbOw
                                sTdypXDATiwXtuRjHDAUy4XNKBwwGvuFzbyRK4UDdmXFsA2FAwZky7ABhQPGZNGwgVeLpXDAMewa
                                PqVwwLCsGz6icMDIbBw+8lK0FA44mKXD+xQOGJy9w5sUDhif1cObnu+WwgHfYvvwDoUDpmAB8TKF
                                A2ZhB/GyJ9OlcMDXWUO8RuGAidhEvEDhgLlYRrxA5IC5WEY8S+GA6dhHPOuZeikcMBQriacoHDAj
                                W4nHFA6YlMXEYw8DpnDAmOwmHlA4YF7WE/coHDA1G4p77jdM4YDBWVL8SuGA2dlT/EzhgABWFT+7
                                kzGFA2ZhW/EDhQMyWFhcUzgghp3Ftd9KpnDAdKwt/qJwQBKbi/8oHBDG8uI/P8ZM4YB52V80H+OA
                                PPYX/1I4IJIVxr9+jJnCAbOzxVA4IJZFtjqFA4LZZau77ZnCATGss6UpHJDNRluXwgHxLLV1XSVN
                                4YA89tqiFA5YgdW2IoUDFmG7reiyagoHBLPglqNwwDrsuOWcw6ZwQDxrbi0KByzFpluIwgGrsewW
                                Um1TOGAd9t0qFA5YkJW3hHPbRA5YipW3BB/jgDXZevkUDliWxRdO4YCV2X3hTnlTOGBZ1l8yhQMW
                                ZwPGUjgASzCWwgHYg5kUDuDEKgQglsgBEEvkAIglcgDEEjkAYokcALFEDoBYIgdALJEDIJbIARBL
                                5ACIJXIAxBI5AGKJHACxRA6AWCIHQCyRAyCWyAEQS+QAiCVyAMQSOQBiiRwAsUQOgFgiB0AskQMg
                                lsgBEEvkAIglcgDEEjkAYokcALFEDoBYIgdALJEDIJbIARBL5ACIJXIAxBI5AGKJHACxRA6AWCIH
                                QCyRAyCWyAEQS+QAiCVyAMQSOQBiiRwAsUQOgFgiB0AskQMglsgBEEvkAIglcgDEEjkAYokcALFE
                                DoBYIgdALJEDIJbIARBL5ACIJXIAxBI5AGKJHACxRA6AWCIHQCyRAyCWyAEQS+QAiCVyAMQSOQBi
                                iRwAsUQOgFgiB0AskQMglsgBEEvkAIglcgDEEjkAYokcALFEDoBYIgdALJEDIJbIARBL5ACIJXIA
                                xBI5AGKJHACxRA6AWCIHQCyRAyCWyAEQS+QAiCVyAMQSOQBiiRwAsUQOgFgiB0AskQMglsgBEEvk
                                AIglcgDEEjkAYokcALFEDoBYIgdALJEDIJbIARBL5ACIJXIAxBI5AGKJHACxRA6AWCIHQCyRAyCW
                                yAEQS+QAiCVyAMQSOQBiiRwAsUQOgFgiB0AskQMglsgBEEvkAIglcgDEEjkAYokcAKH++ef/LB+8
                                X8xRFA0AAAAASUVORK5CYII=</image>
                                      <description>جهت تست 1</description><rsCode>-1</rsCode><transactionCode>-1</transactionCode>
                                      <otherValues/><errorMessage></errorMessage>
                                      <responseTimeMillis>0</responseTimeMillis><requestId></requestId>
                                    </com.fanap.business.deposit.valueobjects.SignatureVO>
                                  </customerSignatures>
                                  <customerNumber>11954</customerNumber>
                                  <rsCode>CU_01</rsCode>
                                  <transactionCode>-1</transactionCode>
                                  <otherValues/>
                                  <errorMessage></errorMessage>
                                  <responseTimeMillis>2012</responseTimeMillis>
                                  <requestDateTime>1399/03/29-11:37.42.654</requestDateTime>
                                  <responseDateTime>1399/03/29-11:37.44.666</responseDateTime>
                                </com.fanap.business.deposit.valueobjects.CustomerSignatureVO>";
            await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);
            Assert.Contains("Rscode :1", DispatcherMessage.EndPointResponse.Replace('"', ' '));
        }
        [Fact]
        public async Task Mediator_InvalidData_GeneralVOException()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber' : '11954'}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);


            DispatcherMessage.EndPointResponse = @"<com.fanap.business.deposit.valueobjects.GeneralVO>
                    < rsCode > EXCEPTION </ rsCode >
                    < transactionCode > -1 </ transactionCode >
                    < otherValues />
                    < errorMessage > NumberFormatException while trying to cast { request.CustomerNumber}
                                to java.lang.Long for customerNumber </ errorMessage >
                    < responseTimeMillis > 22183 </ responseTimeMillis >
                    < requestDateTime > 1399 / 05 / 07 - 11:01.02.436 </ requestDateTime >
                    < responseDateTime > 1399 / 05 / 07 - 11:01.24.619 </ responseDateTime >
                    </ com.fanap.business.deposit.valueobjects.GeneralVO > ";
            await Assert.ThrowsAsync<InvalidOperationException>(async () =>
            {
                await Mediator.MediateOutFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });

        }
        [Fact]
        public async Task GetCustomerSignature_WhenCustomerNumberIsNull_ReturnMediatorException()
        {

            DispatcherMessage.BodyBytes = Encoding.UTF8.GetBytes(@"{'CustomerNumber' : ''}");

            await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            await Assert.ThrowsAsync<MediatorException>(async () =>
            {
                await Mediator.MediateInFlow(DispatcherMessage, Logger, RequestManager, CacheService);

            });

        }
    }
}
