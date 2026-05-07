using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Numerics;
using System.Windows.Forms;

namespace AirlinePhase2
{
    public partial class Planes : Form
    {
        // Connection string 
        private readonly string connectionString = @"Data Source=.;Initial Catalog=AirlineDB;Integrated Security=True";

        public Planes()
        {
            InitializeComponent();
            LoadPlanes();
        }

        private void LoadPlanes()
        {
            lstPlanes.Items.Clear();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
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
            // TextBox change event
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(txtPlaneId.Text) ||
                string.IsNullOrWhiteSpace(txtPlaneModel.Text) ||
                numCapacity.Value < 4)
            {
                MessageBox.Show("Please fill in all fields with valid data", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    // FIXED: Added space between Planes and VALUES
                    string query = @"INSERT INTO Planes VALUES (@id, @model, @capacity)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtPlaneId.Text);
                        cmd.Parameters.AddWithValue("@model", txtPlaneModel.Text);
                        cmd.Parameters.AddWithValue("@capacity", (int)numCapacity.Value);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadPlanes();
                MessageBox.Show("Plane Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear input fields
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
            // Panel paint event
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

            // Confirmation dialog
            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this plane and all its seats?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Delete associated seats FIRST (handles foreign key constraint)
                    string deleteSeatsQuery = "DELETE FROM Seats WHERE Plane_id = @id";
                    using (SqlCommand cmd = new SqlCommand(deleteSeatsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }

                    // Then delete the plane
                    string deletePlaneQuery = "DELETE FROM Planes WHERE Plane_id = @id";
                    using (SqlCommand cmd = new SqlCommand(deletePlaneQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadPlanes();
                panelSeats.Controls.Clear();
                MessageBox.Show("Plane and associated seats deleted successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

                    // LEFT SIDE
                    if (col < 2)
                    {
                        x = startX + (col * (seatWidth + gap));
                    }
                    // RIGHT SIDE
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

                    // BUSINESS CLASS
                    if (row < 5)
                    {
                        seat.BackColor = Color.MediumPurple;
                    }
                    // ECONOMY CLASS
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
            MainMenu MainM = new MainMenu();
            MainM.Show();

            this.Hide(); 
        }
    }
}
