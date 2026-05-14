namespace Mealfolio.Admin
{
    partial class FrontPage
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            titleLbl = new Label();
            usersBtn = new Button();
            logoutBtn = new Button();
            usernameLbl = new Label();
            SuspendLayout();
            // 
            // titleLbl
            // 
            titleLbl.Anchor = AnchorStyles.Top;
            titleLbl.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLbl.ForeColor = Color.DarkTurquoise;
            titleLbl.Location = new Point(259, 12);
            titleLbl.Name = "titleLbl";
            titleLbl.Size = new Size(401, 59);
            titleLbl.TabIndex = 0;
            titleLbl.Text = "Velkomen til Mealfolio!";
            titleLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // usersBtn
            // 
            usersBtn.Anchor = AnchorStyles.None;
            usersBtn.BackColor = Color.LightCyan;
            usersBtn.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            usersBtn.ForeColor = Color.DarkTurquoise;
            usersBtn.Location = new Point(348, 75);
            usersBtn.Margin = new Padding(3, 4, 3, 4);
            usersBtn.Name = "usersBtn";
            usersBtn.Size = new Size(201, 45);
            usersBtn.TabIndex = 1;
            usersBtn.Text = "Administér brugere";
            usersBtn.UseVisualStyleBackColor = false;
            usersBtn.Click += usersBtn_Click;
            // 
            // logoutBtn
            // 
            logoutBtn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            logoutBtn.BackColor = Color.MintCream;
            logoutBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            logoutBtn.ForeColor = Color.Teal;
            logoutBtn.Location = new Point(815, 553);
            logoutBtn.Margin = new Padding(3, 4, 3, 4);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(86, 31);
            logoutBtn.TabIndex = 2;
            logoutBtn.Text = "Log ud";
            logoutBtn.UseVisualStyleBackColor = false;
            // 
            // usernameLbl
            // 
            usernameLbl.AutoSize = true;
            usernameLbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            usernameLbl.ForeColor = Color.Teal;
            usernameLbl.Location = new Point(14, 12);
            usernameLbl.Name = "usernameLbl";
            usernameLbl.Size = new Size(91, 20);
            usernameLbl.TabIndex = 3;
            usernameLbl.Text = "Brugernavn";
            usernameLbl.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrontPage
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(usernameLbl);
            Controls.Add(logoutBtn);
            Controls.Add(usersBtn);
            Controls.Add(titleLbl);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FrontPage";
            Text = "FrontPage";
            Load += FrontPage_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLbl;
        private Button usersBtn;
        private Button logoutBtn;
        private Label usernameLbl;
    }
}