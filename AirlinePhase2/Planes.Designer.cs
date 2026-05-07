namespace AirlinePhase2
{
    partial class Planes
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
            lstPlanes = new ListBox();
            txtPlaneId = new TextBox();
            txtPlaneModel = new TextBox();
            numCapacity = new NumericUpDown();
            btnDeletePlane = new Button();
            btnAddPlane = new Button();
            panelSeats = new Panel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)numCapacity).BeginInit();
            SuspendLayout();
            // 
            // lstPlanes
            // 
            lstPlanes.FormattingEnabled = true;
            lstPlanes.Location = new Point(12, 55);
            lstPlanes.Name = "lstPlanes";
            lstPlanes.Size = new Size(296, 244);
            lstPlanes.TabIndex = 0;
            lstPlanes.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // txtPlaneId
            // 
            txtPlaneId.Location = new Point(147, 380);
            txtPlaneId.Name = "txtPlaneId";
            txtPlaneId.Size = new Size(130, 27);
            txtPlaneId.TabIndex = 1;
            txtPlaneId.TextChanged += textBox1_TextChanged;
            // 
            // txtPlaneModel
            // 
            txtPlaneModel.Location = new Point(147, 439);
            txtPlaneModel.Name = "txtPlaneModel";
            txtPlaneModel.Size = new Size(130, 27);
            txtPlaneModel.TabIndex = 2;
            // 
            // numCapacity
            // 
            numCapacity.Increment = new decimal(new int[] { 4, 0, 0, 0 });
            numCapacity.Location = new Point(147, 499);
            numCapacity.Maximum = new decimal(new int[] { 400, 0, 0, 0 });
            numCapacity.Minimum = new decimal(new int[] { 4, 0, 0, 0 });
            numCapacity.Name = "numCapacity";
            numCapacity.Size = new Size(130, 27);
            numCapacity.TabIndex = 3;
            numCapacity.Value = new decimal(new int[] { 8, 0, 0, 0 });
            numCapacity.ValueChanged += numCapacity_ValueChanged;
            // 
            // btnDeletePlane
            // 
            btnDeletePlane.Location = new Point(105, 327);
            btnDeletePlane.Name = "btnDeletePlane";
            btnDeletePlane.Size = new Size(94, 29);
            btnDeletePlane.TabIndex = 4;
            btnDeletePlane.Text = "Delete";
            btnDeletePlane.UseVisualStyleBackColor = true;
            btnDeletePlane.Click += btnDeletePlane_Click;
            // 
            // btnAddPlane
            // 
            btnAddPlane.Location = new Point(147, 559);
            btnAddPlane.Name = "btnAddPlane";
            btnAddPlane.Size = new Size(130, 29);
            btnAddPlane.TabIndex = 5;
            btnAddPlane.Text = "Add";
            btnAddPlane.UseVisualStyleBackColor = true;
            btnAddPlane.Click += button2_Click;
            // 
            // panelSeats
            // 
            panelSeats.AutoScroll = true;
            panelSeats.BackColor = Color.WhiteSmoke;
            panelSeats.Location = new Point(391, 72);
            panelSeats.Name = "panelSeats";
            panelSeats.Size = new Size(554, 525);
            panelSeats.TabIndex = 6;
            panelSeats.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(269, 30);
            label1.TabIndex = 7;
            label1.Text = "Planes mangament system";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.Location = new Point(643, 27);
            label2.Name = "label2";
            label2.Size = new Size(64, 30);
            label2.TabIndex = 8;
            label2.Text = "Seats";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(42, 383);
            label3.Name = "label3";
            label3.Size = new Size(64, 20);
            label3.TabIndex = 9;
            label3.Text = "Plane ID";
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(42, 439);
            label4.Name = "label4";
            label4.Size = new Size(92, 20);
            label4.TabIndex = 10;
            label4.Text = "Plane Model";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(42, 501);
            label5.Name = "label5";
            label5.Size = new Size(66, 20);
            label5.TabIndex = 11;
            label5.Text = "Capacity";
            // 
            // button1
            // 
            button1.Location = new Point(851, 13);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 12;
            button1.Text = "Back";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Planes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(985, 631);
            Controls.Add(button1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panelSeats);
            Controls.Add(btnAddPlane);
            Controls.Add(btnDeletePlane);
            Controls.Add(numCapacity);
            Controls.Add(txtPlaneModel);
            Controls.Add(txtPlaneId);
            Controls.Add(lstPlanes);
            Name = "Planes";
            Text = "Planes";
            Load += Planes_Load;
            ((System.ComponentModel.ISupportInitialize)numCapacity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstPlanes;
        private TextBox txtPlaneId;
        private TextBox txtPlaneModel;
        private NumericUpDown numCapacity;
        private Button btnDeletePlane;
        private Button btnAddPlane;
        private Panel panelSeats;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button button1;
    }
}