using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AirlinePhase2
{
    public partial class TicketBooking : Form
    {
        public TicketBooking()
        {
            InitializeComponent();
            rdoExistingUser.CheckedChanged += RdoExistingUser_CheckedChanged;
            rdoNewUser.CheckedChanged += RdoNewUser_CheckedChanged;
        }

        private void RdoExistingUser_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoExistingUser.Checked)
            {
                // Show only User ID field and confirm button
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
                // Show all fields (User ID, Name, Email, Phone)
                lblUserId.Visible = true;
                txtUserId.Visible = true;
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
    }
}
