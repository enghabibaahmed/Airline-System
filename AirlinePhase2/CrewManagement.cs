using AirlinePhase2.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AirlinePhase2
{
    public partial class CrewManagement : Form
    {
        public CrewManagement()
        {
            InitializeComponent();
        }

        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void CrewManagement_Load(object sender, EventArgs e)
        {

        }

        // button9 is your Search button for Attendants in the Designer
        private void button9_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SearchFlightAttendant", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AttendantID", txtAttId.Text);
                conn.Open();

                SqlDataReader rdr = cmd.ExecuteReader();
                if (rdr.Read())
                {
                    txtAttName.Text = rdr["Name"].ToString();
                    txtAttEmail.Text = rdr["Email"].ToString();
                    rdr.Close();

                    // Load Attendant Roster History
                    SqlDataAdapter da = new SqlDataAdapter("GetAttendantRosterHistory", conn);
                    da.SelectCommand.CommandType = CommandType.StoredProcedure;
                    da.SelectCommand.Parameters.AddWithValue("@AttID", txtAttId.Text);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvAttRoster.DataSource = dt;
                }
                else { MessageBox.Show("Attendant not found."); }
            }
        }
        // button6 is your Cancel Shift button for Attendants
        private void button6_Click(object sender, EventArgs e)
        {
            if (dgvAttRoster.CurrentRow == null) return;
            int flightId = Convert.ToInt32(dgvAttRoster.CurrentRow.Cells["Flight_Id"].Value);

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                // This calls the stored procedure created in Step 1
                SqlCommand cmd = new SqlCommand("CancelCrewShift", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FlightID", flightId);
                cmd.Parameters.AddWithValue("@CrewID", txtAttId.Text);
                cmd.Parameters.AddWithValue("@Type", "Attendant");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Shift canceled. Flight status updated to Delayed.");
            button9_Click(null, null); // Refresh the roster grid
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "DELETE FROM Pilots WHERE Pilot_Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", txtPilotId.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Pilot record removed.");
            }
        }

        private void btnPilotSearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("SearchPilot", conn); // Uses existing SP
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PilotID", txtPilotId.Text);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtPilotName.Text = reader["Name"].ToString();
                    txtPilotEmail.Text = reader["Email"].ToString();
                    LoadPilotHistory(int.Parse(txtPilotId.Text)); // Custom function to fill GridView
                }
            }
        }

        private void LoadPilotHistory(int v)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter("GetPilotRosterHistory", conn);
                da.SelectCommand.CommandType = CommandType.StoredProcedure;
                da.SelectCommand.Parameters.AddWithValue("@PilotID", txtpilotId);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPilotRoster.DataSource = dt;
            }
        }

        private void button9_Click_1(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "UPDATE Flight_Attendants SET Name = @Name, Email = @Email WHERE Flight_Att_Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", txtAttId.Text);
                cmd.Parameters.AddWithValue("@Name", txtAttName.Text);
                cmd.Parameters.AddWithValue("@Email", txtAttEmail.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Attendant record updated.");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "DELETE FROM Flight_Attendants WHERE Flight_Att_Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", txtAttId.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Attendant record removed.");
            }
        }

        private void button6_Click_1(object sender, EventArgs e)
        {

        }

        private void btnCancelPilotShift_Click(object sender, EventArgs e)
        {

        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            this.Hide();
            MainMenu menu = new MainMenu();
            menu.Show();
        }

        private void btnPilotAdd_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "INSERT INTO Pilots (Pilot_Id, Name, Email) VALUES (@Id, @Name, @Email)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", txtPilotId.Text);
                cmd.Parameters.AddWithValue("@Name", txtPilotName.Text);
                cmd.Parameters.AddWithValue("@Email", txtPilotEmail.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Pilot added successfully.");
            }
        }

        private void btnPilotUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "UPDATE Pilots SET Name = @Name, Email = @Email WHERE Pilot_Id = @Id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", txtPilotId.Text);
                cmd.Parameters.AddWithValue("@Name", txtPilotName.Text);
                cmd.Parameters.AddWithValue("@Email", txtPilotEmail.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Pilot record updated.");
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                string query = "INSERT INTO Flight_Attendants (Flight_Att_Id, Name, Email) VALUES (@Id, @Name, @Email)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", txtAttId.Text);
                cmd.Parameters.AddWithValue("@Name", txtAttName.Text);
                cmd.Parameters.AddWithValue("@Email", txtAttEmail.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Flight Attendant added.");
            }
        }
    }
}
