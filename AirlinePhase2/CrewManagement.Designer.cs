namespace AirlinePhase2
{
    partial class CrewManagement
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
            groupBox1 = new GroupBox();
            dgvPilotRoster = new DataGridView();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnCancelPilotShift = new Button();
            btnPilotDelete = new Button();
            btnPilotUpdate = new Button();
            btnPilotSearch = new Button();
            btnPilotAdd = new Button();
            txtPilotEmail = new TextBox();
            txtPilotName = new TextBox();
            txtPilotId = new TextBox();
            groupBox2 = new GroupBox();
            dgvAttRoster = new DataGridView();
            label4 = new Label();
            button6 = new Button();
            label5 = new Label();
            button7 = new Button();
            label6 = new Label();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            txtAttEmail = new TextBox();
            txtAttName = new TextBox();
            txtAttId = new TextBox();
            btnMainMenu = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPilotRoster).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttRoster).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgvPilotRoster);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnCancelPilotShift);
            groupBox1.Controls.Add(btnPilotDelete);
            groupBox1.Controls.Add(btnPilotUpdate);
            groupBox1.Controls.Add(btnPilotSearch);
            groupBox1.Controls.Add(btnPilotAdd);
            groupBox1.Controls.Add(txtPilotEmail);
            groupBox1.Controls.Add(txtPilotName);
            groupBox1.Controls.Add(txtPilotId);
            groupBox1.Location = new Point(12, 69);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(513, 437);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Pilot Management";
            // 
            // dgvPilotRoster
            // 
            dgvPilotRoster.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPilotRoster.Location = new Point(6, 232);
            dgvPilotRoster.Name = "dgvPilotRoster";
            dgvPilotRoster.RowHeadersWidth = 51;
            dgvPilotRoster.Size = new Size(501, 188);
            dgvPilotRoster.TabIndex = 2;
            dgvPilotRoster.AllowUserToAddRows = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 162);
            label3.Name = "label3";
            label3.Size = new Size(46, 20);
            label3.TabIndex = 36;
            label3.Text = "Email";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 96);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 35;
            label2.Text = "Name";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 34);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 34;
            label1.Text = "Pilot ID";
            label1.Click += label1_Click;
            // 
            // btnCancelPilotShift
            // 
            btnCancelPilotShift.Location = new Point(188, 197);
            btnCancelPilotShift.Name = "btnCancelPilotShift";
            btnCancelPilotShift.Size = new Size(94, 29);
            btnCancelPilotShift.TabIndex = 33;
            btnCancelPilotShift.Text = "cancel/shift";
            btnCancelPilotShift.UseVisualStyleBackColor = true;
            btnCancelPilotShift.Click += btnCancelPilotShift_Click;
            // 
            // btnPilotDelete
            // 
            btnPilotDelete.Location = new Point(188, 162);
            btnPilotDelete.Name = "btnPilotDelete";
            btnPilotDelete.Size = new Size(94, 29);
            btnPilotDelete.TabIndex = 32;
            btnPilotDelete.Text = "delete";
            btnPilotDelete.UseVisualStyleBackColor = true;
            btnPilotDelete.Click += btnPilotDelete_Click;
            // 
            // btnPilotUpdate
            // 
            btnPilotUpdate.Location = new Point(188, 127);
            btnPilotUpdate.Name = "btnPilotUpdate";
            btnPilotUpdate.Size = new Size(94, 29);
            btnPilotUpdate.TabIndex = 31;
            btnPilotUpdate.Text = "update";
            btnPilotUpdate.UseVisualStyleBackColor = true;
            btnPilotUpdate.Click += btnPilotUpdate_Click;
            // 
            // btnPilotSearch
            // 
            btnPilotSearch.Location = new Point(188, 92);
            btnPilotSearch.Name = "btnPilotSearch";
            btnPilotSearch.Size = new Size(94, 29);
            btnPilotSearch.TabIndex = 30;
            btnPilotSearch.Text = "search";
            btnPilotSearch.UseVisualStyleBackColor = true;
            btnPilotSearch.Click += btnPilotSearch_Click;
            // 
            // btnPilotAdd
            // 
            btnPilotAdd.Location = new Point(188, 57);
            btnPilotAdd.Name = "btnPilotAdd";
            btnPilotAdd.Size = new Size(94, 29);
            btnPilotAdd.TabIndex = 29;
            btnPilotAdd.Text = "add";
            btnPilotAdd.UseVisualStyleBackColor = true;
            btnPilotAdd.Click += btnPilotAdd_Click;
            // 
            // txtPilotEmail
            // 
            txtPilotEmail.Location = new Point(6, 188);
            txtPilotEmail.Name = "txtPilotEmail";
            txtPilotEmail.Size = new Size(125, 27);
            txtPilotEmail.TabIndex = 28;
            txtPilotEmail.TextChanged += textBox3_TextChanged;
            // 
            // txtPilotName
            // 
            txtPilotName.Location = new Point(6, 127);
            txtPilotName.Name = "txtPilotName";
            txtPilotName.Size = new Size(125, 27);
            txtPilotName.TabIndex = 27;
            // 
            // txtPilotId
            // 
            txtPilotId.Location = new Point(6, 60);
            txtPilotId.Name = "txtPilotId";
            txtPilotId.Size = new Size(125, 27);
            txtPilotId.TabIndex = 26;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dgvAttRoster);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(button6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(button7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(button8);
            groupBox2.Controls.Add(button9);
            groupBox2.Controls.Add(button10);
            groupBox2.Controls.Add(txtAttEmail);
            groupBox2.Controls.Add(txtAttName);
            groupBox2.Controls.Add(txtAttId);
            groupBox2.Location = new Point(555, 69);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(513, 437);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Flight Attendant Management";
            // 
            // dgvAttRoster
            // 
            dgvAttRoster.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAttRoster.Location = new Point(0, 232);
            dgvAttRoster.Name = "dgvAttRoster";
            dgvAttRoster.RowHeadersWidth = 51;
            dgvAttRoster.Size = new Size(501, 188);
            dgvAttRoster.TabIndex = 40;
            dgvAttRoster.AllowUserToAddRows = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(4, 165);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 39;
            label4.Text = "Email";
            label4.Click += label4_Click;
            // 
            // button6
            // 
            button6.Location = new Point(188, 197);
            button6.Name = "button6";
            button6.Size = new Size(94, 29);
            button6.TabIndex = 33;
            button6.Text = "cancel/shift";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 99);
            label5.Name = "label5";
            label5.Size = new Size(49, 20);
            label5.TabIndex = 38;
            label5.Text = "Name";
            label5.Click += label5_Click;
            // 
            // button7
            // 
            button7.Location = new Point(188, 162);
            button7.Name = "button7";
            button7.Size = new Size(94, 29);
            button7.TabIndex = 32;
            button7.Text = "delete";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 37);
            label6.Name = "label6";
            label6.Size = new Size(94, 20);
            label6.TabIndex = 37;
            label6.Text = "Attendant ID";
            label6.Click += label6_Click;
            // 
            // button8
            // 
            button8.Location = new Point(188, 127);
            button8.Name = "button8";
            button8.Size = new Size(94, 29);
            button8.TabIndex = 31;
            button8.Text = "update";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button9
            // 
            button9.Location = new Point(188, 92);
            button9.Name = "button9";
            button9.Size = new Size(94, 29);
            button9.TabIndex = 30;
            button9.Text = "search";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // button10
            // 
            button10.Location = new Point(188, 57);
            button10.Name = "button10";
            button10.Size = new Size(94, 29);
            button10.TabIndex = 29;
            button10.Text = "add";
            button10.UseVisualStyleBackColor = true;
            button10.Click += button10_Click;
            // 
            // txtAttEmail
            // 
            txtAttEmail.Location = new Point(6, 188);
            txtAttEmail.Name = "txtAttEmail";
            txtAttEmail.Size = new Size(125, 27);
            txtAttEmail.TabIndex = 28;
            // 
            // txtAttName
            // 
            txtAttName.Location = new Point(6, 127);
            txtAttName.Name = "txtAttName";
            txtAttName.Size = new Size(125, 27);
            txtAttName.TabIndex = 27;
            // 
            // txtAttId
            // 
            txtAttId.Location = new Point(6, 60);
            txtAttId.Name = "txtAttId";
            txtAttId.Size = new Size(125, 27);
            txtAttId.TabIndex = 26;
            // 
            // btnMainMenu
            // 
            btnMainMenu.Location = new Point(955, 25);
            btnMainMenu.Name = "btnMainMenu";
            btnMainMenu.Size = new Size(113, 38);
            btnMainMenu.TabIndex = 2;
            btnMainMenu.Text = "MainMenu";
            btnMainMenu.UseVisualStyleBackColor = true;
            btnMainMenu.Click += btnMainMenu_Click;
            // 
            // CrewManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1083, 517);
            Controls.Add(btnMainMenu);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "CrewManagement";
            Text = "Form1";
            Load += CrewManagement_Load_1;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPilotRoster).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAttRoster).EndInit();
            ResumeLayout(false);
        }

        private void label2_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        // 1. Declare the controls
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCancelPilotShift;
        private System.Windows.Forms.Button btnPilotDelete;
        private System.Windows.Forms.Button btnPilotUpdate;
        private System.Windows.Forms.Button btnPilotSearch;
        private System.Windows.Forms.Button btnPilotAdd;
        private System.Windows.Forms.TextBox txtPilotEmail;
        private System.Windows.Forms.TextBox txtPilotName;
        private System.Windows.Forms.TextBox txtPilotId;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.TextBox txtAttEmail;
        private System.Windows.Forms.TextBox txtAttName;
        private System.Windows.Forms.TextBox txtAttId;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;

        // 2. Add the missing methods so the Designer stops crashing
        //private void label3_Click(object sender, EventArgs e) { }
        //private void label4_Click(object sender, EventArgs e) { }
        //private void label5_Click(object sender, EventArgs e) { }
        //private void label6_Click(object sender, EventArgs e) { }
        private void CrewManagement_Load_1(object sender, EventArgs e) { }

        private DataGridView dgvPilotRoster;
        private DataGridView dgvAttRoster;
        private Button btnMainMenu;
    }
}