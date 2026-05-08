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
        Planes PlaneM = new Planes();
        CrewManagement CrewM = new CrewManagement();
        public MainMenu()
        {
            InitializeComponent();

            PassengerM.FormClosed += (s, args) => Application.Exit();
            TicketM.FormClosed += (s, args) => Application.Exit();
            FlightM.FormClosed += (s, args) => Application.Exit();
            PlaneM.FormClosed += (s, args) => Application.Exit();
            CrewM.FormClosed += (s, args) => Application.Exit();

            PassengerM.SetMainMenuReference(this);
            TicketM.SetMainMenuReference(this);
            FlightM.SetMainMenuReference(this);
            PlaneM.SetMainMenuReference(this);
            CrewM.SetMainMenuReference(this);


           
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
            PlaneM.Show();

            this.Hide();
        }

        private void CrewMenu_Click(object sender, EventArgs e)
        {

            CrewM.Show();

            this.Hide();

            
        }
    }
}
