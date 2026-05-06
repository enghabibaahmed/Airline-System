using AirlinePhase2.Utils;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AirlinePhase2
{
    public partial class TicketBooking : Form
    {
        private MainMenu mainMenu;
        private int selectedFlightId = -1;
        private int selectedPlaneId = -1;
        private decimal economyPrice = 0;
        private decimal businessPrice = 0;
        private int selectedSeatId = -1;

        private List<CartItem> cartItems = new List<CartItem>();
        private List<int> preBookedSeatIds = new List<int>();

        // Variables to hold pending New User data until checkout
        private bool isPendingNewUser = false;
        private string pendingUserName = "";
        private string pendingUserEmail = "";
        private string pendingUserPhone = "";

        public class CartItem
        {
            public int SeatId { get; set; }
            public string SeatNumber { get; set; }
            public string SeatClass { get; set; }
            public string PassengerName { get; set; }
            public string PassportNumber { get; set; }
            public string NationalId { get; set; }
            public decimal Price { get; set; }
        }

        public class SeatTag
        {
            public int SeatId { get; set; }
            public string SeatNumber { get; set; }
            public string SeatClass { get; set; }
            public Color OriginalColor { get; set; }
        }

        public TicketBooking()
        {
            InitializeComponent();
            rdoExistingUser.CheckedChanged += RdoExistingUser_CheckedChanged;
            rdoNewUser.CheckedChanged += RdoNewUser_CheckedChanged;
            btnConfirmUser.Text = "Confirm";

            dgvCart.SelectionChanged += dgvCart_SelectionChanged;

            grpFlightSelection.Visible = false;
            grpPassengerVerification.Visible = false;
            grpBookingCart.Visible = false;
            grpSeatAssignment.Visible = false;
            InstructionLabel.Visible = true;

            grpUser.Location = new Point(341, 369);
            InstructionLabel.Location = new Point(341, 320);

            lblTotalPrice.Visible = false;
            btnContinueToPayment.Visible = false;
            pnlPaymentMethod.Visible = false;
        }

        public void SetMainMenuReference(MainMenu menu)
        {
            mainMenu = menu;
        }

        private void RdoExistingUser_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoExistingUser.Checked)
            {
                lblUserId.Visible = true;
                txtUserId.Visible = true;
                lblUserName.Visible = false;
                txtUserName.Visible = false;
                lblUserEmail.Visible = false;
                txtUserEmail.Visible = false;
                lblUserPhone.Visible = false;
                txtUserPhone.Visible = false;
                btnConfirmUser.Text = "Confirm";
                btnConfirmUser.Location = new Point(305, 18);
            }
        }

        private void RdoNewUser_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoNewUser.Checked)
            {
                // Hide the User ID fields for New Users
                lblUserId.Visible = false;
                txtUserId.Visible = false;

                lblUserName.Visible = true;
                txtUserName.Visible = true;
                lblUserEmail.Visible = true;
                txtUserEmail.Visible = true;
                lblUserPhone.Visible = true;
                txtUserPhone.Visible = true;
                btnConfirmUser.Text = "Register";
                btnConfirmUser.Location = new Point(305, 18);
            }
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            if (mainMenu != null)
            {
                ResetForm();
                mainMenu.Show();
            }
            this.Hide();
        }

        private void ResetForm()
        {
            rdoExistingUser.Checked = true;
            txtUserId.Clear();
            txtUserName.Clear();
            txtUserEmail.Clear();
            txtUserPhone.Clear();
            txtPassportNumber.Clear();

            dgvScheduledFlights.Rows.Clear();
            dgvCart.Rows.Clear();
            pnlSeatGrid.Controls.Clear();

            cartItems.Clear();
            preBookedSeatIds.Clear();
            selectedFlightId = -1;
            selectedPlaneId = -1;
            selectedSeatId = -1;
            economyPrice = 0m;
            businessPrice = 0m;

            // Reset pending user data
            isPendingNewUser = false;
            pendingUserName = "";
            pendingUserEmail = "";
            pendingUserPhone = "";

            grpFlightSelection.Visible = false;
            grpPassengerVerification.Visible = false;
            grpBookingCart.Visible = false;
            grpSeatAssignment.Visible = false;
            lblTotalPrice.Visible = false;
            btnContinueToPayment.Visible = false;
            pnlPaymentMethod.Visible = false;

            grpFlightSelection.Size = new Size(894, 300);
            grpFlightSelection.Location = new Point(12, 155);
            grpFlightSelection.Text = "Available Flights";

            dgvScheduledFlights.Visible = true;
            btnSelectFlight.Visible = true;

            lblFlightIdOut.Visible = false;
            lblOriginOut.Visible = false;
            lblDestinationOut.Visible = false;
            lblDepartureOut.Visible = false;
            lblArrivalOut.Visible = false;
            lblEconomyPriceOut.Visible = false;
            lblBusinessPriceOut.Visible = false;

            lblUserId.Visible = true;
            lblUserIdOut.Visible = false;
            txtUserId.Visible = true;

            lblUserName.Visible = false;
            lblUserNameOut.Visible = false;
            txtUserName.Visible = false;

            lblUserEmail.Visible = false;
            lblUserEmailOut.Visible = false;
            txtUserEmail.Visible = false;

            lblUserPhone.Visible = false;
            lblUserPhoneOut.Visible = false;
            txtUserPhone.Visible = false;

            btnConfirmUser.Visible = true;
            rdoNewUser.Visible = true;
            rdoExistingUser.Visible = true;

            grpUser.Location = new Point(341, 369);
            InstructionLabel.Visible = true;
            InstructionLabel.Location = new Point(341, 320);
            InstructionLabel.Text = "Choose a User to continue the Ticket Booking";
        }

        private void btnConfirmUser_Click(object sender, EventArgs e)
        {
            int UserId = 0;
            String UserEmail = "", UserName = "", UserPhone = "";

            if (rdoExistingUser.Checked)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(txtUserId.Text))
                    {
                        MessageBox.Show("Please enter a User ID.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    UserId = int.Parse(txtUserId.Text);

                    using (SqlConnection conn = DatabaseHelper.GetConnection())
                    {
                        conn.Open();
                        var cmd = new SqlCommand("SELECT User_ID, Name, Email, Phone_No FROM Users WHERE User_ID = @mid", conn);
                        cmd.Parameters.AddWithValue("@mid", UserId);

                        bool userFound = false;
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                userFound = true;
                                UserEmail = reader["Email"].ToString();
                                UserName = reader["Name"].ToString();
                                UserPhone = reader["Phone_No"].ToString();
                            }
                        }

                        if (!userFound)
                        {
                            MessageBox.Show("User not found in the database. Please check the ID or register as a New User.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }
                    isPendingNewUser = false; // Definitely an existing user
                }
                catch (FormatException)
                {
                    MessageBox.Show("User ID must be a number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                    return;
                }
            }
            else if (rdoNewUser.Checked)
            {
                try
                {
                    // Validation: User ID is NO LONGER required here!
                    if (string.IsNullOrWhiteSpace(txtUserName.Text) ||
                        string.IsNullOrWhiteSpace(txtUserEmail.Text) ||
                        string.IsNullOrWhiteSpace(txtUserPhone.Text))
                    {
                        MessageBox.Show("Please fill in all fields to register a new user.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    UserName = txtUserName.Text.Trim();
                    UserEmail = txtUserEmail.Text.Trim();
                    UserPhone = txtUserPhone.Text.Trim();

                    // Save data to be inserted LATER during checkout
                    isPendingNewUser = true;
                    pendingUserName = UserName;
                    pendingUserEmail = UserEmail;
                    pendingUserPhone = UserPhone;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            // Display "Auto" if it's a new user, otherwise display the ID
            lblUserIdOut.Text = isPendingNewUser ? "Auto" : UserId.ToString();
            lblUserNameOut.Text = UserName.ToString();
            lblUserEmailOut.Text = UserEmail.ToString();
            lblUserPhoneOut.Text = UserPhone.ToString();

            grpUser.Location = new Point(12, 15);

            grpFlightSelection.Visible = true;
            grpFlightSelection.Location = new Point(153, 369);

            InstructionLabel.Location = new Point(153, 320);
            InstructionLabel.Text = "Select your Flight and proceed with booking.";

            lblUserId.Visible = true;
            lblUserIdOut.Visible = true;
            txtUserId.Visible = false;

            lblUserName.Visible = true;
            lblUserNameOut.Visible = true;
            txtUserName.Visible = false;
            lblUserName.Location = new Point(250, 56);

            lblUserEmail.Visible = true;
            lblUserEmailOut.Visible = true;
            txtUserEmail.Visible = false;

            lblUserPhone.Visible = true;
            lblUserPhoneOut.Visible = true;
            txtUserPhone.Visible = false;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // Query dynamically calculates Total Seats on the Plane MINUS the Tickets already booked for this Flight
                    string flightQuery = @"
                        SELECT 
                            f.Flight_Id, 
                            f.Origin, 
                            f.Destination, 
                            f.Departure_Time, 
                            f.Arrival_Time, 
                            f.Base_Price,
                            (SELECT COUNT(*) FROM Seats s WHERE s.Plane_id = f.Plane_id) - (SELECT COUNT(*) FROM Tickets t WHERE t.Flight_Id = f.Flight_Id) AS AvailableSeats
                        FROM Flights f 
                        WHERE f.Status = 'Scheduled'";

                    var cmd = new SqlCommand(flightQuery, conn);

                    using (var reader = cmd.ExecuteReader())
                    {
                        dgvScheduledFlights.Rows.Clear();

                        while (reader.Read())
                        {
                            dgvScheduledFlights.Rows.Add(
                                reader["Flight_Id"],
                                reader["Origin"],
                                reader["Destination"],
                                reader["Departure_Time"],
                                reader["Arrival_Time"],
                                reader["AvailableSeats"], // Handled dynamically from the query
                                reader["Base_Price"],
                                Convert.ToDecimal(reader["Base_Price"]) * 2m
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading flights: " + ex.Message);
            }

            btnConfirmUser.Visible = false;
            rdoNewUser.Visible = false;
            rdoExistingUser.Visible = false;
        }

        private void btnSelectFlight_Click(object sender, EventArgs e)
        {
            if (dgvScheduledFlights.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a flight first.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dgvScheduledFlights.SelectedRows[0];

            selectedFlightId = Convert.ToInt32(selectedRow.Cells["colFlightId"].Value);
            economyPrice = Convert.ToDecimal(selectedRow.Cells["colEconomyPrice"].Value);
            businessPrice = Convert.ToDecimal(selectedRow.Cells["colBusinessPrice"].Value);

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT Plane_id FROM Flights WHERE Flight_Id = @flightId", conn);
                    cmd.Parameters.AddWithValue("@flightId", selectedFlightId);
                    var result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        selectedPlaneId = Convert.ToInt32(result);
                    }

                    preBookedSeatIds.Clear();
                    // Removed the Status check here
                    var cmdTickets = new SqlCommand("SELECT Seat_Id FROM Tickets WHERE Flight_Id = @flightId", conn);
                    cmdTickets.Parameters.AddWithValue("@flightId", selectedFlightId);
                    using (var reader = cmdTickets.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader["Seat_Id"] != DBNull.Value)
                            {
                                preBookedSeatIds.Add(Convert.ToInt32(reader["Seat_Id"]));
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving flight details: " + ex.Message);
                return;
            }

            dgvScheduledFlights.Visible = false;
            btnSelectFlight.Visible = false;

            lblFlightIdOut.Text = $"Flight ID: {selectedRow.Cells["colFlightId"].Value}";
            lblOriginOut.Text = $"Origin: {selectedRow.Cells["colOrigin"].Value}";
            lblDestinationOut.Text = $"Destination: {selectedRow.Cells["colDestination"].Value}";
            lblDepartureOut.Text = $"Departure: {selectedRow.Cells["colDepartureTime"].Value}";
            lblArrivalOut.Text = $"Arrival: {selectedRow.Cells["colArrivalTime"].Value}";
            lblEconomyPriceOut.Text = $"Economy Price: ${selectedRow.Cells["colEconomyPrice"].Value}";
            lblBusinessPriceOut.Text = $"Business Price: ${selectedRow.Cells["colBusinessPrice"].Value}";

            lblFlightIdOut.Visible = true;
            lblOriginOut.Visible = true;
            lblDestinationOut.Visible = true;
            lblDepartureOut.Visible = true;
            lblArrivalOut.Visible = true;
            lblEconomyPriceOut.Visible = true;
            lblBusinessPriceOut.Visible = true;

            grpFlightSelection.Location = new Point(12, 155);
            grpFlightSelection.Size = new Size(500, 200);
            grpFlightSelection.Text = "Selected Flight";

            grpPassengerVerification.Visible = true;
            grpPassengerVerification.Location = new Point(12, 365);
            grpSeatAssignment.Visible = true;
            grpBookingCart.Visible = true;

            LoadSeatsForPlane();

            InstructionLabel.Location = new Point(12, 320);
            InstructionLabel.Text = "Enter passenger passport number and select a seat to add to cart.";
        }

        private void LoadSeatsForPlane()
        {
            pnlSeatGrid.Controls.Clear();

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand(@"SELECT Seat_Id, Seat_Number, Class FROM Seats WHERE Plane_id = @planeId ORDER BY Seat_Number", conn);
                    cmd.Parameters.AddWithValue("@planeId", selectedPlaneId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        int posX = 5, posY = 5;
                        while (reader.Read())
                        {
                            int seatId = Convert.ToInt32(reader["Seat_Id"]);
                            string seatNumber = reader["Seat_Number"].ToString();
                            string seatClass = reader["Class"].ToString();

                            // Updated to just handle Business and Economy
                            Color origColor;
                            if (seatClass.Contains("Business"))
                                origColor = Color.Plum;
                            else
                                origColor = Color.LightBlue; // Defaults to Economy

                            Button seatBtn = new Button
                            {
                                Text = seatNumber,
                                Width = 40,
                                Height = 40,
                                Location = new Point(posX, posY),
                                Font = new Font("Arial", 8),
                                BackColor = origColor,
                                Tag = new SeatTag { SeatId = seatId, SeatNumber = seatNumber, SeatClass = seatClass, OriginalColor = origColor }
                            };

                            seatBtn.Click += SeatButton_Click;
                            pnlSeatGrid.Controls.Add(seatBtn);

                            posX += 50;
                            if (posX > 200)
                            {
                                posX = 5;
                                posY += 50;
                            }
                        }
                    }
                }
                UpdateSeatVisuals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading seats: " + ex.Message);
            }
        }

        private void SeatButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            SeatTag seatInfo = (SeatTag)btn.Tag;

            if (cartItems.Any(item => item.SeatId == seatInfo.SeatId) || preBookedSeatIds.Contains(seatInfo.SeatId))
            {
                MessageBox.Show("This seat is already occupied.", "Seat Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            selectedSeatId = seatInfo.SeatId;
            UpdateSeatVisuals();
        }

        private void btnAddPassenger_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassportNumber.Text))
            {
                MessageBox.Show("Please enter a passport number.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedSeatId == -1)
            {
                MessageBox.Show("Please select a seat first.", "Seat Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string passportNumber = txtPassportNumber.Text.Trim();

            if (cartItems.Any(item => item.PassportNumber == passportNumber))
            {
                MessageBox.Show("This passenger is already in the cart.", "Duplicate Passenger", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string passengerName = "", nationality = "", gender = "", phoneNumber = "", nationalId = "";

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    var cmd = new SqlCommand(@"SELECT National_Id, Name, Passport_No, Gender, Phone_No, Nationality FROM Passengers WHERE Passport_No = @passport", conn);
                    cmd.Parameters.AddWithValue("@passport", passportNumber);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            nationalId = reader["National_Id"].ToString();
                            passengerName = reader["Name"].ToString();
                            nationality = reader["Nationality"].ToString();
                            gender = reader["Gender"].ToString();
                            phoneNumber = reader["Phone_No"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("Passenger not found in the system.", "Passenger Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    // Removed the Status check here
                    var cmdCheck = new SqlCommand("SELECT COUNT(*) FROM Tickets WHERE National_Id = @natId AND Flight_Id = @flightId", conn);
                    cmdCheck.Parameters.AddWithValue("@natId", nationalId);
                    cmdCheck.Parameters.AddWithValue("@flightId", selectedFlightId);

                    int existingTickets = Convert.ToInt32(cmdCheck.ExecuteScalar());
                    if (existingTickets > 0)
                    {
                        MessageBox.Show("This passenger already has a ticket booked for this flight.", "Already Booked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                string seatNumber = "", seatClass = "";

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    var cmd = new SqlCommand(@"SELECT Seat_Number, Class FROM Seats WHERE Seat_Id = @seatId", conn);
                    cmd.Parameters.AddWithValue("@seatId", selectedSeatId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            seatNumber = reader["Seat_Number"].ToString();
                            seatClass = reader["Class"].ToString();
                        }
                    }
                }

                decimal price = seatClass.Contains("Business") ? businessPrice : economyPrice;

                CartItem item = new CartItem
                {
                    SeatId = selectedSeatId,
                    SeatNumber = seatNumber,
                    SeatClass = seatClass,
                    PassengerName = passengerName,
                    PassportNumber = passportNumber,
                    NationalId = nationalId,
                    Price = price
                };

                cartItems.Add(item);
                dgvCart.Rows.Add(passengerName, passportNumber, seatNumber, seatClass, $"${price}");

                UpdateTotalPrice();

                if (cartItems.Count > 0)
                {
                    lblTotalPrice.Visible = true;
                    btnContinueToPayment.Visible = true;
                    pnlPaymentMethod.Visible = true;
                }

                txtPassportNumber.Clear();
                selectedSeatId = -1;

                UpdateSeatVisuals();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding passenger: " + ex.Message);
            }
        }

        private void btnRemoveFromCart_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a passenger to remove.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rowIndex = dgvCart.SelectedRows[0].Index;
            if (rowIndex < cartItems.Count)
            {
                cartItems.RemoveAt(rowIndex);
                dgvCart.Rows.RemoveAt(rowIndex);
                UpdateTotalPrice();

                if (cartItems.Count == 0)
                {
                    lblTotalPrice.Visible = false;
                    btnContinueToPayment.Visible = false;
                    pnlPaymentMethod.Visible = false;
                }

                UpdateSeatVisuals();
            }
        }

        private void btnModifySeat_Click(object sender, EventArgs e)
        {
            if (dgvCart.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a passenger to modify.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int rowIndex = dgvCart.SelectedRows[0].Index;
            if (rowIndex < cartItems.Count)
            {
                var item = cartItems[rowIndex];
                txtPassportNumber.Text = item.PassportNumber;

                cartItems.RemoveAt(rowIndex);
                dgvCart.Rows.RemoveAt(rowIndex);
                UpdateTotalPrice();

                if (cartItems.Count == 0)
                {
                    lblTotalPrice.Visible = false;
                    btnContinueToPayment.Visible = false;
                    pnlPaymentMethod.Visible = false;
                }

                UpdateSeatVisuals();
            }
        }

        private void UpdateTotalPrice()
        {
            decimal total = cartItems.Sum(item => item.Price);
            lblTotalPrice.Text = $"Total Price: ${total:F2}";
        }

        private void dgvCart_SelectionChanged(object sender, EventArgs e)
        {
            UpdateSeatVisuals();
        }

        private void UpdateSeatVisuals()
        {
            string highlightedPassport = null;
            if (dgvCart.SelectedRows.Count > 0)
            {
                highlightedPassport = dgvCart.SelectedRows[0].Cells["colCartPassportNumber"].Value?.ToString();
            }

            int highlightedCartSeatId = -1;
            var highlightedItem = cartItems.FirstOrDefault(c => c.PassportNumber == highlightedPassport);
            if (highlightedItem != null)
            {
                highlightedCartSeatId = highlightedItem.SeatId;
            }

            foreach (Control ctrl in pnlSeatGrid.Controls)
            {
                if (ctrl is Button seatBtn && seatBtn.Tag is SeatTag seatInfo)
                {
                    bool isInCart = cartItems.Any(item => item.SeatId == seatInfo.SeatId);
                    bool isPreBooked = preBookedSeatIds.Contains(seatInfo.SeatId);

                    if (isInCart || isPreBooked)
                    {
                        seatBtn.BackColor = Color.LightGray;

                        if (isInCart && seatInfo.SeatId == highlightedCartSeatId)
                        {
                            seatBtn.FlatStyle = FlatStyle.Flat;
                            seatBtn.FlatAppearance.BorderColor = Color.Red;
                            seatBtn.FlatAppearance.BorderSize = 3;
                        }
                        else
                        {
                            seatBtn.FlatStyle = FlatStyle.Standard;
                        }
                    }
                    else
                    {
                        seatBtn.BackColor = seatInfo.OriginalColor;

                        if (seatInfo.SeatId == selectedSeatId)
                        {
                            seatBtn.FlatStyle = FlatStyle.Flat;
                            seatBtn.FlatAppearance.BorderColor = Color.Green;
                            seatBtn.FlatAppearance.BorderSize = 3;
                        }
                        else
                        {
                            seatBtn.FlatStyle = FlatStyle.Standard;
                        }
                    }
                }
            }
        }

        private void btnContinueToPayment_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0) return;

            string paymentMethod = rdoCash.Checked ? "Cash" : "Credit Card";
            int currentUserId = 0;

            // Only try to parse the label if it's NOT a pending new user
            if (!isPendingNewUser)
            {
                currentUserId = Convert.ToInt32(lblUserIdOut.Text);
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. If this is a brand new user, auto-generate ID and insert them FIRST
                            if (isPendingNewUser)
                            {
                                var cmdGetUserId = new SqlCommand("SELECT ISNULL(MAX(User_ID), 0) FROM Users", conn, transaction);
                                object resultUser = cmdGetUserId.ExecuteScalar();
                                currentUserId = Convert.ToInt32(resultUser) + 1; // Auto-increment the User_ID

                                var insertUserCmd = new SqlCommand("INSERT INTO Users (User_ID, Name, Email, Phone_No) VALUES (@id, @name, @email, @phone)", conn, transaction);
                                insertUserCmd.Parameters.AddWithValue("@id", currentUserId);
                                insertUserCmd.Parameters.AddWithValue("@name", pendingUserName);
                                insertUserCmd.Parameters.AddWithValue("@email", pendingUserEmail);
                                insertUserCmd.Parameters.AddWithValue("@phone", pendingUserPhone);

                                insertUserCmd.ExecuteNonQuery();

                                // Flag as false so they aren't inserted again if something loops
                                isPendingNewUser = false;
                            }

                            // 2. Process Tickets
                            int nextTicketId = 5001;
                            var cmdGetId = new SqlCommand("SELECT ISNULL(MAX(Ticket_ID), 5000) FROM Tickets", conn, transaction);
                            object result = cmdGetId.ExecuteScalar();
                            if (result != null && result != DBNull.Value)
                            {
                                nextTicketId = Convert.ToInt32(result) + 1;
                            }

                            foreach (var item in cartItems)
                            {
                                int baggageLimit = item.SeatClass.Contains("Business") ? 40 : 30;

                                // Removed 'Status' column from insert
                                string insertSql = @"
                                    INSERT INTO Tickets 
                                    (Ticket_ID, Price, Baggage_Limit, Payment_Date, Payment_Method, Flight_Id, Seat_Id, National_Id, User_ID) 
                                    VALUES 
                                    (@ticketId, @price, @baggage, @payDate, @payMethod, @flightId, @seatId, @nationalId, @userId)";

                                var cmdInsert = new SqlCommand(insertSql, conn, transaction);
                                cmdInsert.Parameters.AddWithValue("@ticketId", nextTicketId);
                                cmdInsert.Parameters.AddWithValue("@price", item.Price);
                                cmdInsert.Parameters.AddWithValue("@baggage", baggageLimit);
                                cmdInsert.Parameters.AddWithValue("@payDate", DateTime.Now);
                                cmdInsert.Parameters.AddWithValue("@payMethod", paymentMethod);
                                cmdInsert.Parameters.AddWithValue("@flightId", selectedFlightId);
                                cmdInsert.Parameters.AddWithValue("@seatId", item.SeatId);
                                cmdInsert.Parameters.AddWithValue("@nationalId", item.NationalId);
                                cmdInsert.Parameters.AddWithValue("@userId", currentUserId);

                                cmdInsert.ExecuteNonQuery();

                                nextTicketId++;
                            }

                            transaction.Commit();

                            MessageBox.Show($"Successfully booked {cartItems.Count} ticket(s)!", "Booking Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            ResetForm();
                            if (mainMenu != null) mainMenu.Show();
                            this.Hide();
                        }
                        catch (Exception innerEx)
                        {
                            transaction.Rollback();
                            throw new Exception("Transaction failed. No tickets were saved. Detail: " + innerEx.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing payment: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}