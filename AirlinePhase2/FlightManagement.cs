using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace AirlinePhase2
{
    public partial class FlightManagement : Form
    {
        private MainMenu mainMenu;
        string conStr = @"Data Source=.;Initial Catalog=AirlineDB;Integrated Security=True";
        int selectedFlightId = -1;

        public FlightManagement()
        {
            InitializeComponent();

            txtSearch.TextChanged += txtSearch_TextChanged;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            dgvFlights.CellClick += dgvFlights_CellClick;
            btnMainMenu.Click += btnMainMenu_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnSchedule.Click += btnSchedule_Click;

            txtSearch.Enter += (s, e) =>
            {
                if (txtSearch.Text == "Search Flight ID...")
                    txtSearch.Text = "";
            };
        }

        private void Form5_Load_1(object sender, EventArgs e)
        {
            AutoDelayCheck();
            LoadFlights();
            cmbStatus.SelectedIndex = -1;

            dgvFlights.ReadOnly = true;
            dgvFlights.AllowUserToAddRows = false;
            dgvFlights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFlights.MultiSelect = false;
            dgvFlights.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            pnlSeatMap.AutoScroll = true;
        }


        //==========================================
        // LOAD ALL FLIGHTS
        //==========================================
        private void LoadFlights()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"SELECT Flight_Id, Departure_Time, Arrival_Time, Origin, Destination, Plane_id, Status
                                 FROM Flights
                                 ORDER BY Departure_Time DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvFlights.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    dgvFlights.Rows.Add(
                        row["Flight_Id"],
                        Convert.ToDateTime(row["Departure_Time"]),
                        Convert.ToDateTime(row["Arrival_Time"]),
                        row["Origin"],
                        row["Destination"],
                        row["Plane_id"],
                        row["Status"]
                    );
                }
            }
        }

        //==========================================
        // SEARCH BY FLIGHT ID
        //==========================================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"SELECT Flight_Id, Departure_Time, Arrival_Time, Origin, Destination, Plane_id, Status
                                 FROM Flights
                                 WHERE CAST(Flight_Id AS VARCHAR) LIKE @id
                                 ORDER BY Departure_Time DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@id", "%" + txtSearch.Text + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvFlights.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    dgvFlights.Rows.Add(
                        row["Flight_Id"],
                        Convert.ToDateTime(row["Departure_Time"]),
                        Convert.ToDateTime(row["Arrival_Time"]),
                        row["Origin"],
                        row["Destination"],
                        row["Plane_id"],
                        row["Status"]
                    );
                }
            }
        }

        //==========================================
        // FILTER BY STATUS
        //==========================================
        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedIndex == -1)
            {
                LoadFlights();
                return;
            }

            using (SqlConnection con = new SqlConnection(conStr))
            {
                string query = @"SELECT Flight_Id, Departure_Time, Arrival_Time, Origin, Destination, Plane_id, Status
                                 FROM Flights
                                 WHERE Status = @st
                                 ORDER BY Departure_Time DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@st", cmbStatus.Text);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvFlights.Rows.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    dgvFlights.Rows.Add(
                        row["Flight_Id"],
                        Convert.ToDateTime(row["Departure_Time"]),
                        Convert.ToDateTime(row["Arrival_Time"]),
                        row["Origin"],
                        row["Destination"],
                        row["Plane_id"],
                        row["Status"]
                    );
                }
            }
        }

        //==========================================
        // WHEN SELECT FLIGHT
        //==========================================
        private void dgvFlights_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvFlights.Rows[e.RowIndex];

                selectedFlightId = Convert.ToInt32(row.Cells[0].Value);

                txtOrigin.Text = row.Cells[3].Value.ToString();
                txtDest.Text = row.Cells[4].Value.ToString();
                dtpDeparture.Value = Convert.ToDateTime(row.Cells[1].Value);
                dtpArrival.Value = Convert.ToDateTime(row.Cells[2].Value);

                DrawSeatMap(selectedFlightId);
            }
        }

        //==========================================
        // MAIN MENU BUTTON
        //==========================================
        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            if (mainMenu != null)
            {
                mainMenu.Show();
            }
            this.Hide();
        }
        //==========================================
        // UPDATE FLIGHT
        //==========================================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedFlightId == -1)
            {
                MessageBox.Show("Select a flight first.");
                return;
            }

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                string status = "";

                SqlCommand check = new SqlCommand("SELECT Status FROM Flights WHERE Flight_Id=@id", con);
                check.Parameters.AddWithValue("@id", selectedFlightId);
                status = check.ExecuteScalar().ToString();

                if (status != "Scheduled" && status != "Delayed")
                {
                    MessageBox.Show("Only Scheduled or Delayed flights can be modified.");
                    return;
                }

                string updateFlight = @"UPDATE Flights
                                       SET Departure_Time=@dep,
                                           Arrival_Time=@arr
                                       WHERE Flight_Id=@id";

                SqlCommand cmd = new SqlCommand(updateFlight, con);
                cmd.Parameters.AddWithValue("@dep", dtpDeparture.Value);
                cmd.Parameters.AddWithValue("@arr", dtpArrival.Value);
                cmd.Parameters.AddWithValue("@id", selectedFlightId);
                cmd.ExecuteNonQuery();

                // Update Pilot Mapping
                if (txtModifyPilot.Text != "")
                {
                    SqlCommand delPilot = new SqlCommand("DELETE FROM Flight_Pilot_Map WHERE Flight_Id=@id", con);
                    delPilot.Parameters.AddWithValue("@id", selectedFlightId);
                    delPilot.ExecuteNonQuery();

                    SqlCommand addPilot = new SqlCommand("INSERT INTO Flight_Pilot_Map VALUES(@p,@f)", con);
                    addPilot.Parameters.AddWithValue("@p", txtModifyPilot.Text);
                    addPilot.Parameters.AddWithValue("@f", selectedFlightId);
                    addPilot.ExecuteNonQuery();
                }

                // Update Attendant Mapping
                if (txtModifyAttendant.Text != "")
                {
                    SqlCommand delAtt = new SqlCommand("DELETE FROM Flight_Attendant_Map WHERE Flight_Id=@id", con);
                    delAtt.Parameters.AddWithValue("@id", selectedFlightId);
                    delAtt.ExecuteNonQuery();

                    SqlCommand addAtt = new SqlCommand("INSERT INTO Flight_Attendant_Map VALUES(@a,@f)", con);
                    addAtt.Parameters.AddWithValue("@a", txtModifyAttendant.Text);
                    addAtt.Parameters.AddWithValue("@f", selectedFlightId);
                    addAtt.ExecuteNonQuery();
                }

                MessageBox.Show("Flight updated successfully.");
                LoadFlights();
            }
        }

        //==========================================
        // DELETE FLIGHT
        //==========================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedFlightId == -1)
            {
                MessageBox.Show("Select a flight first.");
                return;
            }

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                string status = "";

                SqlCommand check = new SqlCommand("SELECT Status FROM Flights WHERE Flight_Id=@id", con);
                check.Parameters.AddWithValue("@id", selectedFlightId);
                status = check.ExecuteScalar().ToString();

                if (status != "Scheduled" && status != "Delayed")
                {
                    MessageBox.Show("Only Scheduled or Delayed flights can be deleted.");
                    return;
                }

                SqlCommand c1 = new SqlCommand("DELETE FROM Flight_Pilot_Map WHERE Flight_Id=@id", con);
                c1.Parameters.AddWithValue("@id", selectedFlightId);
                c1.ExecuteNonQuery();

                SqlCommand c2 = new SqlCommand("DELETE FROM Flight_Attendant_Map WHERE Flight_Id=@id", con);
                c2.Parameters.AddWithValue("@id", selectedFlightId);
                c2.ExecuteNonQuery();

                SqlCommand c3 = new SqlCommand("DELETE FROM Tickets WHERE Flight_Id=@id", con);
                c3.Parameters.AddWithValue("@id", selectedFlightId);
                c3.ExecuteNonQuery();

                SqlCommand c4 = new SqlCommand("DELETE FROM Flights WHERE Flight_Id=@id", con);
                c4.Parameters.AddWithValue("@id", selectedFlightId);
                c4.ExecuteNonQuery();

                MessageBox.Show("Flight deleted successfully.");
                LoadFlights();
                pnlSeatMap.Controls.Clear();
            }
        }

        //==========================================
        // AUTO DELAY CHECK
        //==========================================
        private void AutoDelayCheck()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                string q = @"UPDATE Flights
                             SET Status='Delayed'
                             WHERE Flight_Id IN
                             (
                                SELECT F.Flight_Id
                                FROM Flights F
                                LEFT JOIN Planes P ON F.Plane_id = P.Plane_id
                                LEFT JOIN Flight_Pilot_Map FP ON F.Flight_Id = FP.Flight_Id
                                LEFT JOIN Pilots PI ON FP.Pilot_Id = PI.Pilot_Id
                                LEFT JOIN Flight_Attendant_Map FA ON F.Flight_Id = FA.Flight_Id
                                LEFT JOIN Flight_Attendants AT ON FA.Flight_Att_Id = AT.Flight_Att_Id
                                WHERE P.Plane_id IS NULL
                                   OR PI.Pilot_Id IS NULL
                                   OR AT.Flight_Att_Id IS NULL
                             )";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.ExecuteNonQuery();
            }
        }
        //==========================================
        // CHECK IF RESOURCE AVAILABLE
        //==========================================
        private bool IsResourceBusy(string tableName, string fieldName, int resourceId, DateTime newDep, DateTime newArr)
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                string query = "";

                if (tableName == "Flights")
                {
                    query = @"SELECT COUNT(*) FROM Flights
                              WHERE Plane_id=@id
                              AND (@newDep < Arrival_Time AND @newArr > Departure_Time)";
                }
                else if (tableName == "Flight_Pilot_Map")
                {
                    query = @"SELECT COUNT(*) 
                              FROM Flight_Pilot_Map FP
                              JOIN Flights F ON FP.Flight_Id = F.Flight_Id
                              WHERE FP.Pilot_Id=@id
                              AND (@newDep < F.Arrival_Time AND @newArr > F.Departure_Time)";
                }
                else
                {
                    query = @"SELECT COUNT(*) 
                              FROM Flight_Attendant_Map FA
                              JOIN Flights F ON FA.Flight_Id = F.Flight_Id
                              WHERE FA.Flight_Att_Id=@id
                              AND (@newDep < F.Arrival_Time AND @newArr > F.Departure_Time)";
                }

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", resourceId);
                cmd.Parameters.AddWithValue("@newDep", newDep);
                cmd.Parameters.AddWithValue("@newArr", newArr);

                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }

        //==========================================
        // GENERATE NEW FLIGHT ID
        //==========================================
        private int GenerateFlightId()
        {
            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(Flight_Id),1000)+1 FROM Flights", con);
                return (int)cmd.ExecuteScalar();
            }
        }

        //==========================================
        // SCHEDULE NEW FLIGHT
        //==========================================
        private void btnSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                int planeId = Convert.ToInt32(txtNewPlane.Text);
                int pilotId = Convert.ToInt32(txtNewPilot.Text);
                int attId = Convert.ToInt32(txtNewAttendant.Text);

                DateTime dep = dtpNewDeparture.Value;
                DateTime arr = dtpNewArrival.Value;

                if (dep >= arr)
                {
                    MessageBox.Show("Arrival must be after departure.");
                    return;
                }

                if (IsResourceBusy("Flights", "Plane_id", planeId, dep, arr))
                {
                    MessageBox.Show("Plane is busy in this period.");
                    return;
                }

                if (IsResourceBusy("Flight_Pilot_Map", "Pilot_Id", pilotId, dep, arr))
                {
                    MessageBox.Show("Pilot is busy in this period.");
                    return;
                }

                if (IsResourceBusy("Flight_Attendant_Map", "Flight_Att_Id", attId, dep, arr))
                {
                    MessageBox.Show("Attendant is busy in this period.");
                    return;
                }

                int newFlightId = GenerateFlightId();

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    string insertFlight = @"INSERT INTO Flights
                                            VALUES(@id,@dep,@arr,@or,@des,'Scheduled',@plane)";

                    SqlCommand cmd1 = new SqlCommand(insertFlight, con);
                    cmd1.Parameters.AddWithValue("@id", newFlightId);
                    cmd1.Parameters.AddWithValue("@dep", dep);
                    cmd1.Parameters.AddWithValue("@arr", arr);
                    cmd1.Parameters.AddWithValue("@or", txtNewOrigin.Text);
                    cmd1.Parameters.AddWithValue("@des", txtNewDest.Text);
                    cmd1.Parameters.AddWithValue("@plane", planeId);
                    cmd1.ExecuteNonQuery();

                    SqlCommand cmd2 = new SqlCommand("INSERT INTO Flight_Pilot_Map VALUES(@p,@f)", con);
                    cmd2.Parameters.AddWithValue("@p", pilotId);
                    cmd2.Parameters.AddWithValue("@f", newFlightId);
                    cmd2.ExecuteNonQuery();

                    SqlCommand cmd3 = new SqlCommand("INSERT INTO Flight_Attendant_Map VALUES(@a,@f)", con);
                    cmd3.Parameters.AddWithValue("@a", attId);
                    cmd3.Parameters.AddWithValue("@f", newFlightId);
                    cmd3.ExecuteNonQuery();

                    MessageBox.Show("Flight scheduled successfully.");
                }

                LoadFlights();
            }
            catch
            {
                MessageBox.Show("Please enter valid IDs.");
            }
        }
        //==========================================
        // DRAW DYNAMIC SEAT MAP
        //==========================================
        private void DrawSeatMap(int flightId)
        {
            pnlSeatMap.Controls.Clear();

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                SqlCommand planeCmd = new SqlCommand("SELECT Plane_id FROM Flights WHERE Flight_Id=@f", con);
                planeCmd.Parameters.AddWithValue("@f", flightId);
                int planeId = Convert.ToInt32(planeCmd.ExecuteScalar());

                string q = @"SELECT S.Seat_Id, S.Seat_Number, S.Class,
                            CASE WHEN T.Seat_Id IS NULL THEN 0 ELSE 1 END AS Occupied
                            FROM Seats S
                            LEFT JOIN Tickets T ON S.Seat_Id = T.Seat_Id AND T.Flight_Id=@f
                            WHERE S.Plane_id=@p
                            ORDER BY S.Seat_Id";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@f", flightId);
                cmd.Parameters.AddWithValue("@p", planeId);

                SqlDataReader dr = cmd.ExecuteReader();

                int x = 10;
                int y = 10;
                int count = 0;

                while (dr.Read())
                {
                    Button seat = new Button();
                    seat.Width = 45;
                    seat.Height = 35;
                    seat.Text = dr["Seat_Number"].ToString();
                    seat.Tag = dr["Seat_Id"];

                    string seatClass = dr["Class"].ToString();
                    bool occupied = Convert.ToInt32(dr["Occupied"]) == 1;

                    if (occupied)
                        seat.BackColor = Color.Red;
                    else if (seatClass.Contains("Business") || seatClass.Contains("First"))
                        seat.BackColor = Color.MediumPurple;
                    else
                        seat.BackColor = Color.DodgerBlue;

                    seat.ForeColor = Color.White;

                    seat.Left = x;
                    seat.Top = y;

                    if (occupied)
                        seat.Click += OccupiedSeat_Click;

                    pnlSeatMap.Controls.Add(seat);

                    count++;

                    if (count % 4 == 0)
                    {
                        y += 45;
                        x = 10;
                    }
                    else
                    {
                        if (count % 2 == 0)
                            x += 90;
                        else
                            x += 50;
                    }
                }

                dr.Close();
            }
        }

        //==========================================
        // CLICK OCCUPIED SEAT
        //==========================================
        private void OccupiedSeat_Click(object sender, EventArgs e)
        {
            Button clickedSeat = (Button)sender;
            int seatId = Convert.ToInt32(clickedSeat.Tag);

            using (SqlConnection con = new SqlConnection(conStr))
            {
                con.Open();

                string q = @"SELECT P.Name, P.Passport_No, P.Phone_No,
                            U.Name AS UserName, U.Email
                            FROM Tickets T
                            JOIN Passengers P ON T.National_Id = P.National_Id
                            JOIN Users U ON T.User_ID = U.User_ID
                            WHERE T.Flight_Id=@f AND T.Seat_Id=@s";

                SqlCommand cmd = new SqlCommand(q, con);
                cmd.Parameters.AddWithValue("@f", selectedFlightId);
                cmd.Parameters.AddWithValue("@s", seatId);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    lblPassName.Text = "Passenger Name: " + dr["Name"].ToString();
                    lblPassPassport.Text = "Passport No: " + dr["Passport_No"].ToString();
                    lblPassPhone.Text = "Phone: " + dr["Phone_No"].ToString();
                    lblUserName.Text = "Booked By (User): " + dr["UserName"].ToString();
                    lblUserEmail.Text = "User Email: " + dr["Email"].ToString();
                }

                dr.Close();
            }
        }

        private void dgvFlights_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
