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
        Form1 PassengerM = new Form1();
        TicketBooking TicketM = new TicketBooking();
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
    }
}
