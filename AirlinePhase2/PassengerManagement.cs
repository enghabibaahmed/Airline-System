using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using AirlinePhase2.Utils;

namespace AirlinePhase2
{
    public partial class PassengerManagement : Form
    {
        private MainMenu mainMenu;
        public PassengerManagement()
        {
            InitializeComponent();
        }

        public void SetMainMenuReference(MainMenu menu)
        {
            mainMenu = menu;
        }
        private void btnAddPassenger_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                string insertQuery = @"INSERT INTO Passengers (National_Id, Passport_No, Nationality, Gender, Name, Email, Phone_No) 
                           VALUES (@NID, @Passport, @Nat, @Gen, @Name, @Email, @Phone)";

                SqlCommand cmd = new SqlCommand(insertQuery, con);

                cmd.Parameters.Add(new SqlParameter("@NID", txtNationalId.Text));
                cmd.Parameters.Add(new SqlParameter("@Passport", txtPassport.Text));
                cmd.Parameters.Add(new SqlParameter("@Nat", txtNationality.Text));
                cmd.Parameters.Add(new SqlParameter("@Gen", txtGender.Text));
                cmd.Parameters.Add(new SqlParameter("@Name", txtName.Text));
                cmd.Parameters.Add(new SqlParameter("@Email", txtEmail.Text));
                cmd.Parameters.Add(new SqlParameter("@Phone", txtPhone.Text));

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Passenger successfully added to the system!");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show("Error: A passenger with this National ID already exists!", "Duplicate ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
        }

        private void btnDeletePassenger_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                // 1. FIRST: Delete all tickets associated with this passenger (to prevent Foreign Key crash)
                string deleteTicketsQuery = "DELETE FROM Tickets WHERE National_Id = @NID";
                SqlCommand cmdTickets = new SqlCommand(deleteTicketsQuery, con);
                cmdTickets.Parameters.Add(new SqlParameter("@NID", txtNationalId.Text));
                cmdTickets.ExecuteNonQuery();

                // 2. SECOND: Now it is safe to delete the passenger
                string deleteQuery = "DELETE FROM Passengers WHERE National_Id = @NID";
                SqlCommand cmd = new SqlCommand(deleteQuery, con);
                cmd.Parameters.Add(new SqlParameter("@NID", txtNationalId.Text));

                int rowsAffected = cmd.ExecuteNonQuery();
                con.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Passenger and all associated tickets successfully deleted from the system.");

                    // 3. REFRESH THE FORM HERE
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("No passenger found with that National ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            // Clear all text boxes
            txtNationalId.Clear();
            txtPassport.Clear();
            txtNationality.Clear();
            txtGender.Clear();
            txtName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();

            // Clear the DataGridView (so the deleted passenger's history disappears)
            if (dgvFlightHistory.DataSource != null)
            {
                dgvFlightHistory.DataSource = null;
            }
            else
            {
                dgvFlightHistory.Rows.Clear();
            }
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                // 1. Call the Search Procedure
                SqlCommand cmd = new SqlCommand("SearchPassenger", con);
                cmd.CommandType = CommandType.StoredProcedure; // Tells C# this is a procedure
                cmd.Parameters.Add(new SqlParameter("@Input", txtNationalId.Text));

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtNationalId.Text = reader["National_Id"].ToString();
                    txtPassport.Text = reader["Passport_No"].ToString();
                    txtNationality.Text = reader["Nationality"].ToString();
                    txtGender.Text = reader["Gender"].ToString();
                    txtName.Text = reader["Name"].ToString();
                    txtEmail.Text = reader["Email"].ToString();
                    txtPhone.Text = reader["Phone_No"].ToString();
                }
                else
                {
                    MessageBox.Show("Passenger not found in the database!");
                    reader.Close();
                    con.Close();
                    return;
                }
                reader.Close();

                // 2. Call the Flight History Procedure
                SqlCommand cmdHistory = new SqlCommand("GetPassengerFlightHistory", con);
                cmdHistory.CommandType = CommandType.StoredProcedure;
                cmdHistory.Parameters.Add(new SqlParameter("@NationalID", txtNationalId.Text));

                SqlDataReader historyReader = cmdHistory.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Columns.Add("Ticket_ID");
                dt.Columns.Add("Flight_Id");
                dt.Columns.Add("Origin");
                dt.Columns.Add("Destination");
                dt.Columns.Add("Status");

                DataRow row;
                while (historyReader.Read())
                {
                    row = dt.NewRow();
                    row["Ticket_ID"] = historyReader["Ticket_ID"];
                    row["Flight_Id"] = historyReader["Flight_Id"];
                    row["Origin"] = historyReader["Origin"];
                    row["Destination"] = historyReader["Destination"];
                    row["Status"] = historyReader["Status"];
                    dt.Rows.Add(row);
                }
                dgvFlightHistory.DataSource = dt;

                historyReader.Close();
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCancelFlight_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvFlightHistory.SelectedRows.Count > 0)
                {
                    string selectedTicket = dgvFlightHistory.SelectedRows[0].Cells["Ticket_ID"].Value.ToString();

                    SqlConnection con = DatabaseHelper.GetConnection();
                    con.Open();

                    // Call the Cancel Ticket Procedure
                    SqlCommand cmd = new SqlCommand("CancelTicket", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new SqlParameter("@TID", selectedTicket));

                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Flight cancelled successfully.");

                    // Automatically click the Search button to refresh the grid!
                    btnSearch.PerformClick();
                }
                else
                {
                    MessageBox.Show("Please click on a flight in the history list first.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = DatabaseHelper.GetConnection();
                con.Open();

                // Call the Update Procedure
                SqlCommand cmd = new SqlCommand("UpdatePassenger", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add(new SqlParameter("@NID", txtNationalId.Text));
                cmd.Parameters.Add(new SqlParameter("@Passport", txtPassport.Text));
                cmd.Parameters.Add(new SqlParameter("@Nat", txtNationality.Text));
                cmd.Parameters.Add(new SqlParameter("@Gen", txtGender.Text));
                cmd.Parameters.Add(new SqlParameter("@Name", txtName.Text));
                cmd.Parameters.Add(new SqlParameter("@Email", txtEmail.Text));
                cmd.Parameters.Add(new SqlParameter("@Phone", txtPhone.Text));

                int rowsAffected = cmd.ExecuteNonQuery();
                con.Close();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Passenger data updated successfully!");
                }
                else
                {
                    MessageBox.Show("Could not update. Please make sure the passenger exists first.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnMainMenu_Click(object sender, EventArgs e)
        {
            if (mainMenu != null)
            {
                mainMenu.Show();
            }
            this.Hide();
        }
    }
}