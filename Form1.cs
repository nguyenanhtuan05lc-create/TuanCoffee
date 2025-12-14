using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace TuanCoffee
{
    public partial class Form1 : Form
    {
        private string _RoleID;
        private string _username;
        public Form1(string roleid, string username)
        {
            InitializeComponent();
            this._RoleID = roleid;
            this._username = username;
            if (roleid.ToLower() != "1")
            {
                staffToolStripMenuItem.DropDownItems.Add(changePasswordToolStripMenuItem);
                staffToolStripMenuItem.DropDownItems.Add(LogoutToolStripMenuItem);
                this.adminToolStripMenuItem.Visible = false;
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void LogoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UI.Login login = new UI.Login();
            login.Show();
            this.Hide();
        }
    }
}
