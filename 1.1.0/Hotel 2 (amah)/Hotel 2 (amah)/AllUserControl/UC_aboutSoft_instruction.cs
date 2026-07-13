using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace Hotel_2__amah_.AllUserControl
{
    public partial class UC_aboutSoft_instruction : UserControl
    {


        //======================= global ==================

        private List<string> userFiles = new List<string>();
        private List<string> devFiles = new List<string>();

        private void showFIleOnListBox (string basePath, string where)
        {

            //if (!Directory.Exists(basePath)) return;   // for design page error slove

            if (where == "user")
            {
                string[] allFiles = Directory.GetFiles(basePath, "*.*", SearchOption.AllDirectories);
                listBox_aboutSoftwer_users.Items.Clear();
                foreach (string file in allFiles)
                {
                    listBox_aboutSoftwer_users.Items.Add(Path.GetFileName(file));
                    userFiles.Add(file);
                }
            }else if(where == "developer")
            {
                string[] allFiles = Directory.GetFiles(basePath, "*.*", SearchOption.AllDirectories);
                listBox_aboutSOftwer_developer.Items.Clear();
                foreach (string file in allFiles)
                {
                    listBox_aboutSOftwer_developer.Items.Add(Path.GetFileName(file));
                    devFiles.Add(file);
                }
            }
        }

        //========================= global end======================
        public UC_aboutSoft_instruction()
        {
            InitializeComponent();

            //if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;   // for design page error slove 
        }


        private void UC_aboutSoft_instruction_Load(object sender, EventArgs e)
        {
            string basePath = Path.Combine(Application.StartupPath, "Docs");

            string userPath = Path.Combine(basePath, "user");
            string developerPath = Path.Combine(basePath, "developer");

            showFIleOnListBox(userPath, "user");
            showFIleOnListBox(developerPath, "developer");
        }


        private void listBox_aboutSoftwer_users_MouseMove(object sender, MouseEventArgs e)
        {
            int inx = listBox_aboutSoftwer_users.IndexFromPoint(e.Location);
            if(inx >= 0)
            {
                listBox_aboutSoftwer_users.Cursor = Cursors.Hand;
            }
            else
            {
                listBox_aboutSoftwer_users.Cursor = Cursors.Default;
            }
        }

        private void listBox_aboutSoftwer_users_MouseLeave(object sender, EventArgs e)
        {
            listBox_aboutSoftwer_users.Cursor = Cursors.Default;
        }

        private void listBox_aboutSOftwer_developer_MouseMove(object sender, MouseEventArgs e)
        {
            int inx = listBox_aboutSOftwer_developer.IndexFromPoint(e.Location);
            if (inx >= 0)
            {
                listBox_aboutSOftwer_developer.Cursor = Cursors.Hand;
            }
            else
            {
                listBox_aboutSOftwer_developer.Cursor = Cursors.Default;
            }
        }

        private void listBox_aboutSOftwer_developer_MouseLeave(object sender, EventArgs e)
        {
            listBox_aboutSOftwer_developer.Cursor = Cursors.Default;
        }

        private void listBox_aboutSoftwer_users_Click(object sender, EventArgs e)
        {
            int inx = listBox_aboutSoftwer_users.SelectedIndex;
            if (inx < 0) return;

            string filePath = userFiles[inx];

            string downloadPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Downloads",
                $"{Path.GetFileName(filePath)}"
            );

            File.Copy(filePath, downloadPath, true);

            MessageBox.Show("Downloaded to Downloads folder!");

        }

        private void listBox_aboutSOftwer_developer_SelectedIndexChanged(object sender, EventArgs e)
        {
            int inx = listBox_aboutSOftwer_developer.SelectedIndex;
            if (inx < 0) return;

            string filePath = devFiles[inx];

            string downloadPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Downloads",
                $"{Path.GetFileName(filePath)}"
            );

            File.Copy(filePath, downloadPath, true);

            MessageBox.Show("File saved to Downloads folder!");
        }
    }
}
