using IsimSehir.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IsimSehir.Utils;
using System.Runtime.Remoting.Contexts;

namespace IsimSehir
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }
        private void login_Load(object sender, EventArgs e)
        {
            registerpanel.Visible = false;

        }
        private void loginbtn_Click(object sender, EventArgs e)
        {
            connect.connection.Open();

            string sql = "select username,password from users where username=@username";
            SQLiteCommand cmd = new SQLiteCommand(sql, connect.connection);
            cmd.Parameters.AddWithValue("@username", usernametxt.Text);
            SQLiteDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (reader[0].ToString() == usernametxt.Text)
                {
                    if (reader[1].ToString() == passwordtxt.Text)
                    {
                        Mainpage mainpage = new Mainpage();
                        mainpage.onlineuser = usernametxt.Text;
                        this.Hide();
                        mainpage.Show();
                    }
                }
            }
            connect.connection.Close();
            
        }

        private void registerlbl_Click(object sender, EventArgs e)
        {
            registerpanel.Visible = true;
            loginpanel.Visible = false;

        }

        private void gobackloginlbl_Click(object sender, EventArgs e)
        {
            loginpanel.Visible = true;
            registerpanel.Visible = false;

        }

        private void registerbtn_Click(object sender, EventArgs e)
        {
            connect.connection.Open();

            string sql = "insert or ignore into users(username,password,onlinestatus) values(@username,@password,'1')";

            SQLiteCommand cmd = new SQLiteCommand(sql, connect.connection);
            cmd.Parameters.AddWithValue("@username", registerusername.Text);
            cmd.Parameters.AddWithValue("@password", registerpass.Text);
            int added = cmd.ExecuteNonQuery();
            connect.connection.Close();
            if (added == 0)
            {
                MessageBox.Show("This username is already taken.");
                return;
            }
            // Back to the login panel. Hiding the form here left the app running with no window.
            registerpanel.Visible = false;
            loginpanel.Visible = true;

        }
    }
}
