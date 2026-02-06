using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Polly;
using ServiceBus.ApiGateway.Business.Dashboard;
using ServiceBus.ApiGateway.Business.Log;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.Cryptography;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using ServiceBus.Dashboard.Core.Business.Services;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;

namespace TestSuperAdminTool
{
    public partial class Form1 : Form
    {
        public IConfiguration Configuration { get; }
        ConectionStringDecoderEncoderDecoder decoder;
        string connectionString = "Data Source=10.100.8.238;Initial Catalog=EsbEndVersion;Persist Security Info=True;User ID=appuser;Password=123;";
        public Form1()
        {
            InitializeComponent();
            decoder = GetDecoder();
        }

        private void btnEncrypt_Click(object sender, EventArgs e)
        {
            txtEncrpt.Text = decoder.EncodePassword(txtUsers.Text, SuperAdmin.Encryptionkey);
        }

        private ConectionStringDecoderEncoderDecoder GetDecoder()
        {
            var aesCryptography = new AesCryptography();
            var decoder = new ConectionStringDecoderEncoderDecoder(aesCryptography, null);
            return decoder;
        }

        private void btnAddUpdate_Click(object sender, EventArgs e)
        {
            txtEncrpt.Text = decoder.EncodePassword(txtUsers.Text, SuperAdmin.Encryptionkey);
            int result;

            //First method
            SqlConnection con = new SqlConnection(connectionString);

            con.Open();
            SqlCommand cmd = new SqlCommand(@$"select * from appsettings where [key] = '{Constants.SuperAdminKey}'", con);
            SqlDataReader dr = cmd.ExecuteReader();
            var record = dr.Read();

            dr.Close();
            if (record)
            {
                cmd = new SqlCommand(@$"UPDATE AppSettings SET Value = '{txtEncrpt.Text}'  where [key] = '{Constants.SuperAdminKey}'", con);
                result = cmd.ExecuteNonQuery();
                MessageBox.Show("Update was " + ((result == 1) ? "successfull." : "unSuccessfull."));
            }
            else
            {
                cmd = new SqlCommand(@$"INSERT into AppSettings (Id, [Key],[Value],[Description], IsEncrypted) Values(NEWID(), '{Constants.SuperAdminKey}', '{txtEncrpt.Text}', '', 0)", con);
                result = cmd.ExecuteNonQuery();
                MessageBox.Show("Insert was " + ((result == 1) ? "successfull." : "unSuccessfull."));
            }


            //Using entity FrameWork
            ExeConfigurationFileMap fileMap = new ExeConfigurationFileMap();
            fileMap.ExeConfigFilename = @"D:\Source\esb\Dashboard\ServiceBus.Dashboard.Api\appSettings.json"; //Path to your config file

            //Configuration configuration = System.Configuration.ConfigurationManager.OpenMappedExeConfiguration(fileMap, ConfigurationUserLevel.None); // OpenMappedMachineConfiguration(fileMap);
                                                                                                                                                      //return configuration.AppSettings.Settings["Environment"].Value;

            //var connectionStringDecodeKey = configuration.GetSection("ConnectionStrings").GetValue<string>("Seed");
            //var decodPasswordInConnectionsString = configuration.GetSection("ConnectionStrings").GetValue<bool>("DecodPasswordInConnectionsString");
            //var customRoot = ((ConfigurationRoot)configuration).CreateCustomConfig(decoder, decodPasswordInConnectionsString);
            //var dbContext = BaseContext.CreateContext(currentUser, customRoot, null /*services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()*/);
            //dbContext.

            //var customRoot = ((ConfigurationRoot)configuration).CreateCustomConfig(decoder, decodPasswordInConnectionsString);
            //var  context = BaseContext.CreateContext(currentUser, customRoot, null /*services.BuildServiceProvider().GetRequiredService<ILoggerFactory>()*/);
            //var  appSettings = context.AppSettings.Where(x => x.Key != Constants.SuperAdminKey).ToListAsync();


        }
    }
}