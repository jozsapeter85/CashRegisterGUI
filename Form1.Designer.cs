namespace CashRegisterGUI
{
    partial class FrmCashRegister
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lblcount = new Label();
            label3 = new Label();
            lblowed = new Label();
            label5 = new Label();
            lblchange = new Label();
            nudcost = new NumericUpDown();
            tbname = new TextBox();
            tbpayed = new TextBox();
            btnadd = new Button();
            btnpay = new Button();
            btnexit = new Button();
            lsxitems = new ListBox();
            ((System.ComponentModel.ISupportInitialize)nudcost).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(28, 54);
            label1.Name = "label1";
            label1.Size = new Size(89, 23);
            label1.TabIndex = 0;
            label1.Text = "termék neve:";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblcount
            // 
            lblcount.Location = new Point(28, 228);
            lblcount.Name = "lblcount";
            lblcount.Size = new Size(153, 23);
            lblcount.TabIndex = 0;
            lblcount.Text = "tételek száma: 0";
            lblcount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Location = new Point(28, 97);
            label3.Name = "label3";
            label3.Size = new Size(88, 23);
            label3.TabIndex = 0;
            label3.Text = "egységár (ft):";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblowed
            // 
            lblowed.Location = new Point(164, 232);
            lblowed.Name = "lblowed";
            lblowed.Size = new Size(126, 19);
            lblowed.TabIndex = 0;
            lblowed.Text = "összesen: 0 ft";
            lblowed.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.Location = new Point(28, 294);
            label5.Name = "label5";
            label5.Size = new Size(72, 20);
            label5.TabIndex = 0;
            label5.Text = "fizetett (ft):";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblchange
            // 
            lblchange.Location = new Point(28, 336);
            lblchange.Name = "lblchange";
            lblchange.Size = new Size(181, 20);
            lblchange.TabIndex = 0;
            lblchange.Text = "visszajáró: -";
            lblchange.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // nudcost
            // 
            nudcost.Location = new Point(123, 97);
            nudcost.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudcost.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudcost.Name = "nudcost";
            nudcost.Size = new Size(86, 23);
            nudcost.TabIndex = 1;
            nudcost.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // tbname
            // 
            tbname.Location = new Point(123, 55);
            tbname.Name = "tbname";
            tbname.PlaceholderText = "termék neve";
            tbname.Size = new Size(167, 23);
            tbname.TabIndex = 2;
            // 
            // tbpayed
            // 
            tbpayed.Location = new Point(106, 291);
            tbpayed.Name = "tbpayed";
            tbpayed.Size = new Size(103, 23);
            tbpayed.TabIndex = 2;
            // 
            // btnadd
            // 
            btnadd.Location = new Point(215, 97);
            btnadd.Name = "btnadd";
            btnadd.Size = new Size(75, 23);
            btnadd.TabIndex = 3;
            btnadd.Text = "hozzáadás";
            btnadd.UseVisualStyleBackColor = true;
            // 
            // btnpay
            // 
            btnpay.Location = new Point(215, 291);
            btnpay.Name = "btnpay";
            btnpay.Size = new Size(75, 23);
            btnpay.TabIndex = 3;
            btnpay.Text = "fizetés";
            btnpay.UseVisualStyleBackColor = true;
            btnpay.Click += button2_Click;
            // 
            // btnexit
            // 
            btnexit.Location = new Point(215, 387);
            btnexit.Name = "btnexit";
            btnexit.Size = new Size(75, 23);
            btnexit.TabIndex = 3;
            btnexit.Text = "kilépés";
            btnexit.UseVisualStyleBackColor = true;
            btnexit.Click += button2_Click;
            // 
            // lsxitems
            // 
            lsxitems.FormattingEnabled = true;
            lsxitems.Location = new Point(28, 126);
            lsxitems.Name = "lsxitems";
            lsxitems.Size = new Size(262, 94);
            lsxitems.TabIndex = 4;
            // 
            // FrmCashRegister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(418, 422);
            Controls.Add(lsxitems);
            Controls.Add(btnexit);
            Controls.Add(btnpay);
            Controls.Add(btnadd);
            Controls.Add(tbpayed);
            Controls.Add(tbname);
            Controls.Add(nudcost);
            Controls.Add(lblchange);
            Controls.Add(label5);
            Controls.Add(lblowed);
            Controls.Add(label3);
            Controls.Add(lblcount);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmCashRegister";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)nudcost).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblcount;
        private Label label2;
        private Label label3;
        private Label lblowed;
        private Label label4;
        private Label label5;
        private Label lblchange;
        private Label label6;
        private NumericUpDown nudcost;
        private TextBox tbname;
        private TextBox textBox1;
        private TextBox tbpayed;
        private Button btnadd;
        private Button btnpay;
        private Button button1;
        private Button button2;
        private Button btnexit;
        private ListBox lsxitems;
    }
}
