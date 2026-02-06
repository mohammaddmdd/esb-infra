namespace WSDLTest
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.CIFBtn = new System.Windows.Forms.Button();
            this.CIFtabControl = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnverifyShetabCard = new System.Windows.Forms.Button();
            this.btnSendSMS = new System.Windows.Forms.Button();
            this.inquiryAccountTransaction = new System.Windows.Forms.Button();
            this.getSepahReferenceRetrievalNumberBtn = new System.Windows.Forms.Button();
            this.getShetabCardInfoBtn = new System.Windows.Forms.Button();
            this.getAccountInfoBtn = new System.Windows.Forms.Button();
            this.InquiryAccountInfoBtn = new System.Windows.Forms.Button();
            this.sepahCardToShetabCardTransferBtn = new System.Windows.Forms.Button();
            this.getCustomerListOfAccountBtn = new System.Windows.Forms.Button();
            this.getStatementByDateBtn = new System.Windows.Forms.Button();
            this.getStateByDateTimeBtn = new System.Windows.Forms.Button();
            this.ReverseTransactionBtn = new System.Windows.Forms.Button();
            this.IntlAccMoneyXferReqBtn = new System.Windows.Forms.Button();
            this.IntlAccMoneyGroupXferReqBtn = new System.Windows.Forms.Button();
            this.SearchCustomerByNumberBtn = new System.Windows.Forms.Button();
            this.SearchRealCustomerBtn = new System.Windows.Forms.Button();
            this.SearchRealCustomerResultBtn = new System.Windows.Forms.Button();
            this.TransferPayaReqBtn = new System.Windows.Forms.Button();
            this.TransferSatnaReqBtn = new System.Windows.Forms.Button();
            this.WithdrawFreeWayTollsBtn = new System.Windows.Forms.Button();
            this.AccountOwnerStatusByCIdBtn = new System.Windows.Forms.Button();
            this.AccountOwnerStatusByNidBtn = new System.Windows.Forms.Button();
            this.DepositsInquiryByAccountNumberBtn = new System.Windows.Forms.Button();
            this.fullBlockingAccountBtn = new System.Windows.Forms.Button();
            this.FullUnBlockingAccountBtn = new System.Windows.Forms.Button();
            this.GetAccountAvgByDateBtn = new System.Windows.Forms.Button();
            this.GetAccountStatusChangeListBtn = new System.Windows.Forms.Button();
            this.GetCustomerAccountListBtn = new System.Windows.Forms.Button();
            this.GetInterestPaidInfoRequestBtn = new System.Windows.Forms.Button();
            this.InquiryGovIbanInfoBtn = new System.Windows.Forms.Button();
            this.InquiryOtherBankIbanInfoBtn = new System.Windows.Forms.Button();
            this.InquiryPayaSatnaBtn = new System.Windows.Forms.Button();
            this.InstallmentContractBtn = new System.Windows.Forms.Button();
            this.PartialBlockingAccountBtn = new System.Windows.Forms.Button();
            this.SearchCustomerByCIdBtn = new System.Windows.Forms.Button();
            this.SuspendAccountBtn = new System.Windows.Forms.Button();
            this.UnSuspendAccountBtn = new System.Windows.Forms.Button();
            this.UnBlockingAccountBtn = new System.Windows.Forms.Button();
            this.btnMCI = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.CIFtabControl.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // CIFBtn
            // 
            this.CIFBtn.BackColor = System.Drawing.Color.LightSkyBlue;
            this.CIFBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CIFBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.CIFBtn.Location = new System.Drawing.Point(803, 483);
            this.CIFBtn.Name = "CIFBtn";
            this.CIFBtn.Size = new System.Drawing.Size(194, 63);
            this.CIFBtn.TabIndex = 30;
            this.CIFBtn.Text = "CIF";
            this.CIFBtn.UseVisualStyleBackColor = false;
            this.CIFBtn.Click += new System.EventHandler(this.CIFBtn_Click);
            // 
            // CIFtabControl
            // 
            this.CIFtabControl.Controls.Add(this.tabPage1);
            this.CIFtabControl.Controls.Add(this.tabPage2);
            this.CIFtabControl.Location = new System.Drawing.Point(0, 0);
            this.CIFtabControl.Name = "CIFtabControl";
            this.CIFtabControl.SelectedIndex = 0;
            this.CIFtabControl.Size = new System.Drawing.Size(1012, 581);
            this.CIFtabControl.TabIndex = 31;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.tableLayoutPanel1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tabPage1.Size = new System.Drawing.Size(1004, 555);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "ClientInfo Mediators";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 5;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel1.Controls.Add(this.btnverifyShetabCard, 2, 7);
            this.tableLayoutPanel1.Controls.Add(this.btnSendSMS, 1, 7);
            this.tableLayoutPanel1.Controls.Add(this.inquiryAccountTransaction, 0, 7);
            this.tableLayoutPanel1.Controls.Add(this.getSepahReferenceRetrievalNumberBtn, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.getShetabCardInfoBtn, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.getAccountInfoBtn, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.InquiryAccountInfoBtn, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.sepahCardToShetabCardTransferBtn, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.getCustomerListOfAccountBtn, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.getStatementByDateBtn, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.getStateByDateTimeBtn, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.ReverseTransactionBtn, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.IntlAccMoneyXferReqBtn, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.IntlAccMoneyGroupXferReqBtn, 4, 1);
            this.tableLayoutPanel1.Controls.Add(this.SearchCustomerByNumberBtn, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.SearchRealCustomerBtn, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.SearchRealCustomerResultBtn, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.TransferPayaReqBtn, 4, 2);
            this.tableLayoutPanel1.Controls.Add(this.TransferSatnaReqBtn, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.WithdrawFreeWayTollsBtn, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.AccountOwnerStatusByCIdBtn, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.AccountOwnerStatusByNidBtn, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.DepositsInquiryByAccountNumberBtn, 4, 3);
            this.tableLayoutPanel1.Controls.Add(this.fullBlockingAccountBtn, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.FullUnBlockingAccountBtn, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.GetAccountAvgByDateBtn, 2, 4);
            this.tableLayoutPanel1.Controls.Add(this.GetAccountStatusChangeListBtn, 3, 4);
            this.tableLayoutPanel1.Controls.Add(this.GetCustomerAccountListBtn, 4, 4);
            this.tableLayoutPanel1.Controls.Add(this.GetInterestPaidInfoRequestBtn, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.InquiryGovIbanInfoBtn, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.InquiryOtherBankIbanInfoBtn, 2, 5);
            this.tableLayoutPanel1.Controls.Add(this.InquiryPayaSatnaBtn, 3, 5);
            this.tableLayoutPanel1.Controls.Add(this.InstallmentContractBtn, 4, 5);
            this.tableLayoutPanel1.Controls.Add(this.PartialBlockingAccountBtn, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.SearchCustomerByCIdBtn, 1, 6);
            this.tableLayoutPanel1.Controls.Add(this.SuspendAccountBtn, 2, 6);
            this.tableLayoutPanel1.Controls.Add(this.UnSuspendAccountBtn, 4, 6);
            this.tableLayoutPanel1.Controls.Add(this.UnBlockingAccountBtn, 3, 6);
            this.tableLayoutPanel1.Controls.Add(this.CIFBtn, 4, 8);
            this.tableLayoutPanel1.Controls.Add(this.btnMCI, 0, 8);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 9;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(998, 549);
            this.tableLayoutPanel1.TabIndex = 31;
            // 
            // btnverifyShetabCard
            // 
            this.btnverifyShetabCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnverifyShetabCard.Location = new System.Drawing.Point(402, 422);
            this.btnverifyShetabCard.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnverifyShetabCard.Name = "btnverifyShetabCard";
            this.btnverifyShetabCard.Size = new System.Drawing.Size(196, 56);
            this.btnverifyShetabCard.TabIndex = 44;
            this.btnverifyShetabCard.Text = "VerifyShetabCard";
            this.btnverifyShetabCard.UseVisualStyleBackColor = true;
            this.btnverifyShetabCard.Click += new System.EventHandler(this.btnverifyShetabCard_Click);
            // 
            // btnSendSMS
            // 
            this.btnSendSMS.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSendSMS.Location = new System.Drawing.Point(202, 422);
            this.btnSendSMS.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSendSMS.Name = "btnSendSMS";
            this.btnSendSMS.Size = new System.Drawing.Size(196, 56);
            this.btnSendSMS.TabIndex = 43;
            this.btnSendSMS.Text = "SendSMS";
            this.btnSendSMS.UseVisualStyleBackColor = true;
            this.btnSendSMS.Click += new System.EventHandler(this.btnSendSMS_Click);
            // 
            // inquiryAccountTransaction
            // 
            this.inquiryAccountTransaction.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inquiryAccountTransaction.Location = new System.Drawing.Point(3, 423);
            this.inquiryAccountTransaction.Name = "inquiryAccountTransaction";
            this.inquiryAccountTransaction.Size = new System.Drawing.Size(194, 54);
            this.inquiryAccountTransaction.TabIndex = 42;
            this.inquiryAccountTransaction.Text = "Inquiry Account Transaction";
            this.inquiryAccountTransaction.UseVisualStyleBackColor = true;
            this.inquiryAccountTransaction.Click += new System.EventHandler(this.InquiryAccountTransaction_Click);
            // 
            // getSepahReferenceRetrievalNumberBtn
            // 
            this.getSepahReferenceRetrievalNumberBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.getSepahReferenceRetrievalNumberBtn.Location = new System.Drawing.Point(2, 2);
            this.getSepahReferenceRetrievalNumberBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.getSepahReferenceRetrievalNumberBtn.Name = "getSepahReferenceRetrievalNumberBtn";
            this.getSepahReferenceRetrievalNumberBtn.Size = new System.Drawing.Size(196, 56);
            this.getSepahReferenceRetrievalNumberBtn.TabIndex = 4;
            this.getSepahReferenceRetrievalNumberBtn.Text = "Get Sepah RRN";
            this.getSepahReferenceRetrievalNumberBtn.UseVisualStyleBackColor = true;
            this.getSepahReferenceRetrievalNumberBtn.Click += new System.EventHandler(this.getSepahReferenceRetrievalNumberBtn_Click);
            // 
            // getShetabCardInfoBtn
            // 
            this.getShetabCardInfoBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.getShetabCardInfoBtn.Location = new System.Drawing.Point(202, 2);
            this.getShetabCardInfoBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.getShetabCardInfoBtn.Name = "getShetabCardInfoBtn";
            this.getShetabCardInfoBtn.Size = new System.Drawing.Size(196, 56);
            this.getShetabCardInfoBtn.TabIndex = 5;
            this.getShetabCardInfoBtn.Text = "Get Shetab Card Info";
            this.getShetabCardInfoBtn.UseVisualStyleBackColor = true;
            this.getShetabCardInfoBtn.Click += new System.EventHandler(this.getShetabCardInfoBtn_Click);
            // 
            // getAccountInfoBtn
            // 
            this.getAccountInfoBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.getAccountInfoBtn.Location = new System.Drawing.Point(402, 2);
            this.getAccountInfoBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.getAccountInfoBtn.Name = "getAccountInfoBtn";
            this.getAccountInfoBtn.Size = new System.Drawing.Size(196, 56);
            this.getAccountInfoBtn.TabIndex = 6;
            this.getAccountInfoBtn.Text = "Get Account Info";
            this.getAccountInfoBtn.UseVisualStyleBackColor = true;
            this.getAccountInfoBtn.Click += new System.EventHandler(this.getAccountInfoBtn_Click);
            // 
            // InquiryAccountInfoBtn
            // 
            this.InquiryAccountInfoBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.InquiryAccountInfoBtn.Location = new System.Drawing.Point(602, 2);
            this.InquiryAccountInfoBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.InquiryAccountInfoBtn.Name = "InquiryAccountInfoBtn";
            this.InquiryAccountInfoBtn.Size = new System.Drawing.Size(196, 56);
            this.InquiryAccountInfoBtn.TabIndex = 7;
            this.InquiryAccountInfoBtn.Text = "Inquiry Account Info";
            this.InquiryAccountInfoBtn.UseVisualStyleBackColor = true;
            this.InquiryAccountInfoBtn.Click += new System.EventHandler(this.InquiryAccountInfoBtn_Click);
            // 
            // sepahCardToShetabCardTransferBtn
            // 
            this.sepahCardToShetabCardTransferBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sepahCardToShetabCardTransferBtn.Location = new System.Drawing.Point(802, 2);
            this.sepahCardToShetabCardTransferBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.sepahCardToShetabCardTransferBtn.Name = "sepahCardToShetabCardTransferBtn";
            this.sepahCardToShetabCardTransferBtn.Size = new System.Drawing.Size(196, 56);
            this.sepahCardToShetabCardTransferBtn.TabIndex = 11;
            this.sepahCardToShetabCardTransferBtn.Text = "CardTransfer";
            this.sepahCardToShetabCardTransferBtn.UseVisualStyleBackColor = true;
            this.sepahCardToShetabCardTransferBtn.Click += new System.EventHandler(this.transferFromSepahCardToShetabCardWithoutCardBtn_Click);
            // 
            // getCustomerListOfAccountBtn
            // 
            this.getCustomerListOfAccountBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.getCustomerListOfAccountBtn.Location = new System.Drawing.Point(3, 63);
            this.getCustomerListOfAccountBtn.Name = "getCustomerListOfAccountBtn";
            this.getCustomerListOfAccountBtn.Size = new System.Drawing.Size(194, 54);
            this.getCustomerListOfAccountBtn.TabIndex = 40;
            this.getCustomerListOfAccountBtn.Text = "Get Customer List Of Account";
            this.getCustomerListOfAccountBtn.UseVisualStyleBackColor = true;
            this.getCustomerListOfAccountBtn.Click += new System.EventHandler(this.GetCustomerListOfAccountBtn_Click_1);
            // 
            // getStatementByDateBtn
            // 
            this.getStatementByDateBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.getStatementByDateBtn.Location = new System.Drawing.Point(202, 62);
            this.getStatementByDateBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.getStatementByDateBtn.Name = "getStatementByDateBtn";
            this.getStatementByDateBtn.Size = new System.Drawing.Size(196, 56);
            this.getStatementByDateBtn.TabIndex = 0;
            this.getStatementByDateBtn.Text = "Get Statement By Date";
            this.getStatementByDateBtn.UseVisualStyleBackColor = true;
            this.getStatementByDateBtn.Click += new System.EventHandler(this.getStatementByDateBtn_Click);
            // 
            // getStateByDateTimeBtn
            // 
            this.getStateByDateTimeBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.getStateByDateTimeBtn.Location = new System.Drawing.Point(402, 62);
            this.getStateByDateTimeBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.getStateByDateTimeBtn.Name = "getStateByDateTimeBtn";
            this.getStateByDateTimeBtn.Size = new System.Drawing.Size(196, 56);
            this.getStateByDateTimeBtn.TabIndex = 3;
            this.getStateByDateTimeBtn.Text = "Get Statement By DateTime";
            this.getStateByDateTimeBtn.UseVisualStyleBackColor = true;
            this.getStateByDateTimeBtn.Click += new System.EventHandler(this.getStateByDateTimeBtn_Click);
            // 
            // ReverseTransactionBtn
            // 
            this.ReverseTransactionBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ReverseTransactionBtn.Location = new System.Drawing.Point(602, 62);
            this.ReverseTransactionBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ReverseTransactionBtn.Name = "ReverseTransactionBtn";
            this.ReverseTransactionBtn.Size = new System.Drawing.Size(196, 56);
            this.ReverseTransactionBtn.TabIndex = 12;
            this.ReverseTransactionBtn.Text = "ReverseTransaction";
            this.ReverseTransactionBtn.UseVisualStyleBackColor = true;
            this.ReverseTransactionBtn.Click += new System.EventHandler(this.ReverseTransactionBtn_Click);
            // 
            // IntlAccMoneyXferReqBtn
            // 
            this.IntlAccMoneyXferReqBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.IntlAccMoneyXferReqBtn.Location = new System.Drawing.Point(2, 122);
            this.IntlAccMoneyXferReqBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.IntlAccMoneyXferReqBtn.Name = "IntlAccMoneyXferReqBtn";
            this.IntlAccMoneyXferReqBtn.Size = new System.Drawing.Size(196, 56);
            this.IntlAccMoneyXferReqBtn.TabIndex = 14;
            this.IntlAccMoneyXferReqBtn.Text = "IntlAccMoneyXferReq";
            this.IntlAccMoneyXferReqBtn.UseVisualStyleBackColor = true;
            this.IntlAccMoneyXferReqBtn.Click += new System.EventHandler(this.IntlAccMoneyXferReqBtn_Click);
            // 
            // IntlAccMoneyGroupXferReqBtn
            // 
            this.IntlAccMoneyGroupXferReqBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.IntlAccMoneyGroupXferReqBtn.Location = new System.Drawing.Point(802, 62);
            this.IntlAccMoneyGroupXferReqBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.IntlAccMoneyGroupXferReqBtn.Name = "IntlAccMoneyGroupXferReqBtn";
            this.IntlAccMoneyGroupXferReqBtn.Size = new System.Drawing.Size(196, 56);
            this.IntlAccMoneyGroupXferReqBtn.TabIndex = 13;
            this.IntlAccMoneyGroupXferReqBtn.Text = "IntlAccMoneyGroupXferReq";
            this.IntlAccMoneyGroupXferReqBtn.UseVisualStyleBackColor = true;
            this.IntlAccMoneyGroupXferReqBtn.Click += new System.EventHandler(this.IntlAccMoneyGroupXferReqBtn_Click);
            // 
            // SearchCustomerByNumberBtn
            // 
            this.SearchCustomerByNumberBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SearchCustomerByNumberBtn.Location = new System.Drawing.Point(202, 122);
            this.SearchCustomerByNumberBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.SearchCustomerByNumberBtn.Name = "SearchCustomerByNumberBtn";
            this.SearchCustomerByNumberBtn.Size = new System.Drawing.Size(196, 56);
            this.SearchCustomerByNumberBtn.TabIndex = 15;
            this.SearchCustomerByNumberBtn.Text = "Search Customer By Number";
            this.SearchCustomerByNumberBtn.UseVisualStyleBackColor = true;
            this.SearchCustomerByNumberBtn.Click += new System.EventHandler(this.SearchCustomerByNumberBtn_Click);
            // 
            // SearchRealCustomerBtn
            // 
            this.SearchRealCustomerBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SearchRealCustomerBtn.Location = new System.Drawing.Point(402, 122);
            this.SearchRealCustomerBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.SearchRealCustomerBtn.Name = "SearchRealCustomerBtn";
            this.SearchRealCustomerBtn.Size = new System.Drawing.Size(196, 56);
            this.SearchRealCustomerBtn.TabIndex = 16;
            this.SearchRealCustomerBtn.Text = "Search Real Customer";
            this.SearchRealCustomerBtn.UseVisualStyleBackColor = true;
            this.SearchRealCustomerBtn.Click += new System.EventHandler(this.SearchRealCustomerBtn_Click);
            // 
            // SearchRealCustomerResultBtn
            // 
            this.SearchRealCustomerResultBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SearchRealCustomerResultBtn.Location = new System.Drawing.Point(603, 123);
            this.SearchRealCustomerResultBtn.Name = "SearchRealCustomerResultBtn";
            this.SearchRealCustomerResultBtn.Size = new System.Drawing.Size(194, 54);
            this.SearchRealCustomerResultBtn.TabIndex = 17;
            this.SearchRealCustomerResultBtn.Text = "Search Real Customer Result";
            this.SearchRealCustomerResultBtn.UseVisualStyleBackColor = true;
            this.SearchRealCustomerResultBtn.Click += new System.EventHandler(this.SearchRealCustomerResultBtn_Click);
            // 
            // TransferPayaReqBtn
            // 
            this.TransferPayaReqBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TransferPayaReqBtn.Location = new System.Drawing.Point(803, 123);
            this.TransferPayaReqBtn.Name = "TransferPayaReqBtn";
            this.TransferPayaReqBtn.Size = new System.Drawing.Size(194, 54);
            this.TransferPayaReqBtn.TabIndex = 18;
            this.TransferPayaReqBtn.Text = "Transfer Paya Request";
            this.TransferPayaReqBtn.UseVisualStyleBackColor = true;
            this.TransferPayaReqBtn.Click += new System.EventHandler(this.TransferPayaReqBtn_Click);
            // 
            // TransferSatnaReqBtn
            // 
            this.TransferSatnaReqBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TransferSatnaReqBtn.Location = new System.Drawing.Point(3, 183);
            this.TransferSatnaReqBtn.Name = "TransferSatnaReqBtn";
            this.TransferSatnaReqBtn.Size = new System.Drawing.Size(194, 54);
            this.TransferSatnaReqBtn.TabIndex = 23;
            this.TransferSatnaReqBtn.Text = "Transfer Satna Request";
            this.TransferSatnaReqBtn.UseVisualStyleBackColor = true;
            this.TransferSatnaReqBtn.Click += new System.EventHandler(this.TransferSatnaReqBtn_Click);
            // 
            // WithdrawFreeWayTollsBtn
            // 
            this.WithdrawFreeWayTollsBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.WithdrawFreeWayTollsBtn.Location = new System.Drawing.Point(203, 183);
            this.WithdrawFreeWayTollsBtn.Name = "WithdrawFreeWayTollsBtn";
            this.WithdrawFreeWayTollsBtn.Size = new System.Drawing.Size(194, 54);
            this.WithdrawFreeWayTollsBtn.TabIndex = 22;
            this.WithdrawFreeWayTollsBtn.Text = "Withdraw Free Way Tolls";
            this.WithdrawFreeWayTollsBtn.UseVisualStyleBackColor = true;
            this.WithdrawFreeWayTollsBtn.Click += new System.EventHandler(this.WithdrawFreeWayTollsBtn_Click);
            // 
            // AccountOwnerStatusByCIdBtn
            // 
            this.AccountOwnerStatusByCIdBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AccountOwnerStatusByCIdBtn.Location = new System.Drawing.Point(403, 183);
            this.AccountOwnerStatusByCIdBtn.Name = "AccountOwnerStatusByCIdBtn";
            this.AccountOwnerStatusByCIdBtn.Size = new System.Drawing.Size(194, 54);
            this.AccountOwnerStatusByCIdBtn.TabIndex = 19;
            this.AccountOwnerStatusByCIdBtn.Text = "Account Owner Status By CId";
            this.AccountOwnerStatusByCIdBtn.UseVisualStyleBackColor = true;
            this.AccountOwnerStatusByCIdBtn.Click += new System.EventHandler(this.AccountOwnerStatusByCIdBtn_Click);
            // 
            // AccountOwnerStatusByNidBtn
            // 
            this.AccountOwnerStatusByNidBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.AccountOwnerStatusByNidBtn.Location = new System.Drawing.Point(603, 183);
            this.AccountOwnerStatusByNidBtn.Name = "AccountOwnerStatusByNidBtn";
            this.AccountOwnerStatusByNidBtn.Size = new System.Drawing.Size(194, 54);
            this.AccountOwnerStatusByNidBtn.TabIndex = 24;
            this.AccountOwnerStatusByNidBtn.Text = "Account Owner Status By Nid";
            this.AccountOwnerStatusByNidBtn.UseVisualStyleBackColor = true;
            this.AccountOwnerStatusByNidBtn.Click += new System.EventHandler(this.AccountOwnerStatusByNidBtn_Click);
            // 
            // DepositsInquiryByAccountNumberBtn
            // 
            this.DepositsInquiryByAccountNumberBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DepositsInquiryByAccountNumberBtn.Location = new System.Drawing.Point(803, 183);
            this.DepositsInquiryByAccountNumberBtn.Name = "DepositsInquiryByAccountNumberBtn";
            this.DepositsInquiryByAccountNumberBtn.Size = new System.Drawing.Size(194, 54);
            this.DepositsInquiryByAccountNumberBtn.TabIndex = 21;
            this.DepositsInquiryByAccountNumberBtn.Text = "Deposits Inquiry By Account Number";
            this.DepositsInquiryByAccountNumberBtn.UseVisualStyleBackColor = true;
            this.DepositsInquiryByAccountNumberBtn.Click += new System.EventHandler(this.DepositsInquiryByAccountNumberBtn_Click);
            // 
            // fullBlockingAccountBtn
            // 
            this.fullBlockingAccountBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fullBlockingAccountBtn.Location = new System.Drawing.Point(3, 243);
            this.fullBlockingAccountBtn.Name = "fullBlockingAccountBtn";
            this.fullBlockingAccountBtn.Size = new System.Drawing.Size(194, 54);
            this.fullBlockingAccountBtn.TabIndex = 25;
            this.fullBlockingAccountBtn.Text = "Full Blocking Account";
            this.fullBlockingAccountBtn.UseVisualStyleBackColor = true;
            this.fullBlockingAccountBtn.Click += new System.EventHandler(this.FullBlockingAccountBtn_Click);
            // 
            // FullUnBlockingAccountBtn
            // 
            this.FullUnBlockingAccountBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FullUnBlockingAccountBtn.Location = new System.Drawing.Point(203, 243);
            this.FullUnBlockingAccountBtn.Name = "FullUnBlockingAccountBtn";
            this.FullUnBlockingAccountBtn.Size = new System.Drawing.Size(194, 54);
            this.FullUnBlockingAccountBtn.TabIndex = 20;
            this.FullUnBlockingAccountBtn.Text = "Full UnBlocking Account";
            this.FullUnBlockingAccountBtn.UseVisualStyleBackColor = true;
            this.FullUnBlockingAccountBtn.Click += new System.EventHandler(this.FullUnBlockingAccountBtn_Click);
            // 
            // GetAccountAvgByDateBtn
            // 
            this.GetAccountAvgByDateBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GetAccountAvgByDateBtn.Location = new System.Drawing.Point(403, 243);
            this.GetAccountAvgByDateBtn.Name = "GetAccountAvgByDateBtn";
            this.GetAccountAvgByDateBtn.Size = new System.Drawing.Size(194, 54);
            this.GetAccountAvgByDateBtn.TabIndex = 26;
            this.GetAccountAvgByDateBtn.Text = "Get Account Avg By Date";
            this.GetAccountAvgByDateBtn.UseVisualStyleBackColor = true;
            this.GetAccountAvgByDateBtn.Click += new System.EventHandler(this.GetAccountAvgByDateBtn_Click);
            // 
            // GetAccountStatusChangeListBtn
            // 
            this.GetAccountStatusChangeListBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GetAccountStatusChangeListBtn.Location = new System.Drawing.Point(603, 243);
            this.GetAccountStatusChangeListBtn.Name = "GetAccountStatusChangeListBtn";
            this.GetAccountStatusChangeListBtn.Size = new System.Drawing.Size(194, 54);
            this.GetAccountStatusChangeListBtn.TabIndex = 27;
            this.GetAccountStatusChangeListBtn.Text = "Get Account Status Change List";
            this.GetAccountStatusChangeListBtn.UseVisualStyleBackColor = true;
            this.GetAccountStatusChangeListBtn.Click += new System.EventHandler(this.GetAccountStatusChangeListBtn_Click);
            // 
            // GetCustomerAccountListBtn
            // 
            this.GetCustomerAccountListBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GetCustomerAccountListBtn.Location = new System.Drawing.Point(803, 243);
            this.GetCustomerAccountListBtn.Name = "GetCustomerAccountListBtn";
            this.GetCustomerAccountListBtn.Size = new System.Drawing.Size(194, 54);
            this.GetCustomerAccountListBtn.TabIndex = 28;
            this.GetCustomerAccountListBtn.Text = "Get Customer Account List";
            this.GetCustomerAccountListBtn.UseVisualStyleBackColor = true;
            this.GetCustomerAccountListBtn.Click += new System.EventHandler(this.GetCustomerAccountListBtn_Click);
            // 
            // GetInterestPaidInfoRequestBtn
            // 
            this.GetInterestPaidInfoRequestBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GetInterestPaidInfoRequestBtn.Location = new System.Drawing.Point(2, 302);
            this.GetInterestPaidInfoRequestBtn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.GetInterestPaidInfoRequestBtn.Name = "GetInterestPaidInfoRequestBtn";
            this.GetInterestPaidInfoRequestBtn.Size = new System.Drawing.Size(196, 56);
            this.GetInterestPaidInfoRequestBtn.TabIndex = 10;
            this.GetInterestPaidInfoRequestBtn.Text = "Get Interest Paid Info Request";
            this.GetInterestPaidInfoRequestBtn.UseVisualStyleBackColor = true;
            this.GetInterestPaidInfoRequestBtn.Click += new System.EventHandler(this.GetInterestPaidInfoRequestBtn_Click);
            // 
            // InquiryGovIbanInfoBtn
            // 
            this.InquiryGovIbanInfoBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.InquiryGovIbanInfoBtn.Location = new System.Drawing.Point(203, 303);
            this.InquiryGovIbanInfoBtn.Name = "InquiryGovIbanInfoBtn";
            this.InquiryGovIbanInfoBtn.Size = new System.Drawing.Size(194, 54);
            this.InquiryGovIbanInfoBtn.TabIndex = 31;
            this.InquiryGovIbanInfoBtn.Text = "Inquiry Gov Iban Info";
            this.InquiryGovIbanInfoBtn.UseVisualStyleBackColor = true;
            this.InquiryGovIbanInfoBtn.Click += new System.EventHandler(this.InquiryGovIbanInfoBtn_Click);
            // 
            // InquiryOtherBankIbanInfoBtn
            // 
            this.InquiryOtherBankIbanInfoBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.InquiryOtherBankIbanInfoBtn.Location = new System.Drawing.Point(403, 303);
            this.InquiryOtherBankIbanInfoBtn.Name = "InquiryOtherBankIbanInfoBtn";
            this.InquiryOtherBankIbanInfoBtn.Size = new System.Drawing.Size(194, 54);
            this.InquiryOtherBankIbanInfoBtn.TabIndex = 32;
            this.InquiryOtherBankIbanInfoBtn.Text = "Inquiry Other Bank Iban Info";
            this.InquiryOtherBankIbanInfoBtn.UseVisualStyleBackColor = true;
            this.InquiryOtherBankIbanInfoBtn.Click += new System.EventHandler(this.InquiryOtherBankIbanInfoBtn_Click);
            // 
            // InquiryPayaSatnaBtn
            // 
            this.InquiryPayaSatnaBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.InquiryPayaSatnaBtn.Location = new System.Drawing.Point(603, 303);
            this.InquiryPayaSatnaBtn.Name = "InquiryPayaSatnaBtn";
            this.InquiryPayaSatnaBtn.Size = new System.Drawing.Size(194, 54);
            this.InquiryPayaSatnaBtn.TabIndex = 33;
            this.InquiryPayaSatnaBtn.Text = "Inquiry Paya Satna";
            this.InquiryPayaSatnaBtn.UseVisualStyleBackColor = true;
            this.InquiryPayaSatnaBtn.Click += new System.EventHandler(this.InquiryPayaSatnaBtn_Click);
            // 
            // InstallmentContractBtn
            // 
            this.InstallmentContractBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.InstallmentContractBtn.Location = new System.Drawing.Point(803, 303);
            this.InstallmentContractBtn.Name = "InstallmentContractBtn";
            this.InstallmentContractBtn.Size = new System.Drawing.Size(194, 54);
            this.InstallmentContractBtn.TabIndex = 34;
            this.InstallmentContractBtn.Text = "Installment Contract";
            this.InstallmentContractBtn.UseVisualStyleBackColor = true;
            this.InstallmentContractBtn.Click += new System.EventHandler(this.InstallmentContractBtn_Click);
            // 
            // PartialBlockingAccountBtn
            // 
            this.PartialBlockingAccountBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PartialBlockingAccountBtn.Location = new System.Drawing.Point(3, 363);
            this.PartialBlockingAccountBtn.Name = "PartialBlockingAccountBtn";
            this.PartialBlockingAccountBtn.Size = new System.Drawing.Size(194, 54);
            this.PartialBlockingAccountBtn.TabIndex = 35;
            this.PartialBlockingAccountBtn.Text = "Partial Blocking Account";
            this.PartialBlockingAccountBtn.UseVisualStyleBackColor = true;
            this.PartialBlockingAccountBtn.Click += new System.EventHandler(this.PartialBlockingAccountBtn_Click);
            // 
            // SearchCustomerByCIdBtn
            // 
            this.SearchCustomerByCIdBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SearchCustomerByCIdBtn.Enabled = false;
            this.SearchCustomerByCIdBtn.Location = new System.Drawing.Point(203, 363);
            this.SearchCustomerByCIdBtn.Name = "SearchCustomerByCIdBtn";
            this.SearchCustomerByCIdBtn.Size = new System.Drawing.Size(194, 54);
            this.SearchCustomerByCIdBtn.TabIndex = 38;
            this.SearchCustomerByCIdBtn.Text = "Search Customer By CId";
            this.SearchCustomerByCIdBtn.UseVisualStyleBackColor = true;
            this.SearchCustomerByCIdBtn.Click += new System.EventHandler(this.SearchCustomerByCIdBtn_Click);
            // 
            // SuspendAccountBtn
            // 
            this.SuspendAccountBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SuspendAccountBtn.Location = new System.Drawing.Point(403, 363);
            this.SuspendAccountBtn.Name = "SuspendAccountBtn";
            this.SuspendAccountBtn.Size = new System.Drawing.Size(194, 54);
            this.SuspendAccountBtn.TabIndex = 37;
            this.SuspendAccountBtn.Text = "Suspend Account";
            this.SuspendAccountBtn.UseVisualStyleBackColor = true;
            this.SuspendAccountBtn.Click += new System.EventHandler(this.SuspendAccountBtn_Click);
            // 
            // UnSuspendAccountBtn
            // 
            this.UnSuspendAccountBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UnSuspendAccountBtn.Location = new System.Drawing.Point(803, 363);
            this.UnSuspendAccountBtn.Name = "UnSuspendAccountBtn";
            this.UnSuspendAccountBtn.Size = new System.Drawing.Size(194, 54);
            this.UnSuspendAccountBtn.TabIndex = 39;
            this.UnSuspendAccountBtn.Text = "UnSuspend Account";
            this.UnSuspendAccountBtn.UseVisualStyleBackColor = true;
            this.UnSuspendAccountBtn.Click += new System.EventHandler(this.UnSuspendAccountBtn_Click);
            // 
            // UnBlockingAccountBtn
            // 
            this.UnBlockingAccountBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UnBlockingAccountBtn.Location = new System.Drawing.Point(603, 363);
            this.UnBlockingAccountBtn.Name = "UnBlockingAccountBtn";
            this.UnBlockingAccountBtn.Size = new System.Drawing.Size(194, 54);
            this.UnBlockingAccountBtn.TabIndex = 36;
            this.UnBlockingAccountBtn.Text = "UnBlocking Account";
            this.UnBlockingAccountBtn.UseVisualStyleBackColor = true;
            this.UnBlockingAccountBtn.Click += new System.EventHandler(this.UnBlockingAccountBtn_Click);
            // 
            // btnMCI
            // 
            this.btnMCI.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnMCI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMCI.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMCI.Location = new System.Drawing.Point(3, 483);
            this.btnMCI.Name = "btnMCI";
            this.btnMCI.Size = new System.Drawing.Size(194, 63);
            this.btnMCI.TabIndex = 41;
            this.btnMCI.Text = "MCI";
            this.btnMCI.UseVisualStyleBackColor = false;
            this.btnMCI.Click += new System.EventHandler(this.btnMCI_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3, 3, 3, 3);
            this.tabPage2.Size = new System.Drawing.Size(1004, 555);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "CIF Mediators";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1009, 596);
            this.Controls.Add(this.CIFtabControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "ClientInfo";
            this.CIFtabControl.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button CIFBtn;
        private System.Windows.Forms.TabControl CIFtabControl;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button getAccountInfoBtn;
        private System.Windows.Forms.Button getStatementByDateBtn;
        private System.Windows.Forms.Button FullUnBlockingAccountBtn;
        private System.Windows.Forms.Button getSepahReferenceRetrievalNumberBtn;
        private System.Windows.Forms.Button UnBlockingAccountBtn;
        private System.Windows.Forms.Button TransferSatnaReqBtn;
        private System.Windows.Forms.Button SearchRealCustomerResultBtn;
        private System.Windows.Forms.Button InquiryAccountInfoBtn;
        private System.Windows.Forms.Button getShetabCardInfoBtn;
        private System.Windows.Forms.Button ReverseTransactionBtn;
        private System.Windows.Forms.Button SearchCustomerByNumberBtn;
        private System.Windows.Forms.Button AccountOwnerStatusByCIdBtn;
        private System.Windows.Forms.Button IntlAccMoneyGroupXferReqBtn;
        private System.Windows.Forms.Button SearchRealCustomerBtn;
        private System.Windows.Forms.Button TransferPayaReqBtn;
        private System.Windows.Forms.Button SuspendAccountBtn;
        private System.Windows.Forms.Button UnSuspendAccountBtn;
        private System.Windows.Forms.Button GetInterestPaidInfoRequestBtn;
        private System.Windows.Forms.Button WithdrawFreeWayTollsBtn;
        private System.Windows.Forms.Button PartialBlockingAccountBtn;
        private System.Windows.Forms.Button GetCustomerAccountListBtn;
        private System.Windows.Forms.Button GetAccountAvgByDateBtn;
        private System.Windows.Forms.Button fullBlockingAccountBtn;
        private System.Windows.Forms.Button InquiryOtherBankIbanInfoBtn;
        private System.Windows.Forms.Button InquiryPayaSatnaBtn;
        private System.Windows.Forms.Button SearchCustomerByCIdBtn;
        private System.Windows.Forms.Button AccountOwnerStatusByNidBtn;
        private System.Windows.Forms.Button IntlAccMoneyXferReqBtn;
        private System.Windows.Forms.Button InquiryGovIbanInfoBtn;
        private System.Windows.Forms.Button DepositsInquiryByAccountNumberBtn;
        private System.Windows.Forms.Button InstallmentContractBtn;
        private System.Windows.Forms.Button sepahCardToShetabCardTransferBtn;
        private System.Windows.Forms.Button getStateByDateTimeBtn;
        private System.Windows.Forms.Button GetAccountStatusChangeListBtn;
        private System.Windows.Forms.Button getCustomerListOfAccountBtn;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button btnMCI;
        private System.Windows.Forms.Button inquiryAccountTransaction;
        private System.Windows.Forms.Button btnSendSMS;
        private System.Windows.Forms.Button btnverifyShetabCard;
    }
}

