namespace AirlinePhase2
{
    partial class FlightManagement
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnMainMenu = new Button();
            dgvFlights = new DataGridView();
            Flight_ID = new DataGridViewTextBoxColumn();
            Departure_Time = new DataGridViewTextBoxColumn();
            Arrival_Time = new DataGridViewTextBoxColumn();
            Origin = new DataGridViewTextBoxColumn();
            Destination = new DataGridViewTextBoxColumn();
            Plane_ID = new DataGridViewTextBoxColumn();
            Flight_Att_Id = new DataGridViewTextBoxColumn();
            Pilot_Id = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            txtSearch = new TextBox();
            cmbStatus = new ComboBox();
            btnUpdate = new Button();
            btnDelete = new Button();
            txtOrigin = new TextBox();
            txtDest = new TextBox();
            dtpDeparture = new DateTimePicker();
            dtpArrival = new DateTimePicker();
            txtModifyPilot = new TextBox();
            txtModifyAttendant = new TextBox();
            txtNewPlane = new TextBox();
            txtNewPilot = new TextBox();
            txtNewAttendant = new TextBox();
            txtNewOrigin = new TextBox();
            txtNewDest = new TextBox();
            dtpNewDeparture = new DateTimePicker();
            dtpNewArrival = new DateTimePicker();
            btnSchedule = new Button();
            pnlSeatMap = new Panel();
            grpModify = new GroupBox();
            grpSchedule = new GroupBox();
            grpSeatDetails = new GroupBox();
            lblPassName = new Label();
            lblPassPassport = new Label();
            lblPassPhone = new Label();
            lblUserName = new Label();
            lblUserEmail = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvFlights).BeginInit();
            grpModify.SuspendLayout();
            grpSchedule.SuspendLayout();
            grpSeatDetails.SuspendLayout();
            SuspendLayout();
            // 
            // btnMainMenu
            // 
            btnMainMenu.Location = new Point(53, 15);
            btnMainMenu.Name = "btnMainMenu";
            btnMainMenu.Size = new Size(100, 30);
            btnMainMenu.TabIndex = 0;
            btnMainMenu.Text = "Main Menu";
            btnMainMenu.UseVisualStyleBackColor = true;
            // 
            // dgvFlights
            // 
            dgvFlights.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFlights.Columns.AddRange(new DataGridViewColumn[] { Flight_ID, Pilot_Id, Flight_Att_Id, Departure_Time, Arrival_Time, Origin, Destination, Plane_ID, Status });
            dgvFlights.Location = new Point(53, 60);
            dgvFlights.Name = "dgvFlights";
            dgvFlights.RowHeadersWidth = 51;
            dgvFlights.Size = new Size(934, 220);
            dgvFlights.TabIndex = 3;
            // 
            // Flight_ID
            // 
            Flight_ID.HeaderText = "Flight ID";
            Flight_ID.MinimumWidth = 6;
            Flight_ID.Name = "Flight_ID";
            Flight_ID.Width = 125;
            // 
            // Pilot_Id
            // 
            Pilot_Id.HeaderText = "Flight ID";
            Pilot_Id.MinimumWidth = 6;
            Pilot_Id.Name = "Flight_ID";
            Pilot_Id.Width = 125;
            // 
            // Flight_Att_Id
            // 
            Flight_Att_Id.HeaderText = "Flight ID";
            Flight_Att_Id.MinimumWidth = 6;
            Flight_Att_Id.Name = "Flight_ID";
            Flight_Att_Id.Width = 125;
            // 
            // Departure_Time
            // 
            Departure_Time.HeaderText = "Departure";
            Departure_Time.MinimumWidth = 6;
            Departure_Time.Name = "Departure_Time";
            Departure_Time.Width = 125;
            // 
            // Arrival_Time
            // 
            Arrival_Time.HeaderText = "Arrival";
            Arrival_Time.MinimumWidth = 6;
            Arrival_Time.Name = "Arrival_Time";
            Arrival_Time.Width = 125;
            // 
            // Origin
            // 
            Origin.HeaderText = "Origin";
            Origin.MinimumWidth = 6;
            Origin.Name = "Origin";
            Origin.Width = 125;
            // 
            // Destination
            // 
            Destination.HeaderText = "Destination";
            Destination.MinimumWidth = 6;
            Destination.Name = "Destination";
            Destination.Width = 125;
            // 
            // Plane_ID
            // 
            Plane_ID.HeaderText = "Plane ID";
            Plane_ID.MinimumWidth = 6;
            Plane_ID.Name = "Plane_ID";
            Plane_ID.Width = 125;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.Width = 125;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(203, 18);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 27);
            txtSearch.TabIndex = 1;
            txtSearch.Text = "Search Flight ID...";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Completed", "In the air", "Scheduled", "Delayed" });
            cmbStatus.Location = new Point(459, 18);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(150, 28);
            cmbStatus.TabIndex = 2;
            cmbStatus.Text = "Filter Status";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(15, 160);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 35);
            btnUpdate.TabIndex = 6;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(130, 160);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 35);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // txtOrigin
            // 
            txtOrigin.Location = new Point(15, 30);
            txtOrigin.Name = "txtOrigin";
            txtOrigin.ReadOnly = true;
            txtOrigin.Size = new Size(150, 27);
            txtOrigin.TabIndex = 0;
            txtOrigin.Text = "Origin (Immutable)";
            // 
            // txtDest
            // 
            txtDest.Location = new Point(180, 30);
            txtDest.Name = "txtDest";
            txtDest.ReadOnly = true;
            txtDest.Size = new Size(150, 27);
            txtDest.TabIndex = 1;
            txtDest.Text = "Dest (Immutable)";
            // 
            // dtpDeparture
            // 
            dtpDeparture.Format = DateTimePickerFormat.Short;
            dtpDeparture.Location = new Point(15, 70);
            dtpDeparture.Name = "dtpDeparture";
            dtpDeparture.Size = new Size(150, 27);
            dtpDeparture.TabIndex = 2;
            // 
            // dtpArrival
            // 
            dtpArrival.Format = DateTimePickerFormat.Short;
            dtpArrival.Location = new Point(180, 70);
            dtpArrival.Name = "dtpArrival";
            dtpArrival.Size = new Size(150, 27);
            dtpArrival.TabIndex = 3;
            // 
            // txtModifyPilot
            // 
            txtModifyPilot.Location = new Point(15, 110);
            txtModifyPilot.Name = "txtModifyPilot";
            txtModifyPilot.Size = new Size(150, 27);
            txtModifyPilot.TabIndex = 4;
            txtModifyPilot.Text = "New Pilot ID";
            // 
            // txtModifyAttendant
            // 
            txtModifyAttendant.Location = new Point(180, 110);
            txtModifyAttendant.Name = "txtModifyAttendant";
            txtModifyAttendant.Size = new Size(150, 27);
            txtModifyAttendant.TabIndex = 5;
            txtModifyAttendant.Text = "New Attendant ID";
            // 
            // txtNewPlane
            // 
            txtNewPlane.Location = new Point(15, 30);
            txtNewPlane.Name = "txtNewPlane";
            txtNewPlane.Size = new Size(150, 27);
            txtNewPlane.TabIndex = 0;
            txtNewPlane.Text = "Plane ID";
            // 
            // txtNewPilot
            // 
            txtNewPilot.Location = new Point(180, 30);
            txtNewPilot.Name = "txtNewPilot";
            txtNewPilot.Size = new Size(150, 27);
            txtNewPilot.TabIndex = 1;
            txtNewPilot.Text = "Pilot ID";
            // 
            // txtNewAttendant
            // 
            txtNewAttendant.Location = new Point(15, 70);
            txtNewAttendant.Name = "txtNewAttendant";
            txtNewAttendant.Size = new Size(150, 27);
            txtNewAttendant.TabIndex = 2;
            txtNewAttendant.Text = "Attendant ID";
            // 
            // txtNewOrigin
            // 
            txtNewOrigin.Location = new Point(15, 110);
            txtNewOrigin.Name = "txtNewOrigin";
            txtNewOrigin.Size = new Size(150, 27);
            txtNewOrigin.TabIndex = 3;
            txtNewOrigin.Text = "Origin";
            // 
            // txtNewDest
            // 
            txtNewDest.Location = new Point(180, 110);
            txtNewDest.Name = "txtNewDest";
            txtNewDest.Size = new Size(150, 27);
            txtNewDest.TabIndex = 4;
            txtNewDest.Text = "Destination";
            // 
            // dtpNewDeparture
            // 
            dtpNewDeparture.Format = DateTimePickerFormat.Short;
            dtpNewDeparture.Location = new Point(15, 150);
            dtpNewDeparture.Name = "dtpNewDeparture";
            dtpNewDeparture.Size = new Size(150, 27);
            dtpNewDeparture.TabIndex = 5;
            // 
            // dtpNewArrival
            // 
            dtpNewArrival.Format = DateTimePickerFormat.Short;
            dtpNewArrival.Location = new Point(180, 150);
            dtpNewArrival.Name = "dtpNewArrival";
            dtpNewArrival.Size = new Size(150, 27);
            dtpNewArrival.TabIndex = 6;
            // 
            // btnSchedule
            // 
            btnSchedule.Location = new Point(15, 200);
            btnSchedule.Name = "btnSchedule";
            btnSchedule.Size = new Size(150, 35);
            btnSchedule.TabIndex = 7;
            btnSchedule.Text = "Schedule Flight";
            btnSchedule.UseVisualStyleBackColor = true;
            // 
            // pnlSeatMap
            // 
            pnlSeatMap.BackColor = Color.White;
            pnlSeatMap.BorderStyle = BorderStyle.FixedSingle;
            pnlSeatMap.Location = new Point(1003, 60);
            pnlSeatMap.Name = "pnlSeatMap";
            pnlSeatMap.Size = new Size(280, 250);
            pnlSeatMap.TabIndex = 6;
            // 
            // grpModify
            // 
            grpModify.Controls.Add(txtOrigin);
            grpModify.Controls.Add(txtDest);
            grpModify.Controls.Add(dtpDeparture);
            grpModify.Controls.Add(dtpArrival);
            grpModify.Controls.Add(txtModifyPilot);
            grpModify.Controls.Add(txtModifyAttendant);
            grpModify.Controls.Add(btnUpdate);
            grpModify.Controls.Add(btnDelete);
            grpModify.Location = new Point(100, 298);
            grpModify.Name = "grpModify";
            grpModify.Size = new Size(350, 260);
            grpModify.TabIndex = 4;
            grpModify.TabStop = false;
            grpModify.Text = "Modify Flight";
            // 
            // grpSchedule
            // 
            grpSchedule.Controls.Add(txtNewPlane);
            grpSchedule.Controls.Add(txtNewPilot);
            grpSchedule.Controls.Add(txtNewAttendant);
            grpSchedule.Controls.Add(txtNewOrigin);
            grpSchedule.Controls.Add(txtNewDest);
            grpSchedule.Controls.Add(dtpNewDeparture);
            grpSchedule.Controls.Add(dtpNewArrival);
            grpSchedule.Controls.Add(btnSchedule);
            grpSchedule.Location = new Point(596, 298);
            grpSchedule.Name = "grpSchedule";
            grpSchedule.Size = new Size(350, 260);
            grpSchedule.TabIndex = 5;
            grpSchedule.TabStop = false;
            grpSchedule.Text = "Schedule New Flight";
            // 
            // grpSeatDetails
            // 
            grpSeatDetails.Controls.Add(lblPassName);
            grpSeatDetails.Controls.Add(lblPassPassport);
            grpSeatDetails.Controls.Add(lblPassPhone);
            grpSeatDetails.Controls.Add(lblUserName);
            grpSeatDetails.Controls.Add(lblUserEmail);
            grpSeatDetails.Location = new Point(1003, 328);
            grpSeatDetails.Name = "grpSeatDetails";
            grpSeatDetails.Size = new Size(280, 230);
            grpSeatDetails.TabIndex = 7;
            grpSeatDetails.TabStop = false;
            grpSeatDetails.Text = "Seat Occupant Details";
            // 
            // lblPassName
            // 
            lblPassName.AutoSize = true;
            lblPassName.Location = new Point(10, 30);
            lblPassName.Name = "lblPassName";
            lblPassName.Size = new Size(131, 20);
            lblPassName.TabIndex = 0;
            lblPassName.Text = "Passenger Name: -";
            // 
            // lblPassPassport
            // 
            lblPassPassport.AutoSize = true;
            lblPassPassport.Location = new Point(10, 60);
            lblPassPassport.Name = "lblPassPassport";
            lblPassPassport.Size = new Size(101, 20);
            lblPassPassport.TabIndex = 1;
            lblPassPassport.Text = "Passport No: -";
            // 
            // lblPassPhone
            // 
            lblPassPhone.AutoSize = true;
            lblPassPhone.Location = new Point(10, 90);
            lblPassPhone.Name = "lblPassPhone";
            lblPassPhone.Size = new Size(63, 20);
            lblPassPhone.TabIndex = 2;
            lblPassPhone.Text = "Phone: -";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(10, 130);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(136, 20);
            lblUserName.TabIndex = 3;
            lblUserName.Text = "Booked By (User): -";
            // 
            // lblUserEmail
            // 
            lblUserEmail.AutoSize = true;
            lblUserEmail.Location = new Point(10, 160);
            lblUserEmail.Name = "lblUserEmail";
            lblUserEmail.Size = new Size(92, 20);
            lblUserEmail.TabIndex = 4;
            lblUserEmail.Text = "User Email: -";
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1308, 570);
            Controls.Add(grpSeatDetails);
            Controls.Add(pnlSeatMap);
            Controls.Add(grpSchedule);
            Controls.Add(grpModify);
            Controls.Add(dgvFlights);
            Controls.Add(cmbStatus);
            Controls.Add(txtSearch);
            Controls.Add(btnMainMenu);
            Name = "Form5";
            Text = "Flight Dashboard";
            Load += Form5_Load_1;
            ((System.ComponentModel.ISupportInitialize)dgvFlights).EndInit();
            grpModify.ResumeLayout(false);
            grpModify.PerformLayout();
            grpSchedule.ResumeLayout(false);
            grpSchedule.PerformLayout();
            grpSeatDetails.ResumeLayout(false);
            grpSeatDetails.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnMainMenu;
        private System.Windows.Forms.DataGridView dgvFlights;
        private System.Windows.Forms.DataGridViewTextBoxColumn Flight_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Departure_Time;
        private System.Windows.Forms.DataGridViewTextBoxColumn Arrival_Time;
        private System.Windows.Forms.DataGridViewTextBoxColumn Origin;
        private System.Windows.Forms.DataGridViewTextBoxColumn Destination;
        private System.Windows.Forms.DataGridViewTextBoxColumn Plane_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Pilot_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Flight_Att_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.GroupBox grpModify;
        private System.Windows.Forms.TextBox txtOrigin;
        private System.Windows.Forms.TextBox txtDest;
        private System.Windows.Forms.DateTimePicker dtpDeparture;
        private System.Windows.Forms.DateTimePicker dtpArrival;
        private System.Windows.Forms.TextBox txtModifyPilot;
        private System.Windows.Forms.TextBox txtModifyAttendant;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.GroupBox grpSchedule;
        private System.Windows.Forms.TextBox txtNewPlane;
        private System.Windows.Forms.TextBox txtNewPilot;
        private System.Windows.Forms.TextBox txtNewAttendant;
        private System.Windows.Forms.TextBox txtNewOrigin;
        private System.Windows.Forms.TextBox txtNewDest;
        private System.Windows.Forms.DateTimePicker dtpNewDeparture;
        private System.Windows.Forms.DateTimePicker dtpNewArrival;
        private System.Windows.Forms.Button btnSchedule;
        private System.Windows.Forms.Panel pnlSeatMap;
        private System.Windows.Forms.GroupBox grpSeatDetails;
        private System.Windows.Forms.Label lblPassName;
        private System.Windows.Forms.Label lblPassPassport;
        private System.Windows.Forms.Label lblPassPhone;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.Label lblUserEmail;
    }
}