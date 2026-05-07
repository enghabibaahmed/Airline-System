namespace AirlinePhase2
{
    partial class MainMenu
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
            PassengerMenu = new Button();
            CrewMenu = new Button();
            PlanesMenu = new Button();
            FlightMenu = new Button();
            TicketsMenu = new Button();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // PassengerMenu
            // 
            PassengerMenu.Location = new Point(344, 153);
            PassengerMenu.Name = "PassengerMenu";
            PassengerMenu.Size = new Size(197, 58);
            PassengerMenu.TabIndex = 0;
            PassengerMenu.Text = "Passengers Management";
            PassengerMenu.UseVisualStyleBackColor = true;
            PassengerMenu.Click += PassengerMenu_Click;
            // 
            // CrewMenu
            // 
            CrewMenu.Location = new Point(344, 241);
            CrewMenu.Name = "CrewMenu";
            CrewMenu.Size = new Size(197, 58);
            CrewMenu.TabIndex = 1;
            CrewMenu.Text = "Crew Management";
            CrewMenu.UseVisualStyleBackColor = true;
            // 
            // PlanesMenu
            // 
            PlanesMenu.Location = new Point(344, 327);
            PlanesMenu.Name = "PlanesMenu";
            PlanesMenu.Size = new Size(197, 58);
            PlanesMenu.TabIndex = 2;
            PlanesMenu.Text = "Planes Management";
            PlanesMenu.UseVisualStyleBackColor = true;
            PlanesMenu.Click += PlanesMenu_Click;
            // 
            // FlightMenu
            // 
            FlightMenu.Location = new Point(344, 415);
            FlightMenu.Name = "FlightMenu";
            FlightMenu.Size = new Size(197, 58);
            FlightMenu.TabIndex = 3;
            FlightMenu.Text = "Flight Dashboard";
            FlightMenu.UseVisualStyleBackColor = true;
            FlightMenu.Click += FlightMenu_Click;
            // 
            // TicketsMenu
            // 
            TicketsMenu.Location = new Point(344, 497);
            TicketsMenu.Name = "TicketsMenu";
            TicketsMenu.Size = new Size(197, 58);
            TicketsMenu.TabIndex = 4;
            TicketsMenu.Text = "Ticket Booking";
            TicketsMenu.UseVisualStyleBackColor = true;
            TicketsMenu.Click += TicketsMenu_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Plane;
            pictureBox1.Location = new Point(-259, -4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1127, 637);
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Arial", 30F, FontStyle.Bold);
            label1.Location = new Point(253, 51);
            label1.Name = "label1";
            label1.Size = new Size(370, 59);
            label1.TabIndex = 6;
            label1.Text = "Airline System";
            // 
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(868, 618);
            Controls.Add(label1);
            Controls.Add(TicketsMenu);
            Controls.Add(FlightMenu);
            Controls.Add(PlanesMenu);
            Controls.Add(CrewMenu);
            Controls.Add(PassengerMenu);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainMenu";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button PassengerMenu;
        private Button CrewMenu;
        private Button PlanesMenu;
        private Button FlightMenu;
        private Button TicketsMenu;
        private PictureBox pictureBox1;
        private Label label1;
    }
}