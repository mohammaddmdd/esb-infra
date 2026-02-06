using Newtonsoft.Json;
using SiaghSignApp.CommonHelper;
using SiaghSignApp.Models;
using System;
using System.Text;
using System.Windows.Forms;

namespace SiaghSignApp
{
    public partial class NewEnc : Form
    {
        public NewEnc()
        {
            InitializeComponent();
        }

        private void Enc_Click(object sender, EventArgs e)
        {
            try
            {
                var signMessage = EncryptionHelper.SignMessage(txt_body.Text.Trim(), txt_privateKey.Text.Trim());
                var encMessage = EncryptionHelper.EncryptMessage(signMessage, txt_publicKey.Text.Trim());
                txt_response.Text = JsonConvert.SerializeObject(encMessage);               
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }

        }

        private void Dec_Click(object sender, EventArgs e)
        {
            try
            {
                var transferMessageEnc = JsonConvert.DeserializeObject<TransferMessageForEncrypt>(txt_body.Text.Trim());
                var transferMessage = TransferMessage.Set(transferMessageEnc);

                var decryptMessage = EncryptionHelper.DecryptMessage(transferMessage, txt_privateKey.Text.Trim());
                if (decryptMessage == null)
                    throw new Exception("ProblemInDecryptMessage");

                var VerifySignature = EncryptionHelper.VerifySignMessage(transferMessage, decryptMessage, txt_publicKey.Text.Trim());
                if (!VerifySignature)
                    throw new Exception("InvalidSignature");

                txt_response.Text = Encoding.UTF8.GetString(decryptMessage.originalMessage);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
    }
}
