namespace AirlinePhase2
{
    partial class PassengerManagement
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
            btnAddPassenger = new Button();
            btnDeletePassenger = new Button();
            txtNationalId = new TextBox();
            txtPassport = new TextBox();
            txtNationality = new TextBox();
            txtGender = new TextBox();
            txtPhone = new TextBox();
            txtName = new TextBox();
            txtEmail = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            btnSearch = new Button();
            btnUpdate = new Button();
            dgvFlightHistory = new DataGridView();
            btnCancelFlight = new Button();
            btnMainMenu = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFlightHistory).BeginInit();
            SuspendLayout();
            // 
            // btnAddPassenger
            // 
            btnAddPassenger.Location = new Point(324, 256);
            btnAddPassenger.Margin = new Padding(2);
            btnAddPassenger.Name = "btnAddPassenger";
            btnAddPassenger.Size = new Size(192, 41);
            btnAddPassenger.TabIndex = 0;
            btnAddPassenger.Text = "Add Passenger";
            btnAddPassenger.UseVisualStyleBackColor = true;
            btnAddPassenger.Click += btnAddPassenger_Click;
            // 
            // btnDeletePassenger
            // 
            btnDeletePassenger.Location = new Point(81, 321);
            btnDeletePassenger.Margin = new Padding(2);
            btnDeletePassenger.Name = "btnDeletePassenger";
            btnDeletePassenger.Size = new Size(191, 41);
            btnDeletePassenger.TabIndex = 1;
            btnDeletePassenger.Text = "Delete Passenger";
            btnDeletePassenger.UseVisualStyleBackColor = true;
            btnDeletePassenger.Click += btnDeletePassenger_Click;
            // 
            // txtNationalId
            // 
            txtNationalId.Location = new Point(113, 36);
            txtNationalId.Margin = new Padding(2);
            txtNationalId.Name = "txtNationalId";
            txtNationalId.Size = new Size(121, 27);
            txtNationalId.TabIndex = 2;
            // 
            // txtPassport
            // 
            txtPassport.Location = new Point(113, 122);
            txtPassport.Margin = new Padding(2);
            txtPassport.Name = "txtPassport";
            txtPassport.Size = new Size(121, 27);
            txtPassport.TabIndex = 2;
            // 
            // txtNationality
            // 
            txtNationality.Location = new Point(113, 197);
            txtNationality.Margin = new Padding(2);
            txtNationality.Name = "txtNationality";
            txtNationality.Size = new Size(121, 27);
            txtNationality.TabIndex = 2;
            // 
            // txtGender
            // 
            txtGender.Location = new Point(113, 270);
            txtGender.Margin = new Padding(2);
            txtGender.Name = "txtGender";
            txtGender.Size = new Size(121, 27);
            txtGender.TabIndex = 2;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(324, 197);
            txtPhone.Margin = new Padding(2);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(121, 27);
            txtPhone.TabIndex = 2;
            // 
            // txtName
            // 
            txtName.Location = new Point(324, 36);
            txtName.Margin = new Padding(2);
            txtName.Name = "txtName";
            txtName.Size = new Size(121, 27);
            txtName.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(324, 131);
            txtEmail.Margin = new Padding(2);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(121, 27);
            txtEmail.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(131, 14);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 3;
            label1.Text = "National ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(128, 100);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(88, 20);
            label2.TabIndex = 3;
            label2.Text = "Passport No";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(134, 175);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(82, 20);
            label3.TabIndex = 3;
            label3.Text = "Nationality";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(144, 248);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(57, 20);
            label4.TabIndex = 3;
            label4.Text = "Gender";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(362, 9);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 3;
            label5.Text = "Name";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(364, 109);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(46, 20);
            label6.TabIndex = 3;
            label6.Text = "Email";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(364, 174);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(50, 20);
            label7.TabIndex = 3;
            label7.Text = "Phone";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(10, 36);
            btnSearch.Margin = new Padding(2);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(90, 27);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(324, 321);
            btnUpdate.Margin = new Padding(2);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(192, 41);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // dgvFlightHistory
            // 
            dgvFlightHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFlightHistory.Location = new Point(566, 9);
            dgvFlightHistory.Margin = new Padding(2);
            dgvFlightHistory.Name = "dgvFlightHistory";
            dgvFlightHistory.RowHeadersWidth = 62;
            dgvFlightHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFlightHistory.Size = new Size(702, 234);
            dgvFlightHistory.TabIndex = 6;
            dgvFlightHistory.AllowUserToAddRows = false;
            // 
            // btnCancelFlight
            // 
            btnCancelFlight.Location = new Point(813, 256);
            btnCancelFlight.Margin = new Padding(2);
            btnCancelFlight.Name = "btnCancelFlight";
            btnCancelFlight.Size = new Size(215, 27);
            btnCancelFlight.TabIndex = 7;
            btnCancelFlight.Text = "Cancel Selected Flight";
            btnCancelFlight.UseVisualStyleBackColor = true;
            btnCancelFlight.Click += btnCancelFlight_Click;
            // 
            // btnMainMenu
            // 
            btnMainMenu.Location = new Point(1076, 393);
            btnMainMenu.Margin = new Padding(2);
            btnMainMenu.Name = "btnMainMenu";
            btnMainMenu.Size = new Size(192, 41);
            btnMainMenu.TabIndex = 8;
            btnMainMenu.Text = "Main Menu";
            btnMainMenu.UseVisualStyleBackColor = true;
            btnMainMenu.Click += btnMainMenu_Click;
            // 
            // PassengerManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1279, 445);
            Controls.Add(btnMainMenu);
            Controls.Add(btnCancelFlight);
            Controls.Add(dgvFlightHistory);
            Controls.Add(btnUpdate);
            Controls.Add(btnSearch);
            Controls.Add(label4);
            Controls.Add(label7);
            Controls.Add(label3);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(label5);
            Controls.Add(label1);
            Controls.Add(txtEmail);
            Controls.Add(txtName);
            Controls.Add(txtPhone);
            Controls.Add(txtGender);
            Controls.Add(txtNationality);
            Controls.Add(txtPassport);
            Controls.Add(txtNationalId);
            Controls.Add(btnDeletePassenger);
            Controls.Add(btnAddPassenger);
            Margin = new Padding(2);
            Name = "PassengerManagement";
            Text = "PassengerManagement";
            ((System.ComponentModel.ISupportInitialize)dgvFlightHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAddPassenger;
        private Button btnDeletePassenger;
        private TextBox txtNationalId;
        private TextBox txtPassport;
        private TextBox txtNationality;
        private TextBox txtGender;
        private TextBox txtPhone;
        private TextBox txtName;
        private TextBox txtEmail;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button btnSearch;
        private Button btnUpdate;
        private DataGridView dgvFlightHistory;
        private Button btnCancelFlight;
        private Button btnMainMenu;
    }
}
