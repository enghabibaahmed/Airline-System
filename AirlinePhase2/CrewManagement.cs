using AirlinePhase2.Utils;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AirlinePhase2
{
    public partial class CrewManagement : Form
    {
        private Form mainMenu;

        public void SetMainMenuReference(Form menu)
        {
            mainMenu = menu;
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            this.Hide();
            mainMenu?.Show();
        }

        public CrewManagement()
        {
            InitializeComponent();
        }

        private void CrewManagement_Load(object sender, EventArgs e)
        {
            // Make sure grids auto-generate columns
            dgvPilotRoster.AutoGenerateColumns = true;
            dgvAttRoster.AutoGenerateColumns = true;
        }

        // ===================== VALIDATION HELPERS =====================

        private bool ValidatePilotFields()
        {
            if (string.IsNullOrWhiteSpace(txtPilotId.Text) ||
                string.IsNullOrWhiteSpace(txtPilotName.Text) ||
                string.IsNullOrWhiteSpace(txtPilotEmail.Text))
            {
                MessageBox.Show("Please fill in ALL Pilot fields (ID, Name, Email) before proceeding.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtPilotId.Text, out _))
            {
                MessageBox.Show("Pilot ID must be a valid number.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private bool ValidateAttendantFields()
        {
            if (string.IsNullOrWhiteSpace(txtAttId.Text) ||
                string.IsNullOrWhiteSpace(txtAttName.Text) ||
                string.IsNullOrWhiteSpace(txtAttEmail.Text))
            {
                MessageBox.Show("Please fill in ALL Attendant fields (ID, Name, Email) before proceeding.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtAttId.Text, out _))
            {
                MessageBox.Show("Attendant ID must be a valid number.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // ===================== PILOT FUNCTIONS =====================

        private void btnPilotSearch_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPilotId.Text, out int pilotId))
            {
                MessageBox.Show("Please enter a valid numeric Pilot ID before searching.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("SearchPilot", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@PilotID", pilotId);
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            txtPilotName.Text = reader["Name"].ToString();
                            txtPilotEmail.Text = reader["Email"].ToString();
                            reader.Close();
                            LoadPilotHistory(pilotId);
                        }
                        else
                        {
                            MessageBox.Show("Pilot not found.", "Not Found",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching pilot: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPilotAdd_Click(object sender, EventArgs e)
        {
            if (!ValidatePilotFields()) return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "INSERT INTO Pilots (Pilot_Id, Name, Email) VALUES (@Id, @Name, @Email)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", txtPilotId.Text.Trim());
                    cmd.Parameters.AddWithValue("@Name", txtPilotName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtPilotEmail.Text.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Pilot added successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding pilot: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPilotUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidatePilotFields()) return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "UPDATE Pilots SET Name = @Name, Email = @Email WHERE Pilot_Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", txtPilotId.Text.Trim());
                    cmd.Parameters.AddWithValue("@Name", txtPilotName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtPilotEmail.Text.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Pilot record updated.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating pilot: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPilotDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPilotId.Text, out _))
            {
                MessageBox.Show("Please enter a valid numeric Pilot ID before deleting.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this pilot?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "DELETE FROM Pilots WHERE Pilot_Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", txtPilotId.Text.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Pilot record removed.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtPilotId.Clear();
                    txtPilotName.Clear();
                    txtPilotEmail.Clear();
                    dgvPilotRoster.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting pilot: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelPilotShift_Click(object sender, EventArgs e)
        {
            if (dgvPilotRoster.CurrentRow == null)
            {
                MessageBox.Show("Please select a flight row from the roster to cancel.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int flightId = Convert.ToInt32(dgvPilotRoster.CurrentRow.Cells[1].Value);

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("CancelCrewShift", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FlightID", flightId);
                    cmd.Parameters.AddWithValue("@CrewID", txtPilotId.Text.Trim());
                    cmd.Parameters.AddWithValue("@Type", "Pilot");
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Pilot shift canceled. Flight status updated to Delayed.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnPilotSearch_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error canceling pilot shift: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPilotHistory(int pilotId)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter("GetPilotRosterHistory", conn);
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    da.SelectCommand.Parameters.AddWithValue("@PilotID", pilotId);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No flight history found for this pilot.",
                            "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    dgvPilotRoster.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading pilot history: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== ATTENDANT FUNCTIONS =====================

        private void button9_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAttId.Text, out int attId))
            {
                MessageBox.Show(
                    "Please enter a valid numeric Attendant ID before searching.",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("SearchFlightAttendant", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@AttendantID", attId);

                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        txtAttName.Text = reader["Name"].ToString();
                        txtAttEmail.Text = reader["Email"].ToString();

                        reader.Close();

                        // Load attendant roster/history
                        LoadAttendantHistory(attId);

                        MessageBox.Show(
                            "Attendant found successfully.",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                    else
                    {
                        txtAttName.Clear();
                        txtAttEmail.Clear();
                        dgvAttRoster.DataSource = null;

                        MessageBox.Show(
                            "Attendant not found.",
                            "Not Found",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching attendant: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //private void button9_Click(object sender, EventArgs e)
        //{
        //    if (!int.TryParse(txtAttId.Text, out int attId))
        //    {
        //        MessageBox.Show("Please enter a valid numeric Attendant ID before searching.",
        //            "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //        return;
        //    }

        //    try
        //    {
        //        using (SqlConnection conn = DatabaseHelper.GetConnection())
        //        {
        //            SqlCommand cmd = new SqlCommand("SearchFlightAttendant", conn);
        //            cmd.CommandType = CommandType.StoredProcedure;
        //            cmd.Parameters.AddWithValue("@AttendantID", attId);
        //            conn.Open();

        //            using (SqlDataReader rdr = cmd.ExecuteReader())
        //            {
        //                if (rdr.Read())
        //                {
        //                    txtAttName.Text = rdr["Name"].ToString();
        //                    txtAttEmail.Text = rdr["Email"].ToString();
        //                    rdr.Close();
        //                    LoadAttendantHistory(attId);
        //                }
        //                else
        //                {
        //                    MessageBox.Show("Attendant not found.", "Not Found",
        //                        MessageBoxButtons.OK, MessageBoxIcon.Information);
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show("Error searching attendant: " + ex.Message,
        //            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    }
        //}

        private void button10_Click(object sender, EventArgs e)
        {
            if (!ValidateAttendantFields()) return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "INSERT INTO Flight_Attendants (Flight_Att_Id, Name, Email) VALUES (@Id, @Name, @Email)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", txtAttId.Text.Trim());
                    cmd.Parameters.AddWithValue("@Name", txtAttName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtAttEmail.Text.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Flight Attendant added successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding attendant: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (!ValidateAttendantFields()) return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "UPDATE Flight_Attendants SET Name = @Name, Email = @Email WHERE Flight_Att_Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", txtAttId.Text.Trim());
                    cmd.Parameters.AddWithValue("@Name", txtAttName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtAttEmail.Text.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Attendant record updated.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating attendant: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtAttId.Text, out _))
            {
                MessageBox.Show("Please enter a valid numeric Attendant ID before deleting.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this attendant?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "DELETE FROM Flight_Attendants WHERE Flight_Att_Id = @Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", txtAttId.Text.Trim());
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Attendant record removed.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtAttId.Clear();
                    txtAttName.Clear();
                    txtAttEmail.Clear();
                    dgvAttRoster.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting attendant: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            if (dgvAttRoster.CurrentRow == null)
            {
                MessageBox.Show("Please select a flight row from the roster to cancel.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int flightId = Convert.ToInt32(dgvAttRoster.CurrentRow.Cells[1].Value);

                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("CancelCrewShift", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@FlightID", flightId);
                    cmd.Parameters.AddWithValue("@CrewID", txtAttId.Text.Trim());
                    cmd.Parameters.AddWithValue("@Type", "Attendant");
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Attendant shift canceled. Flight status updated to Delayed.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                button9_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error canceling attendant shift: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAttendantHistory(int attendantId)
        {
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    SqlDataAdapter da = new SqlDataAdapter("GetAttendantRosterHistory", conn);
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    da.SelectCommand.Parameters.AddWithValue("@AttendantID", attendantId);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No flight history found for this attendant.",
                            "No Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    dgvAttRoster.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading attendant history: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===================== UNUSED / EMPTY EVENTS =====================

        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void button6_Click(object sender, EventArgs e) { }
    }
}