using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Jose;

namespace PichakDirectCall
{
    public partial class Form1 : Form
    {
        private const string PichakUserName = "PasargadUser";
        private const string PichakUserpass = "P@$4rg@dP@$$";
        private const string PichakSignFinger = "7c0b306bca793b2a4d575a9d4b5e92b8c87e967b";
        private const string PichakNetWorkFinger = "292d0b0ebca529ac893250705308260909816726";

        public Form1()
        {
            InitializeComponent();
           
            txt_url.Text = "https://pasargad.pichak.nibn.ir:9911/api/pichak/";
            txt_auth.Text = "0";
            txt_terminal.Text = "internetBank";
            txt_branchCode.Text = "1234567";
            txt_user.Text = "";
        }

        private async void btn_Send_Click(object sender, EventArgs e)
        {
            Application.DoEvents();
            btn_Send.Enabled = false;
            btn_Send.Text = "Sending...";
            btn_Send.BackColor = Color.Chartreuse;
            await Task.Run(() =>
            {
                try
                {
                    var payload = txt_auth.Text + txt_terminal.Text + txt_branchCode.Text + txt_user.Text + txt_req.Text;
                    var signature = GenerateJwt(PichakSignFinger, payload, true, detachPayload: true);
                    var httpClientHandler = new HttpClientHandler
                    {
                        ServerCertificateCustomValidationCallback = (message, certificate2, arg3, arg4) => true,
                        SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls | SslProtocols.Tls11,
                    };
                    httpClientHandler.ClientCertificates.Add(GetCertificateByThumbPrint(PichakNetWorkFinger));

                    using (var httpClient = new HttpClient(httpClientHandler, disposeHandler: false))
                    {
                        var httpRequest = new HttpRequestMessage
                        {
                            Method = new HttpMethod("POST"),
                            RequestUri = new Uri(txt_url.Text)
                        };

                        httpRequest.Headers.Add("Authorization", new[] { $"Basic {Convert.ToBase64String(Encoding.UTF8.GetBytes($"{PichakUserName}:{PichakUserpass}"))}" });
                        httpRequest.Headers.Add("x-jws-signature", new[] { signature });
                        httpRequest.Headers.Add("callerTerminalName", new[] { txt_terminal.Text });
                        httpRequest.Headers.Add("callerBranchCode", new[] { txt_branchCode.Text });
                        httpRequest.Headers.Add("callerBranchUserName", new[] { txt_user.Text });
                        httpRequest.Headers.Add("customerAuthStatus", new[] { txt_auth.Text });

                        var bodyBytes = Encoding.UTF8.GetBytes(txt_req.Text);
                        var byteArrayContent = new ByteArrayContent(bodyBytes);
                        byteArrayContent.Headers.Add("Content-Type", "application/json");
                        httpRequest.Content = byteArrayContent;

                        var httpResponse = httpClient.SendAsync(httpRequest).Result;
                        var responseBody = httpResponse.Content.ReadAsStringAsync().Result;
                        txt_res.Text = responseBody;
                        txt_header.Text = $"StatusCode:{httpResponse?.StatusCode} - Headers:{httpResponse?.Headers}";
                    }
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message + "**" + exception.InnerException + "**" + exception.StackTrace);
                }
            });

            btn_Send.Text = "send";
            btn_Send.BackColor = default;
            btn_Send.Enabled = true;
        }

        public string GenerateJwt(string certificateFingerPrint, string payload, bool addCertificateHeader = false, Dictionary<string, object> extraHeaders = null, bool detachPayload = false)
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

                var certificateString = Convert.ToBase64String(certificate.Export(X509ContentType.Cert), Base64FormattingOptions.None);


                if (extraHeaders == null)
                    extraHeaders = new Dictionary<string, object>();

                if (addCertificateHeader)
                    extraHeaders.Add("x5c", new[] { certificateString });

                var options = new JwtOptions
                {
                    DetachPayload = detachPayload
                };
                var token = JWT.Encode(payload, certificate.GetRSAPrivateKey(), JwsAlgorithm.RS256, extraHeaders, options: options);

                return token;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.StackTrace);
                throw;
            }
        }

        private static X509Certificate GetCertificateByThumbPrint(string thumbprint)
        {
            try
            {
                X509CertificateCollection collection;

                using (var certCollectionLocalMachine = new X509Store(StoreName.My, StoreLocation.LocalMachine))
                {
                    certCollectionLocalMachine.Open(OpenFlags.ReadOnly);
                    collection = certCollectionLocalMachine.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, false);
                    if (collection.Count == 0)
                    {
                        using (var certCollectionCurrentUser = new X509Store(StoreName.My, StoreLocation.CurrentUser))
                        {
                            certCollectionCurrentUser.Open(OpenFlags.ReadOnly);
                            collection = certCollectionCurrentUser.Certificates.Find(X509FindType.FindByThumbprint, thumbprint, false);
                            certCollectionCurrentUser.Close();
                        }
                    }
                    certCollectionLocalMachine.Close();
                }

                if (collection.Count > 0)
                    return collection[0];

                throw new Exception($@"SSL ThumbPrint NotFound {thumbprint}");
            }
            catch (Exception ex)
            {
                throw new Exception($"SSLThumbPrintNotFound");
            }
        }
    }
}
