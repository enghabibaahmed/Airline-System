namespace AirlinePhase2
{
    partial class TicketBooking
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
            btnMainMenu = new Button();
            grpUser = new GroupBox();
            btnConfirmUser = new Button();
            txtUserPhone = new TextBox();
            lblUserPhone = new Label();
            txtUserEmail = new TextBox();
            lblUserEmail = new Label();
            txtUserName = new TextBox();
            lblUserName = new Label();
            txtUserId = new TextBox();
            lblUserId = new Label();
            rdoNewUser = new RadioButton();
            rdoExistingUser = new RadioButton();
            grpFlightSelection = new GroupBox();
            dgvScheduledFlights = new DataGridView();
            colFlightId = new DataGridViewTextBoxColumn();
            colOrigin = new DataGridViewTextBoxColumn();
            colDestination = new DataGridViewTextBoxColumn();
            colPlane = new DataGridViewTextBoxColumn();
            colAvailableSeats = new DataGridViewTextBoxColumn();
            colEconomyPrice = new DataGridViewTextBoxColumn();
            colBusinessPrice = new DataGridViewTextBoxColumn();
            grpPassengerVerification = new GroupBox();
            btnVerifyPassenger = new Button();
            txtPassengerId = new TextBox();
            lblPassengerId = new Label();
            grpSeatAssignment = new GroupBox();
            pnlSeatGrid = new Panel();
            lblSeatLegend = new Label();
            grpBookingCart = new GroupBox();
            btnContinueToPayment = new Button();
            lblTotalPrice = new Label();
            btnModifySeat = new Button();
            btnRemoveFromCart = new Button();
            dgvCart = new DataGridView();
            colCartPassengerName = new DataGridViewTextBoxColumn();
            colCartSeatNumber = new DataGridViewTextBoxColumn();
            colCartPrice = new DataGridViewTextBoxColumn();
            grpUser.SuspendLayout();
            grpFlightSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvScheduledFlights).BeginInit();
            grpPassengerVerification.SuspendLayout();
            grpSeatAssignment.SuspendLayout();
            grpBookingCart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // btnMainMenu
            // 
            btnMainMenu.Location = new Point(1030, 15);
            btnMainMenu.Margin = new Padding(3, 4, 3, 4);
            btnMainMenu.Name = "btnMainMenu";
            btnMainMenu.Size = new Size(140, 44);
            btnMainMenu.TabIndex = 0;
            btnMainMenu.Text = "Main Menu";
            btnMainMenu.UseVisualStyleBackColor = true;
            // 
            // grpUser
            // 
            grpUser.Controls.Add(btnConfirmUser);
            grpUser.Controls.Add(txtUserPhone);
            grpUser.Controls.Add(lblUserPhone);
            grpUser.Controls.Add(txtUserEmail);
            grpUser.Controls.Add(lblUserEmail);
            grpUser.Controls.Add(txtUserName);
            grpUser.Controls.Add(lblUserName);
            grpUser.Controls.Add(txtUserId);
            grpUser.Controls.Add(lblUserId);
            grpUser.Controls.Add(rdoNewUser);
            grpUser.Controls.Add(rdoExistingUser);
            grpUser.Location = new Point(12, 15);
            grpUser.Margin = new Padding(3, 4, 3, 4);
            grpUser.Name = "grpUser";
            grpUser.Padding = new Padding(3, 4, 3, 4);
            grpUser.Size = new Size(500, 132);
            grpUser.TabIndex = 1;
            grpUser.TabStop = false;
            grpUser.Text = "User";
            // 
            // btnConfirmUser
            // 
            btnConfirmUser.Location = new Point(305, 18);
            btnConfirmUser.Margin = new Padding(3, 4, 3, 4);
            btnConfirmUser.Name = "btnConfirmUser";
            btnConfirmUser.Size = new Size(175, 31);
            btnConfirmUser.TabIndex = 10;
            btnConfirmUser.Text = "Confirm / Register";
            btnConfirmUser.UseVisualStyleBackColor = true;
            // 
            // txtUserPhone
            // 
            txtUserPhone.Location = new Point(305, 88);
            txtUserPhone.Margin = new Padding(3, 4, 3, 4);
            txtUserPhone.Name = "txtUserPhone";
            txtUserPhone.Size = new Size(175, 27);
            txtUserPhone.TabIndex = 9;
            txtUserPhone.Visible = false;
            // 
            // lblUserPhone
            // 
            lblUserPhone.AutoSize = true;
            lblUserPhone.Location = new Point(250, 91);
            lblUserPhone.Name = "lblUserPhone";
            lblUserPhone.Size = new Size(53, 20);
            lblUserPhone.TabIndex = 8;
            lblUserPhone.Text = "Phone:";
            lblUserPhone.Visible = false;
            // 
            // txtUserEmail
            // 
            txtUserEmail.Location = new Point(82, 87);
            txtUserEmail.Margin = new Padding(3, 4, 3, 4);
            txtUserEmail.Name = "txtUserEmail";
            txtUserEmail.Size = new Size(149, 27);
            txtUserEmail.TabIndex = 7;
            txtUserEmail.Visible = false;
            // 
            // lblUserEmail
            // 
            lblUserEmail.AutoSize = true;
            lblUserEmail.Location = new Point(17, 91);
            lblUserEmail.Name = "lblUserEmail";
            lblUserEmail.Size = new Size(49, 20);
            lblUserEmail.TabIndex = 6;
            lblUserEmail.Text = "Email:";
            lblUserEmail.Visible = false;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(305, 52);
            txtUserName.Margin = new Padding(3, 4, 3, 4);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(175, 27);
            txtUserName.TabIndex = 5;
            txtUserName.Visible = false;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(250, 56);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(52, 20);
            lblUserName.TabIndex = 4;
            lblUserName.Text = "Name:";
            lblUserName.Visible = false;
            // 
            // txtUserId
            // 
            txtUserId.Location = new Point(82, 52);
            txtUserId.Margin = new Padding(3, 4, 3, 4);
            txtUserId.Name = "txtUserId";
            txtUserId.Size = new Size(149, 27);
            txtUserId.TabIndex = 3;
            // 
            // lblUserId
            // 
            lblUserId.AutoSize = true;
            lblUserId.Location = new Point(17, 56);
            lblUserId.Name = "lblUserId";
            lblUserId.Size = new Size(60, 20);
            lblUserId.TabIndex = 2;
            lblUserId.Text = "User ID:";
            // 
            // rdoNewUser
            // 
            rdoNewUser.AutoSize = true;
            rdoNewUser.Location = new Point(140, 21);
            rdoNewUser.Margin = new Padding(3, 4, 3, 4);
            rdoNewUser.Name = "rdoNewUser";
            rdoNewUser.Size = new Size(93, 24);
            rdoNewUser.TabIndex = 1;
            rdoNewUser.Text = "New User";
            rdoNewUser.UseVisualStyleBackColor = true;
            // 
            // rdoExistingUser
            // 
            rdoExistingUser.AutoSize = true;
            rdoExistingUser.Checked = true;
            rdoExistingUser.Location = new Point(20, 21);
            rdoExistingUser.Margin = new Padding(3, 4, 3, 4);
            rdoExistingUser.Name = "rdoExistingUser";
            rdoExistingUser.Size = new Size(114, 24);
            rdoExistingUser.TabIndex = 0;
            rdoExistingUser.TabStop = true;
            rdoExistingUser.Text = "Existing User";
            rdoExistingUser.UseVisualStyleBackColor = true;
            // 
            // grpFlightSelection
            // 
            grpFlightSelection.Controls.Add(dgvScheduledFlights);
            grpFlightSelection.Location = new Point(12, 155);
            grpFlightSelection.Margin = new Padding(3, 4, 3, 4);
            grpFlightSelection.Name = "grpFlightSelection";
            grpFlightSelection.Padding = new Padding(3, 4, 3, 4);
            grpFlightSelection.Size = new Size(500, 250);
            grpFlightSelection.TabIndex = 2;
            grpFlightSelection.TabStop = false;
            grpFlightSelection.Text = "Available Flights";
            // 
            // dgvScheduledFlights
            // 
            dgvScheduledFlights.AllowUserToAddRows = false;
            dgvScheduledFlights.AllowUserToDeleteRows = false;
            dgvScheduledFlights.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvScheduledFlights.Columns.AddRange(new DataGridViewColumn[] { colFlightId, colOrigin, colDestination, colPlane, colAvailableSeats, colEconomyPrice, colBusinessPrice });
            dgvScheduledFlights.Location = new Point(10, 31);
            dgvScheduledFlights.Margin = new Padding(3, 4, 3, 4);
            dgvScheduledFlights.Name = "dgvScheduledFlights";
            dgvScheduledFlights.ReadOnly = true;
            dgvScheduledFlights.RowHeadersVisible = false;
            dgvScheduledFlights.RowHeadersWidth = 51;
            dgvScheduledFlights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvScheduledFlights.Size = new Size(480, 200);
            dgvScheduledFlights.TabIndex = 0;
            // 
            // colFlightId
            // 
            colFlightId.HeaderText = "Flight ID";
            colFlightId.MinimumWidth = 6;
            colFlightId.Name = "colFlightId";
            colFlightId.ReadOnly = true;
            colFlightId.Width = 80;
            // 
            // colOrigin
            // 
            colOrigin.HeaderText = "Origin";
            colOrigin.MinimumWidth = 6;
            colOrigin.Name = "colOrigin";
            colOrigin.ReadOnly = true;
            colOrigin.Width = 125;
            // 
            // colDestination
            // 
            colDestination.HeaderText = "Destination";
            colDestination.MinimumWidth = 6;
            colDestination.Name = "colDestination";
            colDestination.ReadOnly = true;
            colDestination.Width = 125;
            // 
            // colPlane
            // 
            colPlane.HeaderText = "Plane";
            colPlane.MinimumWidth = 6;
            colPlane.Name = "colPlane";
            colPlane.ReadOnly = true;
            colPlane.Width = 80;
            // 
            // colAvailableSeats
            // 
            colAvailableSeats.HeaderText = "Seats Avail.";
            colAvailableSeats.MinimumWidth = 6;
            colAvailableSeats.Name = "colAvailableSeats";
            colAvailableSeats.ReadOnly = true;
            colAvailableSeats.Width = 80;
            // 
            // colEconomyPrice
            // 
            colEconomyPrice.HeaderText = "Eco. Price";
            colEconomyPrice.MinimumWidth = 6;
            colEconomyPrice.Name = "colEconomyPrice";
            colEconomyPrice.ReadOnly = true;
            colEconomyPrice.Width = 80;
            // 
            // colBusinessPrice
            // 
            colBusinessPrice.HeaderText = "Bus. Price";
            colBusinessPrice.MinimumWidth = 6;
            colBusinessPrice.Name = "colBusinessPrice";
            colBusinessPrice.ReadOnly = true;
            colBusinessPrice.Width = 80;
            // 
            // grpPassengerVerification
            // 
            grpPassengerVerification.Controls.Add(btnVerifyPassenger);
            grpPassengerVerification.Controls.Add(txtPassengerId);
            grpPassengerVerification.Controls.Add(lblPassengerId);
            grpPassengerVerification.Location = new Point(12, 418);
            grpPassengerVerification.Margin = new Padding(3, 4, 3, 4);
            grpPassengerVerification.Name = "grpPassengerVerification";
            grpPassengerVerification.Padding = new Padding(3, 4, 3, 4);
            grpPassengerVerification.Size = new Size(500, 138);
            grpPassengerVerification.TabIndex = 3;
            grpPassengerVerification.TabStop = false;
            grpPassengerVerification.Text = "Add Passengers";
            // 
            // btnVerifyPassenger
            // 
            btnVerifyPassenger.Location = new Point(365, 38);
            btnVerifyPassenger.Margin = new Padding(3, 4, 3, 4);
            btnVerifyPassenger.Name = "btnVerifyPassenger";
            btnVerifyPassenger.Size = new Size(115, 32);
            btnVerifyPassenger.TabIndex = 2;
            btnVerifyPassenger.Text = "Verify";
            btnVerifyPassenger.UseVisualStyleBackColor = true;
            // 
            // txtPassengerId
            // 
            txtPassengerId.Location = new Point(175, 40);
            txtPassengerId.Margin = new Padding(3, 4, 3, 4);
            txtPassengerId.Name = "txtPassengerId";
            txtPassengerId.Size = new Size(175, 27);
            txtPassengerId.TabIndex = 1;
            // 
            // lblPassengerId
            // 
            lblPassengerId.AutoSize = true;
            lblPassengerId.Location = new Point(42, 43);
            lblPassengerId.Name = "lblPassengerId";
            lblPassengerId.Size = new Size(122, 20);
            lblPassengerId.TabIndex = 0;
            lblPassengerId.Text = "Passport Number";
            // 
            // grpSeatAssignment
            // 
            grpSeatAssignment.Controls.Add(pnlSeatGrid);
            grpSeatAssignment.Controls.Add(lblSeatLegend);
            grpSeatAssignment.Location = new Point(530, 69);
            grpSeatAssignment.Margin = new Padding(3, 4, 3, 4);
            grpSeatAssignment.Name = "grpSeatAssignment";
            grpSeatAssignment.Padding = new Padding(3, 4, 3, 4);
            grpSeatAssignment.Size = new Size(640, 556);
            grpSeatAssignment.TabIndex = 4;
            grpSeatAssignment.TabStop = false;
            grpSeatAssignment.Text = "Seats";
            // 
            // pnlSeatGrid
            // 
            pnlSeatGrid.AutoScroll = true;
            pnlSeatGrid.BackColor = SystemColors.Window;
            pnlSeatGrid.BorderStyle = BorderStyle.FixedSingle;
            pnlSeatGrid.Location = new Point(20, 75);
            pnlSeatGrid.Margin = new Padding(3, 4, 3, 4);
            pnlSeatGrid.Name = "pnlSeatGrid";
            pnlSeatGrid.Size = new Size(600, 462);
            pnlSeatGrid.TabIndex = 1;
            // 
            // lblSeatLegend
            // 
            lblSeatLegend.AutoSize = true;
            lblSeatLegend.Location = new Point(20, 38);
            lblSeatLegend.Name = "lblSeatLegend";
            lblSeatLegend.Size = new Size(481, 20);
            lblSeatLegend.TabIndex = 0;
            lblSeatLegend.Text = "Legend: [Blue] Economy Class | [Purple] Business Class | [Red] Occupied";
            // 
            // grpBookingCart
            // 
            grpBookingCart.Controls.Add(btnContinueToPayment);
            grpBookingCart.Controls.Add(lblTotalPrice);
            grpBookingCart.Controls.Add(btnModifySeat);
            grpBookingCart.Controls.Add(btnRemoveFromCart);
            grpBookingCart.Controls.Add(dgvCart);
            grpBookingCart.Location = new Point(12, 568);
            grpBookingCart.Margin = new Padding(3, 4, 3, 4);
            grpBookingCart.Name = "grpBookingCart";
            grpBookingCart.Padding = new Padding(3, 4, 3, 4);
            grpBookingCart.Size = new Size(1158, 288);
            grpBookingCart.TabIndex = 5;
            grpBookingCart.TabStop = false;
            grpBookingCart.Text = "Booking Cart";
            // 
            // btnContinueToPayment
            // 
            btnContinueToPayment.BackColor = Color.LightGreen;
            btnContinueToPayment.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnContinueToPayment.Location = new Point(925, 100);
            btnContinueToPayment.Margin = new Padding(3, 4, 3, 4);
            btnContinueToPayment.Name = "btnContinueToPayment";
            btnContinueToPayment.Size = new Size(210, 75);
            btnContinueToPayment.TabIndex = 4;
            btnContinueToPayment.Text = "Confirm Payment";
            btnContinueToPayment.UseVisualStyleBackColor = false;
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalPrice.Location = new Point(920, 44);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(218, 29);
            lblTotalPrice.TabIndex = 3;
            lblTotalPrice.Text = "Total Price: $0.00";
            // 
            // btnModifySeat
            // 
            btnModifySeat.Location = new Point(715, 100);
            btnModifySeat.Margin = new Padding(3, 4, 3, 4);
            btnModifySeat.Name = "btnModifySeat";
            btnModifySeat.Size = new Size(160, 44);
            btnModifySeat.TabIndex = 2;
            btnModifySeat.Text = "Modify Seat";
            btnModifySeat.UseVisualStyleBackColor = true;
            // 
            // btnRemoveFromCart
            // 
            btnRemoveFromCart.Location = new Point(715, 38);
            btnRemoveFromCart.Margin = new Padding(3, 4, 3, 4);
            btnRemoveFromCart.Name = "btnRemoveFromCart";
            btnRemoveFromCart.Size = new Size(160, 44);
            btnRemoveFromCart.TabIndex = 1;
            btnRemoveFromCart.Text = "Remove Passenger";
            btnRemoveFromCart.UseVisualStyleBackColor = true;
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { colCartPassengerName, colCartSeatNumber, colCartPrice });
            dgvCart.Location = new Point(15, 38);
            dgvCart.Margin = new Padding(3, 4, 3, 4);
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowHeadersWidth = 51;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(680, 225);
            dgvCart.TabIndex = 0;
            // 
            // colCartPassengerName
            // 
            colCartPassengerName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colCartPassengerName.HeaderText = "Passenger Name";
            colCartPassengerName.MinimumWidth = 6;
            colCartPassengerName.Name = "colCartPassengerName";
            colCartPassengerName.ReadOnly = true;
            // 
            // colCartSeatNumber
            // 
            colCartSeatNumber.HeaderText = "Assigned Seat";
            colCartSeatNumber.MinimumWidth = 6;
            colCartSeatNumber.Name = "colCartSeatNumber";
            colCartSeatNumber.ReadOnly = true;
            colCartSeatNumber.Width = 150;
            // 
            // colCartPrice
            // 
            colCartPrice.HeaderText = "Price";
            colCartPrice.MinimumWidth = 6;
            colCartPrice.Name = "colCartPrice";
            colCartPrice.ReadOnly = true;
            colCartPrice.Width = 150;
            // 
            // TicketBooking
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 871);
            Controls.Add(grpBookingCart);
            Controls.Add(grpSeatAssignment);
            Controls.Add(grpPassengerVerification);
            Controls.Add(grpFlightSelection);
            Controls.Add(grpUser);
            Controls.Add(btnMainMenu);
            Margin = new Padding(3, 4, 3, 4);
            Name = "TicketBooking";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ticket Booking Form";
            grpUser.ResumeLayout(false);
            grpUser.PerformLayout();
            grpFlightSelection.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvScheduledFlights).EndInit();
            grpPassengerVerification.ResumeLayout(false);
            grpPassengerVerification.PerformLayout();
            grpSeatAssignment.ResumeLayout(false);
            grpSeatAssignment.PerformLayout();
            grpBookingCart.ResumeLayout(false);
            grpBookingCart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnMainMenu;
        private System.Windows.Forms.GroupBox grpUser;
        private System.Windows.Forms.RadioButton rdoNewUser;
        private System.Windows.Forms.RadioButton rdoExistingUser;
        private System.Windows.Forms.TextBox txtUserPhone;
        private System.Windows.Forms.Label lblUserPhone;
        private System.Windows.Forms.TextBox txtUserEmail;
        private System.Windows.Forms.Label lblUserEmail;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.Label lblUserName;
        private System.Windows.Forms.TextBox txtUserId;
        private System.Windows.Forms.Label lblUserId;
        private System.Windows.Forms.Button btnConfirmUser;
        private System.Windows.Forms.GroupBox grpFlightSelection;
        private System.Windows.Forms.DataGridView dgvScheduledFlights;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFlightId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrigin;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestination;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlane;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAvailableSeats;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEconomyPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBusinessPrice;
        private System.Windows.Forms.GroupBox grpPassengerVerification;
        private System.Windows.Forms.Button btnVerifyPassenger;
        private System.Windows.Forms.TextBox txtPassengerId;
        private System.Windows.Forms.Label lblPassengerId;
        private System.Windows.Forms.GroupBox grpSeatAssignment;
        private System.Windows.Forms.Label lblSeatLegend;
        private System.Windows.Forms.Panel pnlSeatGrid;
        private System.Windows.Forms.GroupBox grpBookingCart;
        private System.Windows.Forms.DataGridView dgvCart;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartPassengerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartSeatNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCartPrice;
        private System.Windows.Forms.Button btnModifySeat;
        private System.Windows.Forms.Button btnRemoveFromCart;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.Button btnContinueToPayment;
    }
}