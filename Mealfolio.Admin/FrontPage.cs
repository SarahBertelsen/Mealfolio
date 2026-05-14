using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Mealfolio.APIAccess.ApiAccess;

namespace Mealfolio.Admin
{
    public partial class FrontPage : Form
    {
		private string AdminPassword = "Passw0rd!Passw0rd!Passw0rd!Passw0rd!";
		public FrontPage()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            // Baggrundsfarve
            this.BackColor = Color.White;

            // Knap styling
            usersBtn.BackColor = Color.FromArgb(120, 194, 173);
            usersBtn.ForeColor = Color.White;
            usersBtn.FlatStyle = FlatStyle.Flat;
            usersBtn.FlatAppearance.BorderSize = 0;
            usersBtn.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Title styling
            titleLbl.ForeColor = Color.FromArgb(120, 194, 173);
            titleLbl.Font = new Font("Segoe UI", 20, FontStyle.Bold);
        }

        private async void usersBtn_Click(object sender, EventArgs e)
        {
			AuthAccess authAccess = new AuthAccess();
			string jwt = await authAccess.GetTokenAsync(AdminPassword);

			UsersForm usersForm = new UsersForm(jwt);
            usersForm.ShowDialog();
        }

        private void FrontPage_Load(object sender, EventArgs e)
        {

        }
    }
}
