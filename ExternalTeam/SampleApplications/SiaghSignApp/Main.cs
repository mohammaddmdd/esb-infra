using SiaghSignApp.CommonHelper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Forms;

namespace SiaghSignApp
{
    public partial class Main : Form
    {
        private byte[] _key;
        private byte[] _iv;
        private string _rsaPrivateKey;
        private X509Certificate2 _signingCert;

        public Main()
        {
            InitializeComponent();
            _key = Convert.FromBase64String("pmWkWSBCL51Bfkhn79xPuKBKHz//H6B+mY6G9/eieuM=");
            _iv = new byte[16] { 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0 };
            _rsaPrivateKey = "<RSAKeyValue><Modulus>ptw6a4zgfGPK8Qchm1O4K93DSyvhIVRFY+sLMSe5YvWODnHqU94Rg5/m5y+MHFxnG0V37tkmw1/EsqkPtwbRbyK14cWFJSJFZuRGxhlEAQO00zYBintEXPF0nsBM5IhDsdk60U5Fuph4e3I5DuaEdFzil7IryTsxTUCx/9TeCni1/QKIfhE21sY22JJEOBn57G0fOAawSkDGHbA3hpEaYLCEBqt5vwU8ErQkNfkKwcPaRdqAFvYVQrMdRqowgQ4YCu8P/znC9kenz4zY4T+CDvkat4svrJNQtCVLATOq6Pvbnmnquzf9eiIx7F8rJXF5oOFAD+93hKBKJpf2CW7lLQ==</Modulus><Exponent>AQAB</Exponent><P>1+BKc1N+B8CO/cNXIzcqu8YMrOOajhTszSODQbx9GF7P5syLBAlNLPPEbAFOSFrtmchfI4WGs3UqFi/vwYoVvrBC9hwjIeeXaqlmP8p6TXc/nNPgC7vkg8oJ0mxJC4U24mGPt2dsCwxgT0mLjROZPcRZF7FMYobUhs0HrMXmGXs=</P><Q>xd+wZbAXnQNBTSSnJTxAiFOIHdOMwwrbUtCg2QxK5tgxJciQ3Y7YhozMobqYKCfkgxvth0CM38nWlCFwgQ1sob28IzTWkXHNUv/zfCDszn2Q9x9zOfzUmWH2thhhyuX1tBewO581zZsUBA7fR2Xqvcs2XfuALU8XSR5YsSDdF3c=</Q><DP>sLAbP5kuphms73Zac7BLgbTv2vHPJktqJdzTKZKksLWpZDY18e/LAufh9KR89iu2HRArDl/TiD51XAOQMNBcS97ob5dIChALlnlf/wYyZAUeQ7YGwpPezR8oOtn2Tz+RVGiVwH8dp01R5pNDbQyFeFCkuweahWnluQ9HINo5ItE=</DP><DQ>NJSfZDYp4DBIPv6ZZ9yd7Vv9FKfthLqy00vbIjIRCUyzqq2kSSu3P/HUQrm5yxnmsCxQrxspFCKnYY+NPM3baxNnFhfpWJbcD80x329EXg6h4fk6flNAD04n5/WMrwTyiJuu2fkRrAQkinuFO4zKlwqT9N9rDR8yOdzVhqQL/Ds=</DQ><InverseQ>bC0omzhNWN22zoGsvDzBx54t++TLO1ZhtBeKtRLhIwtbjrTU7SpzqtGkl1+j64/PQndVijPOAGiQmjspsBDZANtVp3ej3blwKlTc9cD3IIVM2WaAmOk/vwb+oxSudNWOzZoo2V5F2CNghToidXfrqyYsg/5ovGxh+e4LKxgmKGg=</InverseQ><D>PJdAB4nygnjiWr/SLksqV5OBtSxL5gRp5iyVtdXM9ehhG1G2W5oKFhfcixqy8CGFt1t0f6EO+GcwUAggEsBBEPAzx7Yn8SIOvZwrLwhBr3SfFwtHZ/f3DSEIzhTaVyo8GrrdJuAbZfSz22/Q1F5UvsRz683hJIOAFaNmf5XWw0oX3SGLURjKJGR0trml9PfUQqoXlWyHbC6/d9rPHQOH/40d/Hi+MW9+ckKXiOB0bmLt+By+105JE/qa0AN2hxYbKLvigcf1Y2zqxdBNteBMwzbwKRR8ufYEPG3MydgOAVlgrGwe7M6QtIg6iNNzHZ9x5ewjZ/hm1QPoVtSLRBvBqQ==</D></RSAKeyValue>";
            _signingCert = Certificates.LoadCertificate("063962c904bfb9c4ca1e7788c197dd33cc4f3e0e");
        }

        private void plainToSignBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(plainTextBox.Text))
                {
                    MessageBox.Show("Plain text box is empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var cmsSignature = CmsSignature.Encode(Encoding.UTF8.GetBytes(plainTextBox.Text), _signingCert, _rsaPrivateKey);
                plainSignedTextBox.Text = string.Empty;
                plainSignedTextBox.Text = Convert.ToBase64String(cmsSignature);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void signToPlainBtn_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(plainSignedTextBox.Text))
                {
                    MessageBox.Show("Signed plain text box is empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var decodedSign = CmsSignature.Decode(Convert.FromBase64String(plainSignedTextBox.Text));
                plainTextBox.Text = string.Empty;
                plainTextBox.Text = Encoding.UTF8.GetString(decodedSign);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void signToCipherBtn1_Click(object sender, EventArgs e)
        {
            try
            {
                var cipherText = AESEncryption.Encrypt(Convert.FromBase64String(plainSignedTextBox.Text), _key, _iv);

                plainSignedCipherTextBox.Text = string.Empty;
                plainSignedCipherTextBox.Text = Convert.ToBase64String(cipherText);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cipherToSignBtn1_Click(object sender, EventArgs e)
        {
            try
            {
                var plainText = AESEncryption.Decrypt(Convert.FromBase64String(plainSignedCipherTextBox.Text), _key, _iv);
                plainSignedTextBox.Text = string.Empty;
                plainSignedTextBox.Text = Convert.ToBase64String(plainText);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void plainToCipherBtn_Click(object sender, EventArgs e)
        {
            try
            {
                var cipherText = AESEncryption.Encrypt(Encoding.UTF8.GetBytes(plainTextBox.Text), _key, _iv);

                plainCipherTextBox.Text = string.Empty;
                plainCipherTextBox.Text = Convert.ToBase64String(cipherText);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cipherToPlainBtn_Click(object sender, EventArgs e)
        {
            try
            {
                var plainText = AESEncryption.Decrypt(Convert.FromBase64String(plainCipherTextBox.Text), _key, _iv);
                plainTextBox.Text = string.Empty;
                plainTextBox.Text = Encoding.UTF8.GetString(plainText);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cipherToSignBtn2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(plainCipherTextBox.Text))
                {
                    MessageBox.Show("Cipher text box is empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var cmsSignature = CmsSignature.Encode(Convert.FromBase64String(plainCipherTextBox.Text), _signingCert,_rsaPrivateKey);
                plainCipherSignedTextBox.Text = string.Empty;
                plainCipherSignedTextBox.Text = Convert.ToBase64String(cmsSignature);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void signToCipherBtn2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(plainCipherSignedTextBox.Text))
                {
                    MessageBox.Show("Signed cipher text box is empty.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var decodedSign = CmsSignature.Decode(Convert.FromBase64String(plainCipherSignedTextBox.Text));
                plainCipherTextBox.Text = string.Empty;
                plainCipherTextBox.Text = Convert.ToBase64String(decodedSign);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void clearAll_Click(object sender, EventArgs e)
        {
            plainTextBox.Text = string.Empty;
            plainCipherTextBox.Text = string.Empty;
            plainSignedTextBox.Text = string.Empty;
            plainSignedCipherTextBox.Text = string.Empty;
            plainCipherSignedTextBox.Text = string.Empty;
        }
    }
}
