namespace form1.cs
{
    partial class Form1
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
            txtCustomerName = new TextBox();
            txtNUmberOfPeople = new TextBox();
            txtLastMonthWater = new TextBox();
            txtThisMonthWater = new TextBox();
            btnCalculate = new Button();
            cbTypeOfCustomer = new ComboBox();
            lvWaterBill = new ListView();
            txtSearch = new TextBox();
            cboSort = new ComboBox();
            SuspendLayout();
            // 
            // txtCustomerName
            // 
            txtCustomerName.Location = new Point(141, 88);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(200, 39);
            txtCustomerName.TabIndex = 0;
            txtCustomerName.Text = "cd";
            // 
            // txtNUmberOfPeople
            // 
            txtNUmberOfPeople.Location = new Point(141, 321);
            txtNUmberOfPeople.Name = "txtNUmberOfPeople";
            txtNUmberOfPeople.Size = new Size(200, 39);
            txtNUmberOfPeople.TabIndex = 2;
            // 
            // txtLastMonthWater
            // 
            txtLastMonthWater.Location = new Point(141, 420);
            txtLastMonthWater.Name = "txtLastMonthWater";
            txtLastMonthWater.Size = new Size(200, 39);
            txtLastMonthWater.TabIndex = 3;
            // 
            // txtThisMonthWater
            // 
            txtThisMonthWater.Location = new Point(141, 532);
            txtThisMonthWater.Name = "txtThisMonthWater";
            txtThisMonthWater.Size = new Size(200, 39);
            txtThisMonthWater.TabIndex = 4;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(191, 620);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(150, 46);
            btnCalculate.TabIndex = 5;
            btnCalculate.Text = "button1";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // cbTypeOfCustomer
            // 
            cbTypeOfCustomer.FormattingEnabled = true;
            cbTypeOfCustomer.Items.AddRange(new object[] { "Household customer", "Administrative agency, public services", "Production units", "Business services" });
            cbTypeOfCustomer.Location = new Point(141, 213);
            cbTypeOfCustomer.Name = "cbTypeOfCustomer";
            cbTypeOfCustomer.Size = new Size(200, 40);
            cbTypeOfCustomer.TabIndex = 6;
            // 
            // lvWaterBill
            // 
            lvWaterBill.Location = new Point(550, 88);
            lvWaterBill.Name = "lvWaterBill";
            lvWaterBill.Size = new Size(1550, 611);
            lvWaterBill.TabIndex = 7;
            lvWaterBill.UseCompatibleStateImageBehavior = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(550, 12);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(747, 39);
            txtSearch.TabIndex = 8;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cboSort
            // 
            cboSort.FormattingEnabled = true;
            cboSort.Items.AddRange(new object[] { "Total Bill (Small To Large)", "Total Bill (Large To Small)" });
            cboSort.Location = new Point(1398, 11);
            cboSort.Name = "cboSort";
            cboSort.Size = new Size(630, 40);
            cboSort.TabIndex = 9;
            cboSort.SelectedIndexChanged += cboSort_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2232, 888);
            Controls.Add(cboSort);
            Controls.Add(txtSearch);
            Controls.Add(lvWaterBill);
            Controls.Add(cbTypeOfCustomer);
            Controls.Add(btnCalculate);
            Controls.Add(txtThisMonthWater);
            Controls.Add(txtLastMonthWater);
            Controls.Add(txtNUmberOfPeople);
            Controls.Add(txtCustomerName);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCustomerName;
        private TextBox Typeofcustomer;
        private TextBox txtNUmberOfPeople;
        private TextBox txtLastMonthWater;
        private TextBox txtThisMonthWater;
        private Button btnCalculate;
        private ComboBox cbTypeOfCustomer;
        private ListView lvWaterBill;
        private TextBox txtSearch;
        private ComboBox cboSort;
    }
}
