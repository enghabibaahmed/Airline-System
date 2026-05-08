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
            btnMainMenu = new System.Windows.Forms.Button();
            dgvFlights = new System.Windows.Forms.DataGridView();
            Flight_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Pilot_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Flight_Att_Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Departure_Time = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Arrival_Time = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Origin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Destination = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Plane_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            Base_Price = new System.Windows.Forms.DataGridViewTextBoxColumn();
            txtSearch = new System.Windows.Forms.TextBox();
            cmbStatus = new System.Windows.Forms.ComboBox();
            grpModify = new System.Windows.Forms.GroupBox();
            txtOrigin = new System.Windows.Forms.TextBox();
            txtDest = new System.Windows.Forms.TextBox();
            dtpDeparture = new System.Windows.Forms.DateTimePicker();
            dtpArrival = new System.Windows.Forms.DateTimePicker();
            txtModifyPilot = new System.Windows.Forms.TextBox();
            txtModifyAttendant = new System.Windows.Forms.TextBox();
            cmbModifyStatus = new System.Windows.Forms.ComboBox();
            txtModifyBasePrice = new System.Windows.Forms.TextBox();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            grpSchedule = new System.Windows.Forms.GroupBox();
            txtNewPlane = new System.Windows.Forms.TextBox();
            txtNewPilot = new System.Windows.Forms.TextBox();
            txtNewAttendant = new System.Windows.Forms.TextBox();
            txtNewBasePrice = new System.Windows.Forms.TextBox();
            txtNewOrigin = new System.Windows.Forms.TextBox();
            txtNewDest = new System.Windows.Forms.TextBox();
            dtpNewDeparture = new System.Windows.Forms.DateTimePicker();
            dtpNewArrival = new System.Windows.Forms.DateTimePicker();
            btnSchedule = new System.Windows.Forms.Button();
            pnlSeatMap = new System.Windows.Forms.Panel();
            grpSeatDetails = new System.Windows.Forms.GroupBox();
            lblPassName = new System.Windows.Forms.Label();
            lblPassPassport = new System.Windows.Forms.Label();
            lblPassPhone = new System.Windows.Forms.Label();
            lblUserName = new System.Windows.Forms.Label();
            lblUserEmail = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(dgvFlights)).BeginInit();
            grpModify.SuspendLayout();
            grpSchedule.SuspendLayout();
            grpSeatDetails.SuspendLayout();
            SuspendLayout();
            // 
            // btnMainMenu
            // 
            btnMainMenu.Location = new System.Drawing.Point(53, 15);
            btnMainMenu.Name = "btnMainMenu";
            btnMainMenu.Size = new System.Drawing.Size(100, 30);
            btnMainMenu.TabIndex = 0;
            btnMainMenu.Text = "Main Menu";
            btnMainMenu.UseVisualStyleBackColor = true;
            // 
            // dgvFlights
            // 
            dgvFlights.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFlights.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            Flight_ID,
            Pilot_Id,
            Flight_Att_Id,
            Departure_Time,
            Arrival_Time,
            Origin,
            Destination,
            Plane_ID,
            Status,
            Base_Price});
            dgvFlights.Location = new System.Drawing.Point(53, 60);
            dgvFlights.Name = "dgvFlights";
            dgvFlights.RowHeadersWidth = 51;
            dgvFlights.Size = new System.Drawing.Size(934, 220);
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
            Pilot_Id.HeaderText = "Pilot ID";
            Pilot_Id.MinimumWidth = 6;
            Pilot_Id.Name = "Pilot_Id";
            Pilot_Id.Width = 125;
            // 
            // Flight_Att_Id
            // 
            Flight_Att_Id.HeaderText = "Flight Att ID";
            Flight_Att_Id.MinimumWidth = 6;
            Flight_Att_Id.Name = "Flight_Att_Id";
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
            // Base_Price
            // 
            Base_Price.HeaderText = "Base Price";
            Base_Price.MinimumWidth = 6;
            Base_Price.Name = "Base_Price";
            Base_Price.Width = 125;
            // 
            // txtSearch
            // 
            txtSearch.Location = new System.Drawing.Point(203, 18);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new System.Drawing.Size(200, 27);
            txtSearch.TabIndex = 1;
            txtSearch.Text = "Search Flight ID...";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] {
            "Completed",
            "In the air",
            "Scheduled",
            "Delayed"});
            cmbStatus.Location = new System.Drawing.Point(459, 18);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new System.Drawing.Size(150, 28);
            cmbStatus.TabIndex = 2;
            cmbStatus.Text = "Filter Status";
            // 
            // grpModify
            // 
            grpModify.Controls.Add(txtOrigin);
            grpModify.Controls.Add(txtDest);
            grpModify.Controls.Add(dtpDeparture);
            grpModify.Controls.Add(dtpArrival);
            grpModify.Controls.Add(txtModifyPilot);
            grpModify.Controls.Add(txtModifyAttendant);
            grpModify.Controls.Add(cmbModifyStatus);
            grpModify.Controls.Add(txtModifyBasePrice);
            grpModify.Controls.Add(btnUpdate);
            grpModify.Controls.Add(btnDelete);
            grpModify.Location = new System.Drawing.Point(100, 298);
            grpModify.Name = "grpModify";
            grpModify.Size = new System.Drawing.Size(350, 260);
            grpModify.TabIndex = 4;
            grpModify.TabStop = false;
            grpModify.Text = "Modify Flight";
            // 
            // txtOrigin
            // 
            txtOrigin.Location = new System.Drawing.Point(15, 30);
            txtOrigin.Name = "txtOrigin";
            txtOrigin.ReadOnly = true;
            txtOrigin.Size = new System.Drawing.Size(150, 27);
            txtOrigin.TabIndex = 0;
            txtOrigin.Text = "Origin (Immutable)";
            // 
            // txtDest
            // 
            txtDest.Location = new System.Drawing.Point(180, 30);
            txtDest.Name = "txtDest";
            txtDest.ReadOnly = true;
            txtDest.Size = new System.Drawing.Size(150, 27);
            txtDest.TabIndex = 1;
            txtDest.Text = "Dest (Immutable)";
            // 
            // dtpDeparture
            // 
            dtpDeparture.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpDeparture.Location = new System.Drawing.Point(15, 70);
            dtpDeparture.Name = "dtpDeparture";
            dtpDeparture.Size = new System.Drawing.Size(150, 27);
            dtpDeparture.TabIndex = 2;
            // 
            // dtpArrival
            // 
            dtpArrival.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpArrival.Location = new System.Drawing.Point(180, 70);
            dtpArrival.Name = "dtpArrival";
            dtpArrival.Size = new System.Drawing.Size(150, 27);
            dtpArrival.TabIndex = 3;
            // 
            // txtModifyPilot
            // 
            txtModifyPilot.Location = new System.Drawing.Point(15, 110);
            txtModifyPilot.Name = "txtModifyPilot";
            txtModifyPilot.Size = new System.Drawing.Size(150, 27);
            txtModifyPilot.TabIndex = 4;
            txtModifyPilot.Text = "New Pilot ID";
            // 
            // txtModifyAttendant
            // 
            txtModifyAttendant.Location = new System.Drawing.Point(180, 110);
            txtModifyAttendant.Name = "txtModifyAttendant";
            txtModifyAttendant.Size = new System.Drawing.Size(150, 27);
            txtModifyAttendant.TabIndex = 5;
            txtModifyAttendant.Text = "New Attendant ID";
            // 
            // cmbModifyStatus
            // 
            cmbModifyStatus.FormattingEnabled = true;
            cmbModifyStatus.Items.AddRange(new object[] {
            "Scheduled",
            "Delayed",
            "In the air",
            "Completed"});
            cmbModifyStatus.Location = new System.Drawing.Point(15, 150);
            cmbModifyStatus.Name = "cmbModifyStatus";
            cmbModifyStatus.Size = new System.Drawing.Size(150, 28);
            cmbModifyStatus.TabIndex = 6;
            cmbModifyStatus.Text = "Modify Status";
            // 
            // txtModifyBasePrice
            // 
            txtModifyBasePrice.Location = new System.Drawing.Point(180, 150);
            txtModifyBasePrice.Name = "txtModifyBasePrice";
            txtModifyBasePrice.Size = new System.Drawing.Size(150, 27);
            txtModifyBasePrice.TabIndex = 7;
            txtModifyBasePrice.Text = "Base Price";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new System.Drawing.Point(15, 200);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new System.Drawing.Size(100, 35);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new System.Drawing.Point(130, 200);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(100, 35);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // grpSchedule
            // 
            grpSchedule.Controls.Add(txtNewPlane);
            grpSchedule.Controls.Add(txtNewPilot);
            grpSchedule.Controls.Add(txtNewAttendant);
            grpSchedule.Controls.Add(txtNewBasePrice);
            grpSchedule.Controls.Add(txtNewOrigin);
            grpSchedule.Controls.Add(txtNewDest);
            grpSchedule.Controls.Add(dtpNewDeparture);
            grpSchedule.Controls.Add(dtpNewArrival);
            grpSchedule.Controls.Add(btnSchedule);
            grpSchedule.Location = new System.Drawing.Point(596, 298);
            grpSchedule.Name = "grpSchedule";
            grpSchedule.Size = new System.Drawing.Size(350, 260);
            grpSchedule.TabIndex = 5;
            grpSchedule.TabStop = false;
            grpSchedule.Text = "Schedule New Flight";
            // 
            // txtNewPlane
            // 
            txtNewPlane.Location = new System.Drawing.Point(15, 30);
            txtNewPlane.Name = "txtNewPlane";
            txtNewPlane.Size = new System.Drawing.Size(150, 27);
            txtNewPlane.TabIndex = 0;
            txtNewPlane.Text = "Plane ID";
            // 
            // txtNewPilot
            // 
            txtNewPilot.Location = new System.Drawing.Point(180, 30);
            txtNewPilot.Name = "txtNewPilot";
            txtNewPilot.Size = new System.Drawing.Size(150, 27);
            txtNewPilot.TabIndex = 1;
            txtNewPilot.Text = "Pilot ID";
            // 
            // txtNewAttendant
            // 
            txtNewAttendant.Location = new System.Drawing.Point(15, 70);
            txtNewAttendant.Name = "txtNewAttendant";
            txtNewAttendant.Size = new System.Drawing.Size(150, 27);
            txtNewAttendant.TabIndex = 2;
            txtNewAttendant.Text = "Attendant ID";
            // 
            // txtNewBasePrice
            // 
            txtNewBasePrice.Location = new System.Drawing.Point(180, 70);
            txtNewBasePrice.Name = "txtNewBasePrice";
            txtNewBasePrice.Size = new System.Drawing.Size(150, 27);
            txtNewBasePrice.TabIndex = 3;
            txtNewBasePrice.Text = "Base Price";
            // 
            // txtNewOrigin
            // 
            txtNewOrigin.Location = new System.Drawing.Point(15, 110);
            txtNewOrigin.Name = "txtNewOrigin";
            txtNewOrigin.Size = new System.Drawing.Size(150, 27);
            txtNewOrigin.TabIndex = 4;
            txtNewOrigin.Text = "Origin";
            // 
            // txtNewDest
            // 
            txtNewDest.Location = new System.Drawing.Point(180, 110);
            txtNewDest.Name = "txtNewDest";
            txtNewDest.Size = new System.Drawing.Size(150, 27);
            txtNewDest.TabIndex = 5;
            txtNewDest.Text = "Destination";
            // 
            // dtpNewDeparture
            // 
            dtpNewDeparture.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpNewDeparture.Location = new System.Drawing.Point(15, 150);
            dtpNewDeparture.Name = "dtpNewDeparture";
            dtpNewDeparture.Size = new System.Drawing.Size(150, 27);
            dtpNewDeparture.TabIndex = 6;
            // 
            // dtpNewArrival
            // 
            dtpNewArrival.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            dtpNewArrival.Location = new System.Drawing.Point(180, 150);
            dtpNewArrival.Name = "dtpNewArrival";
            dtpNewArrival.Size = new System.Drawing.Size(150, 27);
            dtpNewArrival.TabIndex = 7;
            // 
            // btnSchedule
            // 
            btnSchedule.Location = new System.Drawing.Point(15, 200);
            btnSchedule.Name = "btnSchedule";
            btnSchedule.Size = new System.Drawing.Size(150, 35);
            btnSchedule.TabIndex = 8;
            btnSchedule.Text = "Schedule Flight";
            btnSchedule.UseVisualStyleBackColor = true;
            // 
            // pnlSeatMap
            // 
            pnlSeatMap.BackColor = System.Drawing.Color.White;
            pnlSeatMap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlSeatMap.Location = new System.Drawing.Point(1003, 60);
            pnlSeatMap.Name = "pnlSeatMap";
            pnlSeatMap.Size = new System.Drawing.Size(280, 250);
            pnlSeatMap.TabIndex = 6;
            // 
            // grpSeatDetails
            // 
            grpSeatDetails.Controls.Add(lblPassName);
            grpSeatDetails.Controls.Add(lblPassPassport);
            grpSeatDetails.Controls.Add(lblPassPhone);
            grpSeatDetails.Controls.Add(lblUserName);
            grpSeatDetails.Controls.Add(lblUserEmail);
            grpSeatDetails.Location = new System.Drawing.Point(1003, 328);
            grpSeatDetails.Name = "grpSeatDetails";
            grpSeatDetails.Size = new System.Drawing.Size(280, 230);
            grpSeatDetails.TabIndex = 7;
            grpSeatDetails.TabStop = false;
            grpSeatDetails.Text = "Seat Occupant Details";
            // 
            // lblPassName
            // 
            lblPassName.AutoSize = true;
            lblPassName.Location = new System.Drawing.Point(10, 30);
            lblPassName.Name = "lblPassName";
            lblPassName.Size = new System.Drawing.Size(131, 20);
            lblPassName.TabIndex = 0;
            lblPassName.Text = "Passenger Name: -";
            // 
            // lblPassPassport
            // 
            lblPassPassport.AutoSize = true;
            lblPassPassport.Location = new System.Drawing.Point(10, 60);
            lblPassPassport.Name = "lblPassPassport";
            lblPassPassport.Size = new System.Drawing.Size(101, 20);
            lblPassPassport.TabIndex = 1;
            lblPassPassport.Text = "Passport No: -";
            // 
            // lblPassPhone
            // 
            lblPassPhone.AutoSize = true;
            lblPassPhone.Location = new System.Drawing.Point(10, 90);
            lblPassPhone.Name = "lblPassPhone";
            lblPassPhone.Size = new System.Drawing.Size(63, 20);
            lblPassPhone.TabIndex = 2;
            lblPassPhone.Text = "Phone: -";
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new System.Drawing.Point(10, 130);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new System.Drawing.Size(136, 20);
            lblUserName.TabIndex = 3;
            lblUserName.Text = "Booked By (User): -";
            // 
            // lblUserEmail
            // 
            lblUserEmail.AutoSize = true;
            lblUserEmail.Location = new System.Drawing.Point(10, 160);
            lblUserEmail.Name = "lblUserEmail";
            lblUserEmail.Size = new System.Drawing.Size(92, 20);
            lblUserEmail.TabIndex = 4;
            lblUserEmail.Text = "User Email: -";
            // 
            // Form5
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1308, 570);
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
            ((System.ComponentModel.ISupportInitialize)(dgvFlights)).EndInit();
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
        private System.Windows.Forms.DataGridViewTextBoxColumn Pilot_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Flight_Att_Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn Departure_Time;
        private System.Windows.Forms.DataGridViewTextBoxColumn Arrival_Time;
        private System.Windows.Forms.DataGridViewTextBoxColumn Origin;
        private System.Windows.Forms.DataGridViewTextBoxColumn Destination;
        private System.Windows.Forms.DataGridViewTextBoxColumn Plane_ID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn Base_Price;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.GroupBox grpModify;
        private System.Windows.Forms.TextBox txtOrigin;
        private System.Windows.Forms.TextBox txtDest;
        private System.Windows.Forms.DateTimePicker dtpDeparture;
        private System.Windows.Forms.DateTimePicker dtpArrival;
        private System.Windows.Forms.TextBox txtModifyPilot;
        private System.Windows.Forms.TextBox txtModifyAttendant;
        private System.Windows.Forms.ComboBox cmbModifyStatus;
        private System.Windows.Forms.TextBox txtModifyBasePrice;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.GroupBox grpSchedule;
        private System.Windows.Forms.TextBox txtNewPlane;
        private System.Windows.Forms.TextBox txtNewPilot;
        private System.Windows.Forms.TextBox txtNewAttendant;
        private System.Windows.Forms.TextBox txtNewBasePrice;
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