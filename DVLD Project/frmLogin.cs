using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Busniss_Layer;

namespace DVLD_Project
{
    public partial class frmLogin : Form
    {


        private void AttachDragEvents(Control parent)
        {
            if (parent == null) return;

            var excluded = new HashSet<Control>
            {
                pbClose,
                
            };

            var excludedTypes = new Type[]
            {
                typeof(Button), typeof(LinkLabel), typeof(CheckBox), typeof(RadioButton),
                typeof(ComboBox), typeof(ListBox), typeof(DataGridView), typeof(TextBox),
                typeof(RichTextBox), typeof(NumericUpDown), typeof(TrackBar), typeof(TabControl),
                typeof(ToolStrip), typeof(MenuStrip)
            };

            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl == null) continue;

                if (excluded.Contains(ctrl))
                    continue;

                bool isExcludedType = excludedTypes.Any(t => t.IsInstanceOfType(ctrl));
                if (isExcludedType)
                    continue;

                try
                {
                    var eventClickKey = typeof(Control).GetField("EventClick", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)?.GetValue(null);
                    if (eventClickKey != null)
                    {
                        var eventsProp = typeof(Component).GetProperty("Events", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        var eventList = eventsProp?.GetValue(ctrl) as EventHandlerList;
                        if (eventList != null && eventList[eventClickKey] != null)
                            continue;
                    }
                }
                catch
                {
                }

                ctrl.MouseDown -= DragMouseDown;
                ctrl.MouseDown += DragMouseDown;

                if (ctrl.HasChildren)
                    AttachDragEvents(ctrl);
            }


            parent.ControlAdded -= Parent_ControlAdded;
            parent.ControlAdded += Parent_ControlAdded;
        }

        private void Parent_ControlAdded(object sender, ControlEventArgs e)
        {

            if (e?.Control != null)
                AttachDragEvents(e.Control);
        }

        private void DragMouseDown(object sender, MouseEventArgs e)
        {

            if (e.Button != MouseButtons.Left) return;


            const int WM_NCLBUTTONDOWN = 0xA1;
            const int HTCAPTION = 0x2;

            ReleaseCapture();
            SendMessage(this.Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }



        private void MakeFormRounded()
        {
            int radius = 30;
            GraphicsPath path = new GraphicsPath();

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(this.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(this.Width - radius, this.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, this.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();

            this.Region = new Region(path);
        }
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [System.Runtime.InteropServices.DllImport("user32.dll")]

        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        public frmLogin()
        {

            AttachDragEvents(this);
            // allow dragging when clicking on the form background itself
            this.MouseDown -= DragMouseDown;
            this.MouseDown += DragMouseDown;

            InitializeComponent();
            

        }
        private void signOut()
        {

            this.Show();

        }



        private void Form1_Load(object sender, EventArgs e)
        {
            MakeFormRounded();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            ClsUser User = ClsUser.Find(Convert.ToString(txtUsername.Text));


            if (User != null)
            {
                if (User.Password == Convert.ToString(txtPassword.Text))
                {

                    this.Hide();
                    frmMain Main = new frmMain(User);
                    Main.SignOutPressed += signOut;




                   
                    Main.ShowDialog();
                    this.Show();




                }

                else
                {

                    MessageBox.Show("Wrong Username Or Password");

                }
            }
            else
            {

                MessageBox.Show("Wrong Username Or Password");


            }
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void frmLogin_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
    }
}
