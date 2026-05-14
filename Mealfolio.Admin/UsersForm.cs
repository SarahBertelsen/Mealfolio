using Mealfolio.APIAccess.ApiAccess;
using Mealfolio.Models.Models;

namespace Mealfolio.Admin
{
    public partial class UsersForm : Form
    {
        private readonly IUserAccess _userAccess;
        private string _token;
        public UsersForm(string jwt)
        {
            InitializeComponent();

            _userAccess = new UserAccess();
            _userAccess.AddAuthentication(jwt);
            this.WindowState = FormWindowState.Maximized;
            this.Load += UsersForm_Load;
        }

        private async void UsersForm_Load(object sender, EventArgs e)
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Clear();

            //Baggrundsfarven og grid farven
            dgvUsers.BackgroundColor = Color.FromArgb(248, 249, 250);
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.GridColor = Color.FromArgb(220, 226, 230);

            //Header style og farve
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(120, 194, 173);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvUsers.EnableHeadersVisualStyles = false;

            //Række style og farve
            dgvUsers.DefaultCellStyle.BackColor = Color.White;
            dgvUsers.DefaultCellStyle.ForeColor = Color.FromArgb(136, 136, 136);
            dgvUsers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(120, 194, 173);
            dgvUsers.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 9);

            //Alternating rows farve
            dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);

            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "Id", DataPropertyName = "Id", Visible = false });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Navn", DataPropertyName = "Name" });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "Email", HeaderText = "Email", DataPropertyName = "Email" });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn { Name = "NumberOfLists", HeaderText = "Antal lister", DataPropertyName = "NumberOfLists" });

            DataGridViewButtonColumn deleteButton = new DataGridViewButtonColumn();
            deleteButton.HeaderText = "Slet";
            deleteButton.Text = "Slet";
            deleteButton.UseColumnTextForButtonValue = true;
            deleteButton.Name = "deleteColumn";
            dgvUsers.Columns.Add(deleteButton);

            // AutoSize kolonnerne for at fylde hele bredden
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            await LoadUsers();
        }

        //private async void UsersForm_Load(object sender, EventArgs e)
        //{
        //    _token = await _userAccess.GetJWT(AdminPassword);

        //    if (_token == null)
        //    {
        //        MessageBox.Show("Authentication failed.");
        //        return;
        //    }

        //    await LoadUsers();
        //}

        private async Task LoadUsers()
        {
            IEnumerable<User> users = await _userAccess.GetAllUsersAsync();

            List<dynamic> rows = new List<dynamic>();

            foreach (User user in users)
            {
                int listCount = await _userAccess.GetListCountByUserIdAsync(user.Id);
                rows.Add(new { Id = user.Id, Name = user.FName + " " + user.LName, Email = user.Mail, NumberOfLists = listCount });
            }

            dgvUsers.DataSource = rows;
        }

        private async void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Tjek om det er slet-knappen der er klikket på
            if (e.ColumnIndex == dgvUsers.Columns["deleteColumn"].Index && e.RowIndex >= 0)
            {
                //Hent brugerens ID og email fra den valgte række
                int userId = (int)dgvUsers.Rows[e.RowIndex].Cells["Id"].Value;
                string email = (string)dgvUsers.Rows[e.RowIndex].Cells["Email"].Value;

                DialogResult confirm = MessageBox.Show(
                    $"Er du sikker på at du vil slette brugeren med email: {email}?",
                    "Bekræft sletning",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm == DialogResult.Yes)
                {
                    try
                    {
                        // Slet brugeren via APIAccess
                        await _userAccess.DeleteUserByIdAsync(userId);
                        //Opdaterer listen efter sletning
                        await LoadUsers();
                        MessageBox.Show("Brugeren blev slettet!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (HttpRequestException ex)
                    {
                        MessageBox.Show(ex.Message, "Fejl", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
