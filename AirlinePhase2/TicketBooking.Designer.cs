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
            btnSelectFlight = new Button();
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
            lblUserIdOut = new Label();
            lblUserNameOut = new Label();
            lblUserEmailOut = new Label();
            lblUserPhoneOut = new Label();
            grpFlightSelection = new GroupBox();
            lblBusinessPriceOut = new Label();
            lblEconomyPriceOut = new Label();
            lblArrivalOut = new Label();
            lblDepartureOut = new Label();
            lblDestinationOut = new Label();
            lblOriginOut = new Label();
            lblFlightIdOut = new Label();
            dgvScheduledFlights = new DataGridView();
            colFlightId = new DataGridViewTextBoxColumn();
            colOrigin = new DataGridViewTextBoxColumn();
            colDestination = new DataGridViewTextBoxColumn();
            colDepartureTime = new DataGridViewTextBoxColumn();
            colArrivalTime = new DataGridViewTextBoxColumn();
            colAvailableSeats = new DataGridViewTextBoxColumn();
            colEconomyPrice = new DataGridViewTextBoxColumn();
            colBusinessPrice = new DataGridViewTextBoxColumn();
            colPlane = new DataGridViewTextBoxColumn();
            InstructionLabel = new Label();
            grpPassengerVerification = new GroupBox();
            btnAddPassenger = new Button();
            txtPassportNumber = new TextBox();
            lblPassportNumber = new Label();
            grpSeatAssignment = new GroupBox();
            pnlSeatGrid = new Panel();
            lblSeatLegend = new Label();
            grpBookingCart = new GroupBox();
            pnlPaymentMethod = new Panel();
            rdoCreditCard = new RadioButton();
            rdoCash = new RadioButton();
            btnContinueToPayment = new Button();
            lblTotalPrice = new Label();
            btnModifySeat = new Button();
            btnRemoveFromCart = new Button();
            dgvCart = new DataGridView();
            colCartPassengerName = new DataGridViewTextBoxColumn();
            colCartPassportNumber = new DataGridViewTextBoxColumn();
            colCartSeatNumber = new DataGridViewTextBoxColumn();
            colCartSeatClass = new DataGridViewTextBoxColumn();
            colCartPrice = new DataGridViewTextBoxColumn();
            grpUser.SuspendLayout();
            grpFlightSelection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvScheduledFlights).BeginInit();
            grpPassengerVerification.SuspendLayout();
            grpSeatAssignment.SuspendLayout();
            grpBookingCart.SuspendLayout();
            pnlPaymentMethod.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // btnMainMenu
            // 
            btnMainMenu.Location = new Point(1030, 15);
            btnMainMenu.Name = "btnMainMenu";
            btnMainMenu.Size = new Size(140, 44);
            btnMainMenu.TabIndex = 0;
            btnMainMenu.Text = "Main Menu";
            btnMainMenu.UseVisualStyleBackColor = true;
            btnMainMenu.Click += btnMainMenu_Click;
            // 
            // btnSelectFlight
            // 
            btnSelectFlight.Location = new Point(713, 240);
            btnSelectFlight.Name = "btnSelectFlight";
            btnSelectFlight.Size = new Size(175, 31);
            btnSelectFlight.TabIndex = 10;
            btnSelectFlight.Text = "Select Flight";
            btnSelectFlight.UseVisualStyleBackColor = true;
            btnSelectFlight.Click += btnSelectFlight_Click;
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
            grpUser.Controls.Add(lblUserIdOut);
            grpUser.Controls.Add(lblUserNameOut);
            grpUser.Controls.Add(lblUserEmailOut);
            grpUser.Controls.Add(lblUserPhoneOut);
            grpUser.Location = new Point(12, 15);
            grpUser.Name = "grpUser";
            grpUser.Size = new Size(500, 132);
            grpUser.TabIndex = 1;
            grpUser.TabStop = false;
            grpUser.Text = "User";
            // 
            // btnConfirmUser
            // 
            btnConfirmUser.Location = new Point(305, 18);
            btnConfirmUser.Name = "btnConfirmUser";
            btnConfirmUser.Size = new Size(175, 31);
            btnConfirmUser.TabIndex = 10;
            btnConfirmUser.Text = "Confirm / Register";
            btnConfirmUser.UseVisualStyleBackColor = true;
            btnConfirmUser.Click += btnConfirmUser_Click;
            // 
            // txtUserPhone
            // 
            txtUserPhone.Location = new Point(305, 88);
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
            txtUserName.Location = new Point(82, 52);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(398, 27);
            txtUserName.TabIndex = 5;
            txtUserName.Visible = false;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(17, 56);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(52, 20);
            lblUserName.TabIndex = 4;
            lblUserName.Text = "Name:";
            lblUserName.Visible = false;
            // 
            // txtUserId
            // 
            txtUserId.Location = new Point(82, 52);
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
            rdoExistingUser.Name = "rdoExistingUser";
            rdoExistingUser.Size = new Size(114, 24);
            rdoExistingUser.TabIndex = 0;
            rdoExistingUser.TabStop = true;
            rdoExistingUser.Text = "Existing User";
            rdoExistingUser.UseVisualStyleBackColor = true;
            // 
            // lblUserIdOut
            // 
            lblUserIdOut.AutoSize = true;
            lblUserIdOut.Location = new Point(82, 56);
            lblUserIdOut.Name = "lblUserIdOut";
            lblUserIdOut.Size = new Size(21, 20);
            lblUserIdOut.TabIndex = 2;
            lblUserIdOut.Text = "--";
            lblUserIdOut.Visible = false;
            // 
            // lblUserNameOut
            // 
            lblUserNameOut.AutoSize = true;
            lblUserNameOut.Location = new Point(305, 56);
            lblUserNameOut.Name = "lblUserNameOut";
            lblUserNameOut.Size = new Size(21, 20);
            lblUserNameOut.TabIndex = 2;
            lblUserNameOut.Text = "--";
            lblUserNameOut.Visible = false;
            // 
            // lblUserEmailOut
            // 
            lblUserEmailOut.AutoSize = true;
            lblUserEmailOut.Location = new Point(82, 91);
            lblUserEmailOut.Name = "lblUserEmailOut";
            lblUserEmailOut.Size = new Size(21, 20);
            lblUserEmailOut.TabIndex = 2;
            lblUserEmailOut.Text = "--";
            lblUserEmailOut.Visible = false;
            // 
            // lblUserPhoneOut
            // 
            lblUserPhoneOut.AutoSize = true;
            lblUserPhoneOut.Location = new Point(305, 91);
            lblUserPhoneOut.Name = "lblUserPhoneOut";
            lblUserPhoneOut.Size = new Size(21, 20);
            lblUserPhoneOut.TabIndex = 2;
            lblUserPhoneOut.Text = "--";
            lblUserPhoneOut.Visible = false;
            // 
            // grpFlightSelection
            // 
            grpFlightSelection.Controls.Add(lblBusinessPriceOut);
            grpFlightSelection.Controls.Add(lblEconomyPriceOut);
            grpFlightSelection.Controls.Add(lblArrivalOut);
            grpFlightSelection.Controls.Add(lblDepartureOut);
            grpFlightSelection.Controls.Add(lblDestinationOut);
            grpFlightSelection.Controls.Add(lblOriginOut);
            grpFlightSelection.Controls.Add(lblFlightIdOut);
            grpFlightSelection.Controls.Add(dgvScheduledFlights);
            grpFlightSelection.Controls.Add(btnSelectFlight);
            grpFlightSelection.Location = new Point(12, 155);
            grpFlightSelection.Name = "grpFlightSelection";
            grpFlightSelection.Size = new Size(894, 300);
            grpFlightSelection.TabIndex = 2;
            grpFlightSelection.TabStop = false;
            grpFlightSelection.Text = "Available Flights";
            // 
            // lblBusinessPriceOut
            // 
            lblBusinessPriceOut.AutoSize = true;
            lblBusinessPriceOut.Location = new Point(10, 180);
            lblBusinessPriceOut.Name = "lblBusinessPriceOut";
            lblBusinessPriceOut.Size = new Size(21, 20);
            lblBusinessPriceOut.TabIndex = 17;
            lblBusinessPriceOut.Text = "--";
            lblBusinessPriceOut.Visible = false;
            // 
            // lblEconomyPriceOut
            // 
            lblEconomyPriceOut.AutoSize = true;
            lblEconomyPriceOut.Location = new Point(10, 155);
            lblEconomyPriceOut.Name = "lblEconomyPriceOut";
            lblEconomyPriceOut.Size = new Size(21, 20);
            lblEconomyPriceOut.TabIndex = 16;
            lblEconomyPriceOut.Text = "--";
            lblEconomyPriceOut.Visible = false;
            // 
            // lblArrivalOut
            // 
            lblArrivalOut.AutoSize = true;
            lblArrivalOut.Location = new Point(10, 130);
            lblArrivalOut.Name = "lblArrivalOut";
            lblArrivalOut.Size = new Size(21, 20);
            lblArrivalOut.TabIndex = 15;
            lblArrivalOut.Text = "--";
            lblArrivalOut.Visible = false;
            // 
            // lblDepartureOut
            // 
            lblDepartureOut.AutoSize = true;
            lblDepartureOut.Location = new Point(10, 105);
            lblDepartureOut.Name = "lblDepartureOut";
            lblDepartureOut.Size = new Size(21, 20);
            lblDepartureOut.TabIndex = 14;
            lblDepartureOut.Text = "--";
            lblDepartureOut.Visible = false;
            // 
            // lblDestinationOut
            // 
            lblDestinationOut.AutoSize = true;
            lblDestinationOut.Location = new Point(10, 80);
            lblDestinationOut.Name = "lblDestinationOut";
            lblDestinationOut.Size = new Size(21, 20);
            lblDestinationOut.TabIndex = 13;
            lblDestinationOut.Text = "--";
            lblDestinationOut.Visible = false;
            // 
            // lblOriginOut
            // 
            lblOriginOut.AutoSize = true;
            lblOriginOut.Location = new Point(10, 55);
            lblOriginOut.Name = "lblOriginOut";
            lblOriginOut.Size = new Size(21, 20);
            lblOriginOut.TabIndex = 12;
            lblOriginOut.Text = "--";
            lblOriginOut.Visible = false;
            // 
            // lblFlightIdOut
            // 
            lblFlightIdOut.AutoSize = true;
            lblFlightIdOut.Location = new Point(10, 30);
            lblFlightIdOut.Name = "lblFlightIdOut";
            lblFlightIdOut.Size = new Size(21, 20);
            lblFlightIdOut.TabIndex = 11;
            lblFlightIdOut.Text = "--";
            lblFlightIdOut.Visible = false;
            // 
            // dgvScheduledFlights
            // 
            dgvScheduledFlights.AllowUserToAddRows = false;
            dgvScheduledFlights.AllowUserToDeleteRows = false;
            dgvScheduledFlights.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvScheduledFlights.Columns.AddRange(new DataGridViewColumn[] { colFlightId, colOrigin, colDestination, colDepartureTime, colArrivalTime, colAvailableSeats, colEconomyPrice, colBusinessPrice });
            dgvScheduledFlights.Location = new Point(10, 31);
            dgvScheduledFlights.Name = "dgvScheduledFlights";
            dgvScheduledFlights.ReadOnly = true;
            dgvScheduledFlights.RowHeadersVisible = false;
            dgvScheduledFlights.RowHeadersWidth = 51;
            dgvScheduledFlights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvScheduledFlights.Size = new Size(880, 200);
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
            // colDepartureTime
            // 
            colDepartureTime.HeaderText = "DepartureTime";
            colDepartureTime.MinimumWidth = 6;
            colDepartureTime.Name = "colDepartureTime";
            colDepartureTime.ReadOnly = true;
            colDepartureTime.Width = 155;
            // 
            // colArrivalTime
            // 
            colArrivalTime.HeaderText = "ArrivalTime";
            colArrivalTime.MinimumWidth = 6;
            colArrivalTime.Name = "colArrivalTime";
            colArrivalTime.ReadOnly = true;
            colArrivalTime.Width = 155;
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
            // colPlane
            // 
            colPlane.MinimumWidth = 6;
            colPlane.Name = "colPlane";
            colPlane.Width = 125;
            // 
            // InstructionLabel
            // 
            InstructionLabel.AutoSize = true;
            InstructionLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline);
            InstructionLabel.ForeColor = Color.Blue;
            InstructionLabel.Location = new Point(-120, 276);
            InstructionLabel.Name = "InstructionLabel";
            InstructionLabel.Size = new Size(332, 20);
            InstructionLabel.TabIndex = 6;
            InstructionLabel.Text = "Choose a User to continue the TIcket Booking";
            // 
            // grpPassengerVerification
            // 
            grpPassengerVerification.Controls.Add(btnAddPassenger);
            grpPassengerVerification.Controls.Add(txtPassportNumber);
            grpPassengerVerification.Controls.Add(lblPassportNumber);
            grpPassengerVerification.Location = new Point(12, 365);
            grpPassengerVerification.Name = "grpPassengerVerification";
            grpPassengerVerification.Size = new Size(500, 138);
            grpPassengerVerification.TabIndex = 3;
            grpPassengerVerification.TabStop = false;
            grpPassengerVerification.Text = "Add Passengers";
            // 
            // btnAddPassenger
            // 
            btnAddPassenger.Location = new Point(365, 38);
            btnAddPassenger.Name = "btnAddPassenger";
            btnAddPassenger.Size = new Size(115, 32);
            btnAddPassenger.TabIndex = 2;
            btnAddPassenger.Text = "Add";
            btnAddPassenger.UseVisualStyleBackColor = true;
            btnAddPassenger.Click += btnAddPassenger_Click;
            // 
            // txtPassportNumber
            // 
            txtPassportNumber.Location = new Point(175, 40);
            txtPassportNumber.Name = "txtPassportNumber";
            txtPassportNumber.Size = new Size(175, 27);
            txtPassportNumber.TabIndex = 1;
            // 
            // lblPassportNumber
            // 
            lblPassportNumber.AutoSize = true;
            lblPassportNumber.Location = new Point(77, 44);
            lblPassportNumber.Name = "lblPassportNumber";
            lblPassportNumber.Size = new Size(88, 20);
            lblPassportNumber.TabIndex = 0;
            lblPassportNumber.Text = "National ID:";
            // 
            // grpSeatAssignment
            // 
            grpSeatAssignment.Controls.Add(pnlSeatGrid);
            grpSeatAssignment.Controls.Add(lblSeatLegend);
            grpSeatAssignment.Location = new Point(530, 69);
            grpSeatAssignment.Name = "grpSeatAssignment";
            grpSeatAssignment.Size = new Size(640, 508);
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
            pnlSeatGrid.Name = "pnlSeatGrid";
            pnlSeatGrid.Size = new Size(600, 416);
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
            grpBookingCart.Controls.Add(pnlPaymentMethod);
            grpBookingCart.Controls.Add(btnContinueToPayment);
            grpBookingCart.Controls.Add(lblTotalPrice);
            grpBookingCart.Controls.Add(btnModifySeat);
            grpBookingCart.Controls.Add(btnRemoveFromCart);
            grpBookingCart.Controls.Add(dgvCart);
            grpBookingCart.Location = new Point(12, 568);
            grpBookingCart.Name = "grpBookingCart";
            grpBookingCart.Size = new Size(1158, 288);
            grpBookingCart.TabIndex = 5;
            grpBookingCart.TabStop = false;
            grpBookingCart.Text = "Booking Cart";
            // 
            // pnlPaymentMethod
            // 
            pnlPaymentMethod.Controls.Add(rdoCreditCard);
            pnlPaymentMethod.Controls.Add(rdoCash);
            pnlPaymentMethod.Location = new Point(925, 185);
            pnlPaymentMethod.Name = "pnlPaymentMethod";
            pnlPaymentMethod.Size = new Size(210, 65);
            pnlPaymentMethod.TabIndex = 6;
            pnlPaymentMethod.Visible = false;
            // 
            // rdoCreditCard
            // 
            rdoCreditCard.AutoSize = true;
            rdoCreditCard.Location = new Point(10, 35);
            rdoCreditCard.Name = "rdoCreditCard";
            rdoCreditCard.Size = new Size(105, 24);
            rdoCreditCard.TabIndex = 1;
            rdoCreditCard.Text = "Credit Card";
            rdoCreditCard.UseVisualStyleBackColor = true;
            // 
            // rdoCash
            // 
            rdoCash.AutoSize = true;
            rdoCash.Checked = true;
            rdoCash.Location = new Point(10, 10);
            rdoCash.Name = "rdoCash";
            rdoCash.Size = new Size(61, 24);
            rdoCash.TabIndex = 0;
            rdoCash.TabStop = true;
            rdoCash.Text = "Cash";
            rdoCash.UseVisualStyleBackColor = true;
            // 
            // btnContinueToPayment
            // 
            btnContinueToPayment.BackColor = Color.LightGreen;
            btnContinueToPayment.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnContinueToPayment.Location = new Point(925, 100);
            btnContinueToPayment.Name = "btnContinueToPayment";
            btnContinueToPayment.Size = new Size(210, 75);
            btnContinueToPayment.TabIndex = 4;
            btnContinueToPayment.Text = "Confirm Payment";
            btnContinueToPayment.UseVisualStyleBackColor = false;
            btnContinueToPayment.Click += btnContinueToPayment_Click;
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
            btnModifySeat.Name = "btnModifySeat";
            btnModifySeat.Size = new Size(160, 44);
            btnModifySeat.TabIndex = 2;
            btnModifySeat.Text = "Modify Seat";
            btnModifySeat.UseVisualStyleBackColor = true;
            btnModifySeat.Click += btnModifySeat_Click;
            // 
            // btnRemoveFromCart
            // 
            btnRemoveFromCart.Location = new Point(715, 38);
            btnRemoveFromCart.Name = "btnRemoveFromCart";
            btnRemoveFromCart.Size = new Size(160, 44);
            btnRemoveFromCart.TabIndex = 1;
            btnRemoveFromCart.Text = "Remove Passenger";
            btnRemoveFromCart.UseVisualStyleBackColor = true;
            btnRemoveFromCart.Click += btnRemoveFromCart_Click;
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { colCartPassengerName, colCartPassportNumber, colCartSeatNumber, colCartSeatClass, colCartPrice });
            dgvCart.Location = new Point(15, 38);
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
            // colCartPassportNumber
            // 
            colCartPassportNumber.HeaderText = "Passport";
            colCartPassportNumber.MinimumWidth = 6;
            colCartPassportNumber.Name = "colCartPassportNumber";
            colCartPassportNumber.ReadOnly = true;
            colCartPassportNumber.Width = 110;
            // 
            // colCartSeatNumber
            // 
            colCartSeatNumber.HeaderText = "Seat";
            colCartSeatNumber.MinimumWidth = 6;
            colCartSeatNumber.Name = "colCartSeatNumber";
            colCartSeatNumber.ReadOnly = true;
            colCartSeatNumber.Width = 70;
            // 
            // colCartSeatClass
            // 
            colCartSeatClass.HeaderText = "Class";
            colCartSeatClass.MinimumWidth = 6;
            colCartSeatClass.Name = "colCartSeatClass";
            colCartSeatClass.ReadOnly = true;
            colCartSeatClass.Width = 125;
            // 
            // colCartPrice
            // 
            colCartPrice.HeaderText = "Price";
            colCartPrice.MinimumWidth = 6;
            colCartPrice.Name = "colCartPrice";
            colCartPrice.ReadOnly = true;
            colCartPrice.Width = 80;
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
            Controls.Add(InstructionLabel);
            Name = "TicketBooking";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ticket Booking Form";
            grpUser.ResumeLayout(false);
            grpUser.PerformLayout();
            grpFlightSelection.ResumeLayout(false);
            grpFlightSelection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvScheduledFlights).EndInit();
            grpPassengerVerification.ResumeLayout(false);
            grpPassengerVerification.PerformLayout();
            grpSeatAssignment.ResumeLayout(false);
            grpSeatAssignment.PerformLayout();
            grpBookingCart.ResumeLayout(false);
            grpBookingCart.PerformLayout();
            pnlPaymentMethod.ResumeLayout(false);
            pnlPaymentMethod.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();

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