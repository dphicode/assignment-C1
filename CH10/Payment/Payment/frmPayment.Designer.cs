namespace Payment
{
    partial class frmPayment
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
            gbBilling = new GroupBox();
            rbBillCust = new RadioButton();
            rdoCreditCard = new RadioButton();
            gbInfo = new GroupBox();
            btnCancel = new Button();
            btnOK = new Button();
            chkDefault = new CheckBox();
            cboExpirationYear = new ComboBox();
            cboExpirationMonth = new ComboBox();
            lblExprDt = new Label();
            lblCardNum = new Label();
            txtCardNumber = new TextBox();
            lstCreditCardType = new ListBox();
            lblCrdType = new Label();
            gbBilling.SuspendLayout();
            gbInfo.SuspendLayout();
            SuspendLayout();
            // 
            // gbBilling
            // 
            gbBilling.Controls.Add(rbBillCust);
            gbBilling.Controls.Add(rdoCreditCard);
            gbBilling.Location = new Point(12, 12);
            gbBilling.Name = "gbBilling";
            gbBilling.Size = new Size(454, 90);
            gbBilling.TabIndex = 0;
            gbBilling.TabStop = false;
            gbBilling.Text = "Billing";
            // 
            // rbBillCust
            // 
            rbBillCust.AutoSize = true;
            rbBillCust.Location = new Point(312, 37);
            rbBillCust.Name = "rbBillCust";
            rbBillCust.Size = new Size(94, 19);
            rbBillCust.TabIndex = 1;
            rbBillCust.TabStop = true;
            rbBillCust.Text = "Bill customer";
            rbBillCust.UseVisualStyleBackColor = true;
            // 
            // rdoCreditCard
            // 
            rdoCreditCard.AutoSize = true;
            rdoCreditCard.Location = new Point(6, 37);
            rdoCreditCard.Name = "rdoCreditCard";
            rdoCreditCard.Size = new Size(83, 19);
            rdoCreditCard.TabIndex = 0;
            rdoCreditCard.TabStop = true;
            rdoCreditCard.Text = "Credit card";
            rdoCreditCard.UseVisualStyleBackColor = true;
            rdoCreditCard.CheckedChanged += rdoCreditCard_CheckedChanged;
            // 
            // gbInfo
            // 
            gbInfo.Controls.Add(btnCancel);
            gbInfo.Controls.Add(btnOK);
            gbInfo.Controls.Add(chkDefault);
            gbInfo.Controls.Add(cboExpirationYear);
            gbInfo.Controls.Add(cboExpirationMonth);
            gbInfo.Controls.Add(lblExprDt);
            gbInfo.Controls.Add(lblCardNum);
            gbInfo.Controls.Add(txtCardNumber);
            gbInfo.Controls.Add(lstCreditCardType);
            gbInfo.Controls.Add(lblCrdType);
            gbInfo.Location = new Point(12, 119);
            gbInfo.Name = "gbInfo";
            gbInfo.Size = new Size(454, 319);
            gbInfo.TabIndex = 1;
            gbInfo.TabStop = false;
            gbInfo.Text = "Information";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(363, 260);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(219, 260);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 8;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // chkDefault
            // 
            chkDefault.AutoSize = true;
            chkDefault.Location = new Point(6, 260);
            chkDefault.Name = "chkDefault";
            chkDefault.Size = new Size(177, 19);
            chkDefault.TabIndex = 7;
            chkDefault.Text = "Set as default billing method";
            chkDefault.UseVisualStyleBackColor = true;
            // 
            // cboExpirationYear
            // 
            cboExpirationYear.FormattingEnabled = true;
            cboExpirationYear.Location = new Point(370, 217);
            cboExpirationYear.Name = "cboExpirationYear";
            cboExpirationYear.Size = new Size(68, 23);
            cboExpirationYear.TabIndex = 6;
            // 
            // cboExpirationMonth
            // 
            cboExpirationMonth.FormattingEnabled = true;
            cboExpirationMonth.Location = new Point(219, 217);
            cboExpirationMonth.Name = "cboExpirationMonth";
            cboExpirationMonth.Size = new Size(121, 23);
            cboExpirationMonth.TabIndex = 5;
            // 
            // lblExprDt
            // 
            lblExprDt.AutoSize = true;
            lblExprDt.Location = new Point(6, 220);
            lblExprDt.Name = "lblExprDt";
            lblExprDt.Size = new Size(86, 15);
            lblExprDt.TabIndex = 4;
            lblExprDt.Text = "Expiration date";
            // 
            // lblCardNum
            // 
            lblCardNum.AutoSize = true;
            lblCardNum.Location = new Point(6, 155);
            lblCardNum.Name = "lblCardNum";
            lblCardNum.Size = new Size(77, 15);
            lblCardNum.TabIndex = 3;
            lblCardNum.Text = "Card number";
            // 
            // txtCardNumber
            // 
            txtCardNumber.Location = new Point(219, 155);
            txtCardNumber.Name = "txtCardNumber";
            txtCardNumber.Size = new Size(229, 23);
            txtCardNumber.TabIndex = 2;
            // 
            // lstCreditCardType
            // 
            lstCreditCardType.FormattingEnabled = true;
            lstCreditCardType.ItemHeight = 15;
            lstCreditCardType.Location = new Point(219, 35);
            lstCreditCardType.Name = "lstCreditCardType";
            lstCreditCardType.Size = new Size(229, 94);
            lstCreditCardType.TabIndex = 1;
            // 
            // lblCrdType
            // 
            lblCrdType.AutoSize = true;
            lblCrdType.Location = new Point(6, 35);
            lblCrdType.Name = "lblCrdType";
            lblCrdType.Size = new Size(91, 15);
            lblCrdType.TabIndex = 0;
            lblCrdType.Text = "Credit card type";
            // 
            // frmPayment
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(491, 450);
            Controls.Add(gbInfo);
            Controls.Add(gbBilling);
            Name = "frmPayment";
            Text = "frmPayment";
            Load += frmPayment_Load;
            gbBilling.ResumeLayout(false);
            gbBilling.PerformLayout();
            gbInfo.ResumeLayout(false);
            gbInfo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbBilling;
        private RadioButton rbBillCust;
        private RadioButton rdoCreditCard;
        private GroupBox gbInfo;
        private ComboBox cboExpirationYear;
        private ComboBox cboExpirationMonth;
        private Label lblExprDt;
        private Label lblCardNum;
        private TextBox txtCardNumber;
        private ListBox lstCreditCardType;
        private Label lblCrdType;
        private Button btnCancel;
        private Button btnOK;
        private CheckBox chkDefault;
    }
}