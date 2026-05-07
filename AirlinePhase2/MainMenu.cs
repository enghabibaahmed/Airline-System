using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AirlinePhase2
{
    public partial class MainMenu : Form
    {
        PassengerManagement PassengerM = new PassengerManagement();
        TicketBooking TicketM = new TicketBooking();
        FlightManagement FlightM = new FlightManagement();
        Planes planesM = new Planes();
        public MainMenu()
        {
            PassengerM.FormClosed += (s, args) => Application.Exit();
            TicketM.FormClosed += (s, args) => Application.Exit();
            TicketM.SetMainMenuReference(this);

            InitializeComponent();
        }

        private void PassengerMenu_Click(object sender, EventArgs e)
        {
            PassengerM.Show();

            this.Hide();
        }

        private void TicketsMenu_Click(object sender, EventArgs e)
        {
            TicketM.Show();

            this.Hide();
        }

        private void FlightMenu_Click(object sender, EventArgs e)
        {
            FlightM.Show();

            this.Hide();
        }

        private void PlanesMenu_Click(object sender, EventArgs e)
        {
            planesM.Show();

            this.Hide();
        }
    }
}
