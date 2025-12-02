using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace KnownHostsEditor
{
    public class MainForm : Form
    {
        private ListBox listBox;
        private Button btnRemove;
        private Button btnSave;
        private string knownHostsPath;

        public MainForm()
        {
            Text = "SSH Known Hosts Editor";
            Width = 600;
            Height = 400;

            listBox = new ListBox { Dock = DockStyle.Top, Height = 300 };
            btnRemove = new Button { Text = "Remove Selected", Dock = DockStyle.Left, Width = 150 };
            btnSave = new Button { Text = "Save Changes", Dock = DockStyle.Right, Width = 150 };

            Controls.Add(listBox);
            Controls.Add(btnRemove);
            Controls.Add(btnSave);

            btnRemove.Click += BtnRemove_Click;
            btnSave.Click += BtnSave_Click;

            LoadKnownHosts();
        }

        private void LoadKnownHosts()
        {
            // Typical location for OpenSSH on Windows
            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            knownHostsPath = Path.Combine(userProfile, ".ssh", "known_hosts");

            if (File.Exists(knownHostsPath))
            {
                listBox.Items.AddRange(File.ReadAllLines(knownHostsPath));
            }
            else
            {
                MessageBox.Show("No known_hosts file found at " + knownHostsPath);
            }
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            if (listBox.SelectedItem != null)
            {
                listBox.Items.Remove(listBox.SelectedItem);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            File.WriteAllLines(knownHostsPath, listBox.Items.Cast<string>());
            MessageBox.Show("Changes saved to " + knownHostsPath);
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new MainForm());
        }
    }
}