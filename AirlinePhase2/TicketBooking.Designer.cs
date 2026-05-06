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
            this.btnMainMenu = new System.Windows.Forms.Button();
            this.btnSelectFlight = new System.Windows.Forms.Button();
            this.grpUser = new System.Windows.Forms.GroupBox();
            this.btnConfirmUser = new System.Windows.Forms.Button();
            this.txtUserPhone = new System.Windows.Forms.TextBox();
            this.lblUserPhone = new System.Windows.Forms.Label();
            this.txtUserEmail = new System.Windows.Forms.TextBox();
            this.lblUserEmail = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.lblUserName = new System.Windows.Forms.Label();
            this.txtUserId = new System.Windows.Forms.TextBox();
            this.lblUserId = new System.Windows.Forms.Label();
            this.rdoNewUser = new System.Windows.Forms.RadioButton();
            this.rdoExistingUser = new System.Windows.Forms.RadioButton();
            this.lblUserIdOut = new System.Windows.Forms.Label();
            this.lblUserNameOut = new System.Windows.Forms.Label();
            this.lblUserEmailOut = new System.Windows.Forms.Label();
            this.lblUserPhoneOut = new System.Windows.Forms.Label();
            this.grpFlightSelection = new System.Windows.Forms.GroupBox();
            this.lblBusinessPriceOut = new System.Windows.Forms.Label();
            this.lblEconomyPriceOut = new System.Windows.Forms.Label();
            this.lblArrivalOut = new System.Windows.Forms.Label();
            this.lblDepartureOut = new System.Windows.Forms.Label();
            this.lblDestinationOut = new System.Windows.Forms.Label();
            this.lblOriginOut = new System.Windows.Forms.Label();
            this.lblFlightIdOut = new System.Windows.Forms.Label();
            this.dgvScheduledFlights = new System.Windows.Forms.DataGridView();
            this.colFlightId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrigin = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDestination = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDepartureTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colArrivalTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAvailableSeats = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEconomyPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBusinessPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlane = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.InstructionLabel = new System.Windows.Forms.Label();
            this.grpPassengerVerification = new System.Windows.Forms.GroupBox();
            this.btnAddPassenger = new System.Windows.Forms.Button();
            this.txtPassportNumber = new System.Windows.Forms.TextBox();
            this.lblPassportNumber = new System.Windows.Forms.Label();
            this.grpSeatAssignment = new System.Windows.Forms.GroupBox();
            this.pnlSeatGrid = new System.Windows.Forms.Panel();
            this.lblSeatLegend = new System.Windows.Forms.Label();
            this.grpBookingCart = new System.Windows.Forms.GroupBox();
            this.pnlPaymentMethod = new System.Windows.Forms.Panel();
            this.rdoCreditCard = new System.Windows.Forms.RadioButton();
            this.rdoCash = new System.Windows.Forms.RadioButton();
            this.btnContinueToPayment = new System.Windows.Forms.Button();
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.btnModifySeat = new System.Windows.Forms.Button();
            this.btnRemoveFromCart = new System.Windows.Forms.Button();
            this.dgvCart = new System.Windows.Forms.DataGridView();
            this.colCartPassengerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartPassportNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartSeatNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartSeatClass = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCartPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpUser.SuspendLayout();
            this.grpFlightSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScheduledFlights)).BeginInit();
            this.grpPassengerVerification.SuspendLayout();
            this.grpSeatAssignment.SuspendLayout();
            this.grpBookingCart.SuspendLayout();
            this.pnlPaymentMethod.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).BeginInit();
            this.SuspendLayout();
            // 
            // btnMainMenu
            // 
            this.btnMainMenu.Location = new System.Drawing.Point(1030, 15);
            this.btnMainMenu.Name = "btnMainMenu";
            this.btnMainMenu.Size = new System.Drawing.Size(140, 44);
            this.btnMainMenu.TabIndex = 0;
            this.btnMainMenu.Text = "Main Menu";
            this.btnMainMenu.UseVisualStyleBackColor = true;
            this.btnMainMenu.Click += new System.EventHandler(this.btnMainMenu_Click);
            // 
            // btnSelectFlight
            // 
            this.btnSelectFlight.Location = new System.Drawing.Point(713, 240);
            this.btnSelectFlight.Name = "btnSelectFlight";
            this.btnSelectFlight.Size = new System.Drawing.Size(175, 31);
            this.btnSelectFlight.TabIndex = 10;
            this.btnSelectFlight.Text = "Select Flight";
            this.btnSelectFlight.UseVisualStyleBackColor = true;
            this.btnSelectFlight.Click += new System.EventHandler(this.btnSelectFlight_Click);
            // 
            // grpUser
            // 
            this.grpUser.Controls.Add(this.btnConfirmUser);
            this.grpUser.Controls.Add(this.txtUserPhone);
            this.grpUser.Controls.Add(this.lblUserPhone);
            this.grpUser.Controls.Add(this.txtUserEmail);
            this.grpUser.Controls.Add(this.lblUserEmail);
            this.grpUser.Controls.Add(this.txtUserName);
            this.grpUser.Controls.Add(this.lblUserName);
            this.grpUser.Controls.Add(this.txtUserId);
            this.grpUser.Controls.Add(this.lblUserId);
            this.grpUser.Controls.Add(this.rdoNewUser);
            this.grpUser.Controls.Add(this.rdoExistingUser);
            this.grpUser.Controls.Add(this.lblUserIdOut);
            this.grpUser.Controls.Add(this.lblUserNameOut);
            this.grpUser.Controls.Add(this.lblUserEmailOut);
            this.grpUser.Controls.Add(this.lblUserPhoneOut);
            this.grpUser.Location = new System.Drawing.Point(12, 15);
            this.grpUser.Name = "grpUser";
            this.grpUser.Size = new System.Drawing.Size(500, 132);
            this.grpUser.TabIndex = 1;
            this.grpUser.TabStop = false;
            this.grpUser.Text = "User";
            // 
            // btnConfirmUser
            // 
            this.btnConfirmUser.Location = new System.Drawing.Point(305, 18);
            this.btnConfirmUser.Name = "btnConfirmUser";
            this.btnConfirmUser.Size = new System.Drawing.Size(175, 31);
            this.btnConfirmUser.TabIndex = 10;
            this.btnConfirmUser.Text = "Confirm / Register";
            this.btnConfirmUser.UseVisualStyleBackColor = true;
            this.btnConfirmUser.Click += new System.EventHandler(this.btnConfirmUser_Click);
            // 
            // txtUserPhone
            // 
            this.txtUserPhone.Location = new System.Drawing.Point(305, 88);
            this.txtUserPhone.Name = "txtUserPhone";
            this.txtUserPhone.Size = new System.Drawing.Size(175, 27);
            this.txtUserPhone.TabIndex = 9;
            this.txtUserPhone.Visible = false;
            // 
            // lblUserPhone
            // 
            this.lblUserPhone.AutoSize = true;
            this.lblUserPhone.Location = new System.Drawing.Point(250, 91);
            this.lblUserPhone.Name = "lblUserPhone";
            this.lblUserPhone.Size = new System.Drawing.Size(53, 20);
            this.lblUserPhone.TabIndex = 8;
            this.lblUserPhone.Text = "Phone:";
            this.lblUserPhone.Visible = false;
            // 
            // txtUserEmail
            // 
            this.txtUserEmail.Location = new System.Drawing.Point(82, 87);
            this.txtUserEmail.Name = "txtUserEmail";
            this.txtUserEmail.Size = new System.Drawing.Size(149, 27);
            this.txtUserEmail.TabIndex = 7;
            this.txtUserEmail.Visible = false;
            // 
            // lblUserEmail
            // 
            this.lblUserEmail.AutoSize = true;
            this.lblUserEmail.Location = new System.Drawing.Point(17, 91);
            this.lblUserEmail.Name = "lblUserEmail";
            this.lblUserEmail.Size = new System.Drawing.Size(49, 20);
            this.lblUserEmail.TabIndex = 6;
            this.lblUserEmail.Text = "Email:";
            this.lblUserEmail.Visible = false;
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(82, 52);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(398, 27);
            this.txtUserName.TabIndex = 5;
            this.txtUserName.Visible = false;
            // 
            // lblUserName
            // 
            this.lblUserName.AutoSize = true;
            this.lblUserName.Location = new System.Drawing.Point(17, 56);
            this.lblUserName.Name = "lblUserName";
            this.lblUserName.Size = new System.Drawing.Size(52, 20);
            this.lblUserName.TabIndex = 4;
            this.lblUserName.Text = "Name:";
            this.lblUserName.Visible = false;
            // 
            // txtUserId
            // 
            this.txtUserId.Location = new System.Drawing.Point(82, 52);
            this.txtUserId.Name = "txtUserId";
            this.txtUserId.Size = new System.Drawing.Size(149, 27);
            this.txtUserId.TabIndex = 3;
            // 
            // lblUserId
            // 
            this.lblUserId.AutoSize = true;
            this.lblUserId.Location = new System.Drawing.Point(17, 56);
            this.lblUserId.Name = "lblUserId";
            this.lblUserId.Size = new System.Drawing.Size(60, 20);
            this.lblUserId.TabIndex = 2;
            this.lblUserId.Text = "User ID:";
            // 
            // rdoNewUser
            // 
            this.rdoNewUser.AutoSize = true;
            this.rdoNewUser.Location = new System.Drawing.Point(140, 21);
            this.rdoNewUser.Name = "rdoNewUser";
            this.rdoNewUser.Size = new System.Drawing.Size(93, 24);
            this.rdoNewUser.TabIndex = 1;
            this.rdoNewUser.Text = "New User";
            this.rdoNewUser.UseVisualStyleBackColor = true;
            // 
            // rdoExistingUser
            // 
            this.rdoExistingUser.AutoSize = true;
            this.rdoExistingUser.Checked = true;
            this.rdoExistingUser.Location = new System.Drawing.Point(20, 21);
            this.rdoExistingUser.Name = "rdoExistingUser";
            this.rdoExistingUser.Size = new System.Drawing.Size(114, 24);
            this.rdoExistingUser.TabIndex = 0;
            this.rdoExistingUser.TabStop = true;
            this.rdoExistingUser.Text = "Existing User";
            this.rdoExistingUser.UseVisualStyleBackColor = true;
            // 
            // lblUserIdOut
            // 
            this.lblUserIdOut.AutoSize = true;
            this.lblUserIdOut.Location = new System.Drawing.Point(82, 56);
            this.lblUserIdOut.Name = "lblUserIdOut";
            this.lblUserIdOut.Size = new System.Drawing.Size(21, 20);
            this.lblUserIdOut.TabIndex = 2;
            this.lblUserIdOut.Text = "--";
            this.lblUserIdOut.Visible = false;
            // 
            // lblUserNameOut
            // 
            this.lblUserNameOut.AutoSize = true;
            this.lblUserNameOut.Location = new System.Drawing.Point(305, 56);
            this.lblUserNameOut.Name = "lblUserNameOut";
            this.lblUserNameOut.Size = new System.Drawing.Size(21, 20);
            this.lblUserNameOut.TabIndex = 2;
            this.lblUserNameOut.Text = "--";
            this.lblUserNameOut.Visible = false;
            // 
            // lblUserEmailOut
            // 
            this.lblUserEmailOut.AutoSize = true;
            this.lblUserEmailOut.Location = new System.Drawing.Point(82, 91);
            this.lblUserEmailOut.Name = "lblUserEmailOut";
            this.lblUserEmailOut.Size = new System.Drawing.Size(21, 20);
            this.lblUserEmailOut.TabIndex = 2;
            this.lblUserEmailOut.Text = "--";
            this.lblUserEmailOut.Visible = false;
            // 
            // lblUserPhoneOut
            // 
            this.lblUserPhoneOut.AutoSize = true;
            this.lblUserPhoneOut.Location = new System.Drawing.Point(305, 91);
            this.lblUserPhoneOut.Name = "lblUserPhoneOut";
            this.lblUserPhoneOut.Size = new System.Drawing.Size(21, 20);
            this.lblUserPhoneOut.TabIndex = 2;
            this.lblUserPhoneOut.Text = "--";
            this.lblUserPhoneOut.Visible = false;
            // 
            // grpFlightSelection
            // 
            this.grpFlightSelection.Controls.Add(this.lblBusinessPriceOut);
            this.grpFlightSelection.Controls.Add(this.lblEconomyPriceOut);
            this.grpFlightSelection.Controls.Add(this.lblArrivalOut);
            this.grpFlightSelection.Controls.Add(this.lblDepartureOut);
            this.grpFlightSelection.Controls.Add(this.lblDestinationOut);
            this.grpFlightSelection.Controls.Add(this.lblOriginOut);
            this.grpFlightSelection.Controls.Add(this.lblFlightIdOut);
            this.grpFlightSelection.Controls.Add(this.dgvScheduledFlights);
            this.grpFlightSelection.Controls.Add(this.btnSelectFlight);
            this.grpFlightSelection.Location = new System.Drawing.Point(12, 155);
            this.grpFlightSelection.Name = "grpFlightSelection";
            this.grpFlightSelection.Size = new System.Drawing.Size(894, 300);
            this.grpFlightSelection.TabIndex = 2;
            this.grpFlightSelection.TabStop = false;
            this.grpFlightSelection.Text = "Available Flights";
            // 
            // lblBusinessPriceOut
            // 
            this.lblBusinessPriceOut.AutoSize = true;
            this.lblBusinessPriceOut.Location = new System.Drawing.Point(10, 180);
            this.lblBusinessPriceOut.Name = "lblBusinessPriceOut";
            this.lblBusinessPriceOut.Size = new System.Drawing.Size(21, 20);
            this.lblBusinessPriceOut.TabIndex = 17;
            this.lblBusinessPriceOut.Text = "--";
            this.lblBusinessPriceOut.Visible = false;
            // 
            // lblEconomyPriceOut
            // 
            this.lblEconomyPriceOut.AutoSize = true;
            this.lblEconomyPriceOut.Location = new System.Drawing.Point(10, 155);
            this.lblEconomyPriceOut.Name = "lblEconomyPriceOut";
            this.lblEconomyPriceOut.Size = new System.Drawing.Size(21, 20);
            this.lblEconomyPriceOut.TabIndex = 16;
            this.lblEconomyPriceOut.Text = "--";
            this.lblEconomyPriceOut.Visible = false;
            // 
            // lblArrivalOut
            // 
            this.lblArrivalOut.AutoSize = true;
            this.lblArrivalOut.Location = new System.Drawing.Point(10, 130);
            this.lblArrivalOut.Name = "lblArrivalOut";
            this.lblArrivalOut.Size = new System.Drawing.Size(21, 20);
            this.lblArrivalOut.TabIndex = 15;
            this.lblArrivalOut.Text = "--";
            this.lblArrivalOut.Visible = false;
            // 
            // lblDepartureOut
            // 
            this.lblDepartureOut.AutoSize = true;
            this.lblDepartureOut.Location = new System.Drawing.Point(10, 105);
            this.lblDepartureOut.Name = "lblDepartureOut";
            this.lblDepartureOut.Size = new System.Drawing.Size(21, 20);
            this.lblDepartureOut.TabIndex = 14;
            this.lblDepartureOut.Text = "--";
            this.lblDepartureOut.Visible = false;
            // 
            // lblDestinationOut
            // 
            this.lblDestinationOut.AutoSize = true;
            this.lblDestinationOut.Location = new System.Drawing.Point(10, 80);
            this.lblDestinationOut.Name = "lblDestinationOut";
            this.lblDestinationOut.Size = new System.Drawing.Size(21, 20);
            this.lblDestinationOut.TabIndex = 13;
            this.lblDestinationOut.Text = "--";
            this.lblDestinationOut.Visible = false;
            // 
            // lblOriginOut
            // 
            this.lblOriginOut.AutoSize = true;
            this.lblOriginOut.Location = new System.Drawing.Point(10, 55);
            this.lblOriginOut.Name = "lblOriginOut";
            this.lblOriginOut.Size = new System.Drawing.Size(21, 20);
            this.lblOriginOut.TabIndex = 12;
            this.lblOriginOut.Text = "--";
            this.lblOriginOut.Visible = false;
            // 
            // lblFlightIdOut
            // 
            this.lblFlightIdOut.AutoSize = true;
            this.lblFlightIdOut.Location = new System.Drawing.Point(10, 30);
            this.lblFlightIdOut.Name = "lblFlightIdOut";
            this.lblFlightIdOut.Size = new System.Drawing.Size(21, 20);
            this.lblFlightIdOut.TabIndex = 11;
            this.lblFlightIdOut.Text = "--";
            this.lblFlightIdOut.Visible = false;
            // 
            // dgvScheduledFlights
            // 
            this.dgvScheduledFlights.AllowUserToAddRows = false;
            this.dgvScheduledFlights.AllowUserToDeleteRows = false;
            this.dgvScheduledFlights.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvScheduledFlights.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFlightId,
            this.colOrigin,
            this.colDestination,
            this.colDepartureTime,
            this.colArrivalTime,
            this.colAvailableSeats,
            this.colEconomyPrice,
            this.colBusinessPrice});
            this.dgvScheduledFlights.Location = new System.Drawing.Point(10, 31);
            this.dgvScheduledFlights.Name = "dgvScheduledFlights";
            this.dgvScheduledFlights.ReadOnly = true;
            this.dgvScheduledFlights.RowHeadersVisible = false;
            this.dgvScheduledFlights.RowHeadersWidth = 51;
            this.dgvScheduledFlights.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvScheduledFlights.Size = new System.Drawing.Size(880, 200);
            this.dgvScheduledFlights.TabIndex = 0;
            // 
            // colFlightId
            // 
            this.colFlightId.HeaderText = "Flight ID";
            this.colFlightId.MinimumWidth = 6;
            this.colFlightId.Name = "colFlightId";
            this.colFlightId.ReadOnly = true;
            this.colFlightId.Width = 80;
            // 
            // colOrigin
            // 
            this.colOrigin.HeaderText = "Origin";
            this.colOrigin.MinimumWidth = 6;
            this.colOrigin.Name = "colOrigin";
            this.colOrigin.ReadOnly = true;
            this.colOrigin.Width = 125;
            // 
            // colDestination
            // 
            this.colDestination.HeaderText = "Destination";
            this.colDestination.MinimumWidth = 6;
            this.colDestination.Name = "colDestination";
            this.colDestination.ReadOnly = true;
            this.colDestination.Width = 125;
            // 
            // colDepartureTime
            // 
            this.colDepartureTime.HeaderText = "DepartureTime";
            this.colDepartureTime.MinimumWidth = 6;
            this.colDepartureTime.Name = "colDepartureTime";
            this.colDepartureTime.ReadOnly = true;
            this.colDepartureTime.Width = 155;
            // 
            // colArrivalTime
            // 
            this.colArrivalTime.HeaderText = "ArrivalTime";
            this.colArrivalTime.MinimumWidth = 6;
            this.colArrivalTime.Name = "colArrivalTime";
            this.colArrivalTime.ReadOnly = true;
            this.colArrivalTime.Width = 155;
            // 
            // colAvailableSeats
            // 
            this.colAvailableSeats.HeaderText = "Seats Avail.";
            this.colAvailableSeats.MinimumWidth = 6;
            this.colAvailableSeats.Name = "colAvailableSeats";
            this.colAvailableSeats.ReadOnly = true;
            this.colAvailableSeats.Width = 80;
            // 
            // colEconomyPrice
            // 
            this.colEconomyPrice.HeaderText = "Eco. Price";
            this.colEconomyPrice.MinimumWidth = 6;
            this.colEconomyPrice.Name = "colEconomyPrice";
            this.colEconomyPrice.ReadOnly = true;
            this.colEconomyPrice.Width = 80;
            // 
            // colBusinessPrice
            // 
            this.colBusinessPrice.HeaderText = "Bus. Price";
            this.colBusinessPrice.MinimumWidth = 6;
            this.colBusinessPrice.Name = "colBusinessPrice";
            this.colBusinessPrice.ReadOnly = true;
            this.colBusinessPrice.Width = 80;
            // 
            // colPlane
            // 
            this.colPlane.MinimumWidth = 6;
            this.colPlane.Name = "colPlane";
            this.colPlane.Width = 125;
            // 
            // InstructionLabel
            // 
            this.InstructionLabel.AutoSize = true;
            this.InstructionLabel.Font = new System.Drawing.Font("Segoe UI", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))));
            this.InstructionLabel.ForeColor = System.Drawing.Color.Blue;
            this.InstructionLabel.Location = new System.Drawing.Point(-120, 276);
            this.InstructionLabel.Name = "InstructionLabel";
            this.InstructionLabel.Size = new System.Drawing.Size(332, 20);
            this.InstructionLabel.TabIndex = 6;
            this.InstructionLabel.Text = "Choose a User to continue the TIcket Booking";
            // 
            // grpPassengerVerification
            // 
            this.grpPassengerVerification.Controls.Add(this.btnAddPassenger);
            this.grpPassengerVerification.Controls.Add(this.txtPassportNumber);
            this.grpPassengerVerification.Controls.Add(this.lblPassportNumber);
            this.grpPassengerVerification.Location = new System.Drawing.Point(12, 365);
            this.grpPassengerVerification.Name = "grpPassengerVerification";
            this.grpPassengerVerification.Size = new System.Drawing.Size(500, 138);
            this.grpPassengerVerification.TabIndex = 3;
            this.grpPassengerVerification.TabStop = false;
            this.grpPassengerVerification.Text = "Add Passengers";
            // 
            // btnAddPassenger
            // 
            this.btnAddPassenger.Location = new System.Drawing.Point(365, 38);
            this.btnAddPassenger.Name = "btnAddPassenger";
            this.btnAddPassenger.Size = new System.Drawing.Size(115, 32);
            this.btnAddPassenger.TabIndex = 2;
            this.btnAddPassenger.Text = "Add";
            this.btnAddPassenger.UseVisualStyleBackColor = true;
            this.btnAddPassenger.Click += new System.EventHandler(this.btnAddPassenger_Click);
            // 
            // txtPassportNumber
            // 
            this.txtPassportNumber.Location = new System.Drawing.Point(175, 40);
            this.txtPassportNumber.Name = "txtPassportNumber";
            this.txtPassportNumber.Size = new System.Drawing.Size(175, 27);
            this.txtPassportNumber.TabIndex = 1;
            // 
            // lblPassportNumber
            // 
            this.lblPassportNumber.AutoSize = true;
            this.lblPassportNumber.Location = new System.Drawing.Point(42, 43);
            this.lblPassportNumber.Name = "lblPassportNumber";
            this.lblPassportNumber.Size = new System.Drawing.Size(122, 20);
            this.lblPassportNumber.TabIndex = 0;
            this.lblPassportNumber.Text = "Passport Number";
            // 
            // grpSeatAssignment
            // 
            this.grpSeatAssignment.Controls.Add(this.pnlSeatGrid);
            this.grpSeatAssignment.Controls.Add(this.lblSeatLegend);
            this.grpSeatAssignment.Location = new System.Drawing.Point(530, 69);
            this.grpSeatAssignment.Name = "grpSeatAssignment";
            this.grpSeatAssignment.Size = new System.Drawing.Size(640, 508);
            this.grpSeatAssignment.TabIndex = 4;
            this.grpSeatAssignment.TabStop = false;
            this.grpSeatAssignment.Text = "Seats";
            // 
            // pnlSeatGrid
            // 
            this.pnlSeatGrid.AutoScroll = true;
            this.pnlSeatGrid.BackColor = System.Drawing.SystemColors.Window;
            this.pnlSeatGrid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSeatGrid.Location = new System.Drawing.Point(20, 75);
            this.pnlSeatGrid.Name = "pnlSeatGrid";
            this.pnlSeatGrid.Size = new System.Drawing.Size(600, 416);
            this.pnlSeatGrid.TabIndex = 1;
            // 
            // lblSeatLegend
            // 
            this.lblSeatLegend.AutoSize = true;
            this.lblSeatLegend.Location = new System.Drawing.Point(20, 38);
            this.lblSeatLegend.Name = "lblSeatLegend";
            this.lblSeatLegend.Size = new System.Drawing.Size(481, 20);
            this.lblSeatLegend.TabIndex = 0;
            this.lblSeatLegend.Text = "Legend: [Blue] Economy Class | [Purple] Business Class | [Red] Occupied";
            // 
            // grpBookingCart
            // 
            this.grpBookingCart.Controls.Add(this.pnlPaymentMethod);
            this.grpBookingCart.Controls.Add(this.btnContinueToPayment);
            this.grpBookingCart.Controls.Add(this.lblTotalPrice);
            this.grpBookingCart.Controls.Add(this.btnModifySeat);
            this.grpBookingCart.Controls.Add(this.btnRemoveFromCart);
            this.grpBookingCart.Controls.Add(this.dgvCart);
            this.grpBookingCart.Location = new System.Drawing.Point(12, 568);
            this.grpBookingCart.Name = "grpBookingCart";
            this.grpBookingCart.Size = new System.Drawing.Size(1158, 288);
            this.grpBookingCart.TabIndex = 5;
            this.grpBookingCart.TabStop = false;
            this.grpBookingCart.Text = "Booking Cart";
            // 
            // pnlPaymentMethod
            // 
            this.pnlPaymentMethod.Controls.Add(this.rdoCreditCard);
            this.pnlPaymentMethod.Controls.Add(this.rdoCash);
            this.pnlPaymentMethod.Location = new System.Drawing.Point(925, 185);
            this.pnlPaymentMethod.Name = "pnlPaymentMethod";
            this.pnlPaymentMethod.Size = new System.Drawing.Size(210, 65);
            this.pnlPaymentMethod.TabIndex = 6;
            this.pnlPaymentMethod.Visible = false;
            // 
            // rdoCreditCard
            // 
            this.rdoCreditCard.AutoSize = true;
            this.rdoCreditCard.Location = new System.Drawing.Point(10, 35);
            this.rdoCreditCard.Name = "rdoCreditCard";
            this.rdoCreditCard.Size = new System.Drawing.Size(105, 24);
            this.rdoCreditCard.TabIndex = 1;
            this.rdoCreditCard.Text = "Credit Card";
            this.rdoCreditCard.UseVisualStyleBackColor = true;
            // 
            // rdoCash
            // 
            this.rdoCash.AutoSize = true;
            this.rdoCash.Checked = true;
            this.rdoCash.Location = new System.Drawing.Point(10, 10);
            this.rdoCash.Name = "rdoCash";
            this.rdoCash.Size = new System.Drawing.Size(61, 24);
            this.rdoCash.TabIndex = 0;
            this.rdoCash.TabStop = true;
            this.rdoCash.Text = "Cash";
            this.rdoCash.UseVisualStyleBackColor = true;
            // 
            // btnContinueToPayment
            // 
            this.btnContinueToPayment.BackColor = System.Drawing.Color.LightGreen;
            this.btnContinueToPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContinueToPayment.Location = new System.Drawing.Point(925, 100);
            this.btnContinueToPayment.Name = "btnContinueToPayment";
            this.btnContinueToPayment.Size = new System.Drawing.Size(210, 75);
            this.btnContinueToPayment.TabIndex = 4;
            this.btnContinueToPayment.Text = "Confirm Payment";
            this.btnContinueToPayment.UseVisualStyleBackColor = false;
            this.btnContinueToPayment.Click += new System.EventHandler(this.btnContinueToPayment_Click);
            // 
            // lblTotalPrice
            // 
            this.lblTotalPrice.AutoSize = true;
            this.lblTotalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalPrice.Location = new System.Drawing.Point(920, 44);
            this.lblTotalPrice.Name = "lblTotalPrice";
            this.lblTotalPrice.Size = new System.Drawing.Size(218, 29);
            this.lblTotalPrice.TabIndex = 3;
            this.lblTotalPrice.Text = "Total Price: $0.00";
            // 
            // btnModifySeat
            // 
            this.btnModifySeat.Location = new System.Drawing.Point(715, 100);
            this.btnModifySeat.Name = "btnModifySeat";
            this.btnModifySeat.Size = new System.Drawing.Size(160, 44);
            this.btnModifySeat.TabIndex = 2;
            this.btnModifySeat.Text = "Modify Seat";
            this.btnModifySeat.UseVisualStyleBackColor = true;
            this.btnModifySeat.Click += new System.EventHandler(this.btnModifySeat_Click);
            // 
            // btnRemoveFromCart
            // 
            this.btnRemoveFromCart.Location = new System.Drawing.Point(715, 38);
            this.btnRemoveFromCart.Name = "btnRemoveFromCart";
            this.btnRemoveFromCart.Size = new System.Drawing.Size(160, 44);
            this.btnRemoveFromCart.TabIndex = 1;
            this.btnRemoveFromCart.Text = "Remove Passenger";
            this.btnRemoveFromCart.UseVisualStyleBackColor = true;
            this.btnRemoveFromCart.Click += new System.EventHandler(this.btnRemoveFromCart_Click);
            // 
            // dgvCart
            // 
            this.dgvCart.AllowUserToAddRows = false;
            this.dgvCart.AllowUserToDeleteRows = false;
            this.dgvCart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCart.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCartPassengerName,
            this.colCartPassportNumber,
            this.colCartSeatNumber,
            this.colCartSeatClass,
            this.colCartPrice});
            this.dgvCart.Location = new System.Drawing.Point(15, 38);
            this.dgvCart.Name = "dgvCart";
            this.dgvCart.ReadOnly = true;
            this.dgvCart.RowHeadersVisible = false;
            this.dgvCart.RowHeadersWidth = 51;
            this.dgvCart.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCart.Size = new System.Drawing.Size(680, 225);
            this.dgvCart.TabIndex = 0;
            // 
            // colCartPassengerName
            // 
            this.colCartPassengerName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colCartPassengerName.HeaderText = "Passenger Name";
            this.colCartPassengerName.MinimumWidth = 6;
            this.colCartPassengerName.Name = "colCartPassengerName";
            this.colCartPassengerName.ReadOnly = true;
            // 
            // colCartPassportNumber
            // 
            this.colCartPassportNumber.HeaderText = "Passport";
            this.colCartPassportNumber.MinimumWidth = 6;
            this.colCartPassportNumber.Name = "colCartPassportNumber";
            this.colCartPassportNumber.ReadOnly = true;
            this.colCartPassportNumber.Width = 110;
            // 
            // colCartSeatNumber
            // 
            this.colCartSeatNumber.HeaderText = "Seat";
            this.colCartSeatNumber.MinimumWidth = 6;
            this.colCartSeatNumber.Name = "colCartSeatNumber";
            this.colCartSeatNumber.ReadOnly = true;
            this.colCartSeatNumber.Width = 70;
            // 
            // colCartSeatClass
            // 
            this.colCartSeatClass.HeaderText = "Class";
            this.colCartSeatClass.MinimumWidth = 6;
            this.colCartSeatClass.Name = "colCartSeatClass";
            this.colCartSeatClass.ReadOnly = true;
            // 
            // colCartPrice
            // 
            this.colCartPrice.HeaderText = "Price";
            this.colCartPrice.MinimumWidth = 6;
            this.colCartPrice.Name = "colCartPrice";
            this.colCartPrice.ReadOnly = true;
            this.colCartPrice.Width = 80;
            // 
            // TicketBooking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 871);
            this.Controls.Add(this.grpBookingCart);
            this.Controls.Add(this.grpSeatAssignment);
            this.Controls.Add(this.grpPassengerVerification);
            this.Controls.Add(this.grpFlightSelection);
            this.Controls.Add(this.grpUser);
            this.Controls.Add(this.btnMainMenu);
            this.Controls.Add(this.InstructionLabel);
            this.Name = "TicketBooking";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ticket Booking Form";
            this.grpUser.ResumeLayout(false);
            this.grpUser.PerformLayout();
            this.grpFlightSelection.ResumeLayout(false);
            this.grpFlightSelection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScheduledFlights)).EndInit();
            this.grpPassengerVerification.ResumeLayout(false);
            this.grpPassengerVerification.PerformLayout();
            this.grpSeatAssignment.ResumeLayout(false);
            this.grpSeatAssignment.PerformLayout();
            this.grpBookingCart.ResumeLayout(false);
            this.grpBookingCart.PerformLayout();
            this.pnlPaymentMethod.ResumeLayout(false);
            this.pnlPaymentMethod.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Button btnMainMenu;
        private Button btnSelectFlight;
        private GroupBox grpUser;
        private RadioButton rdoNewUser;
        private RadioButton rdoExistingUser;
        private TextBox txtUserPhone;
        private Label lblUserPhone;
        private TextBox txtUserEmail;
        private Label lblUserEmail;
        private TextBox txtUserName;
        private Label lblUserName;
        private TextBox txtUserId;
        private Label lblUserId;
        private Button btnConfirmUser;
        private GroupBox grpFlightSelection;
        private DataGridView dgvScheduledFlights;
        private DataGridViewTextBoxColumn colFlightId;
        private DataGridViewTextBoxColumn colDepartureTime;
        private DataGridViewTextBoxColumn colArrivalTime;
        private DataGridViewTextBoxColumn colOrigin;
        private DataGridViewTextBoxColumn colDestination;
        private DataGridViewTextBoxColumn colPlane;
        private DataGridViewTextBoxColumn colAvailableSeats;
        private DataGridViewTextBoxColumn colEconomyPrice;
        private DataGridViewTextBoxColumn colBusinessPrice;
        private GroupBox grpPassengerVerification;
        private Button btnAddPassenger;
        private TextBox txtPassportNumber;
        private Label lblPassportNumber;
        private GroupBox grpSeatAssignment;
        private Label lblSeatLegend;
        private Panel pnlSeatGrid;
        private GroupBox grpBookingCart;
        private DataGridView dgvCart;
        private DataGridViewTextBoxColumn colCartPassengerName;
        private DataGridViewTextBoxColumn colCartPassportNumber;
        private DataGridViewTextBoxColumn colCartSeatNumber;
        private DataGridViewTextBoxColumn colCartSeatClass;
        private DataGridViewTextBoxColumn colCartPrice;
        private Button btnModifySeat;
        private Button btnRemoveFromCart;
        private Label lblTotalPrice;
        private Button btnContinueToPayment;
        private Panel pnlPaymentMethod;
        private RadioButton rdoCash;
        private RadioButton rdoCreditCard;
        private Label InstructionLabel;
        private Label lblFlightIdOut;
        private Label lblOriginOut;
        private Label lblDestinationOut;
        private Label lblDepartureOut;
        private Label lblArrivalOut;
        private Label lblEconomyPriceOut;
        private Label lblBusinessPriceOut;
        private Label lblUserIdOut;
        private Label lblUserNameOut;
        private Label lblUserEmailOut;
        private Label lblUserPhoneOut;
    }
}