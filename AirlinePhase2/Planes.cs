using AirlinePhase2.Utils;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Numerics;
using AirlinePhase2.Utils;
using System.Windows.Forms;

namespace AirlinePhase2
{
    public partial class Planes : Form
    {
        private MainMenu mainMenu;

        public Planes()
        {
            InitializeComponent();
            LoadPlanes();
        }

        public void SetMainMenuReference(MainMenu menu)
        {
            mainMenu = menu;
        }

        private void LoadPlanes()
        {
            lstPlanes.Items.Clear();

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    string query = "SELECT * FROM Planes";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lstPlanes.Items.Add(
                                    reader["Plane_id"] + " - " +
                                    reader["Plane_Model"] + " - " +
                                    reader["Total_Capacity"]);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading planes: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Planes_Load(object sender, EventArgs e)
        {
            
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstPlanes.SelectedItem == null)
                return;

            string selected = lstPlanes.SelectedItem.ToString();
            string[] data = selected.Split('-');

            if (int.TryParse(data[2].Trim(), out int capacity))
            {
                GenerateSeats(capacity);
            }
            else
            {
                MessageBox.Show("Invalid capacity value", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlaneId.Text) ||
                string.IsNullOrWhiteSpace(txtPlaneModel.Text) ||
                numCapacity.Value < 4)
            {
                MessageBox.Show("Please fill in all fields with valid data", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int planeId = Convert.ToInt32(txtPlaneId.Text);
            int capacity = (int)numCapacity.Value;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"INSERT INTO Planes VALUES (@id, @model, @capacity)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", planeId);
                        cmd.Parameters.AddWithValue("@model", txtPlaneModel.Text);
                        cmd.Parameters.AddWithValue("@capacity", capacity);
                        cmd.ExecuteNonQuery();
                    }

                    int nextSeatId = 1;
                    using (SqlCommand cmdId = new SqlCommand("SELECT ISNULL(MAX(Seat_Id), 0) + 1 FROM Seats", conn))
                    {
                        nextSeatId = Convert.ToInt32(cmdId.ExecuteScalar());
                    }

                    int totalRows = capacity / 4;
                    string[] letters = { "A", "B", "C", "D" };

                    string insertSeatQuery = "INSERT INTO Seats (Seat_Id, Seat_Number, Class, Plane_id) VALUES (@seatId, @seatNum, @class, @pId)";
                    using (SqlCommand cmdSeat = new SqlCommand(insertSeatQuery, conn))
                    {
                        cmdSeat.Parameters.Add("@seatId", SqlDbType.Int);
                        cmdSeat.Parameters.Add("@seatNum", SqlDbType.VarChar);
                        cmdSeat.Parameters.Add("@class", SqlDbType.VarChar);
                        cmdSeat.Parameters.Add("@pId", SqlDbType.Int);

                        for (int row = 1; row <= totalRows; row++)
                        {
                            string seatClass = (row <= 5) ? "Business" : "Economy";

                            for (int col = 0; col < 4; col++)
                            {
                                cmdSeat.Parameters["@seatId"].Value = nextSeatId++;
                                cmdSeat.Parameters["@seatNum"].Value = row.ToString() + letters[col];
                                cmdSeat.Parameters["@class"].Value = seatClass;
                                cmdSeat.Parameters["@pId"].Value = planeId;

                                cmdSeat.ExecuteNonQuery();
                            }
                        }
                    }
                }

                LoadPlanes();
                MessageBox.Show("Plane and Seats Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtPlaneId.Clear();
                txtPlaneModel.Clear();
                numCapacity.Value = 4;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding plane: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnDeletePlane_Click(object sender, EventArgs e)
        {
            if (lstPlanes.SelectedItem == null)
            {
                MessageBox.Show("Please select a plane to delete", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selected = lstPlanes.SelectedItem.ToString();
            string id = selected.Split('-')[0].Trim();

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this plane? This will also delete ALL associated seats, flights, and booked tickets!",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string delTickets = "DELETE FROM Tickets WHERE Flight_Id IN (SELECT Flight_Id FROM Flights WHERE Plane_id = @id)";
                    using (SqlCommand cmd = new SqlCommand(delTickets, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    string delFlights = "DELETE FROM Flights WHERE Plane_id = @id";
                    using (SqlCommand cmd = new SqlCommand(delFlights, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    string deleteSeatsQuery = "DELETE FROM Seats WHERE Plane_id = @id";
                    using (SqlCommand cmd = new SqlCommand(deleteSeatsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    string deletePlaneQuery = "DELETE FROM Planes WHERE Plane_id = @id";
                    using (SqlCommand cmd = new SqlCommand(deletePlaneQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadPlanes();
                panelSeats.Controls.Clear();
                MessageBox.Show("Plane and all associated data deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting plane: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void numCapacity_ValueChanged(object sender, EventArgs e)
        {
            GenerateSeats((int)numCapacity.Value);
        }

        private void GenerateSeats(int capacity)
        {
            panelSeats.Controls.Clear();

            if (capacity <= 0)
                return;

            int rows = capacity / 4;

            string[] letters = { "A", "B", "C", "D" };

            int seatWidth = 55;
            int seatHeight = 55;
            int gap = 15;
            int aisleGap = 70;
            int startX = 30;
            int startY = 20;

            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    Label seat = new Label();
                    seat.Width = seatWidth;
                    seat.Height = seatHeight;

                    int x;

                    if (col < 2)
                    {
                        x = startX + (col * (seatWidth + gap));
                    }
                    else
                    {
                        x = startX + (col * (seatWidth + gap)) + aisleGap;
                    }

                    int y = startY + (row * (seatHeight + gap));

                    seat.Location = new Point(x, y);
                    seat.Text = (row + 1).ToString() + letters[col];
                    seat.TextAlign = ContentAlignment.MiddleCenter;
                    seat.ForeColor = Color.White;
                    seat.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                    if (row < 5)
                    {
                        seat.BackColor = Color.MediumPurple;
                    }
                    else
                    {
                        seat.BackColor = Color.RoyalBlue;
                    }

                    panelSeats.Controls.Add(seat);
                }
            }
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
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
            txtPlaneId.Clear();
            txtPlaneModel.Clear();

            if (numCapacity.Minimum <= 4)
            {
                numCapacity.Value = 4;
            }

            lstPlanes.ClearSelected();

            panelSeats.Controls.Clear();

            LoadPlanes();
        }
    }
}
