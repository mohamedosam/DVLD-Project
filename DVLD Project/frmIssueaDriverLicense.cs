using Busniss_Layer;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace DVLD_Project
{
    public partial class frmIssueaDriverLicense : Form
    {


        private int _LDLAID;
        private string _Notes;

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


        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [System.Runtime.InteropServices.DllImport("user32.dll")]

        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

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


        public frmIssueaDriverLicense(int LDLAID)
        {
            _LDLAID = LDLAID;
            InitializeComponent();
            pbClose.BringToFront();
            pbClose.Location = new Point(this.ClientSize.Width - pbClose.Width - 10, 10);
            MakeFormRounded();
            AttachDragEvents(this);

            this.MouseDown -= DragMouseDown;
            this.MouseDown += DragMouseDown;
            pbClose.BringToFront();
            pbClose.Location = new Point(this.ClientSize.Width - pbClose.Width - 10, 10);
            MakeFormRounded();


            UcApplicationDetails applicationDetails = new UcApplicationDetails(_LDLAID);
            applicationDetails.Show();
            applicationDetails.Location = new Point(7, 69);
            this.Controls.Add(applicationDetails);
            applicationDetails.BringToFront();


        }

        private void frmIssueaDriverLicense_Load(object sender, EventArgs e)
        {

        }


        private void AddNewLicense()
        {

            ClsLocalApplicationInfo localApplicationInfo = ClsLocalApplicationInfo.GetApplicationInfo(_LDLAID);
            ClsApplication application = ClsApplication.Find(localApplicationInfo._ApplicationID);
            int DriverID;
            int PersonID = ClsPerson.SerachPersonByAnything("NationalNo", localApplicationInfo._NationalNo);

            if (ClsDriver.CheckIfPersonIsDriver(PersonID))
            {
                ClsDriver driver = new ClsDriver();
                driver.GetDriverByPersonID(PersonID);
                DriverID = driver._DriverID;
            }
            else
            {
                DriverID = ClsDriver.AddNewDriver(PersonID, ClsGlobal._CurruntUser.ID, DateTime.Now);
            }
           

           int LicenseClassID = ClsLocalApplicationInfo.GetLicenseClassIDByLDLAppID(_LDLAID);


            ClsLicense  license = new ClsLicense();
            license._ApplicationID = application._ApplicationID;
            license._DriverID = DriverID;
            license._LicenseClass = LicenseClassID;
            license._IssueDate = DateTime.Now;
            license._ExpirationDate = ClsLicense.GetExpirationDateByLicenseClassID(LicenseClassID, license._IssueDate);
            license._Notes = _Notes;
            license._PaidFees = application._PaidFees;
            license._IsActive = true;
            license._IssueReason = 1;
            license._CreatedByUserID = ClsGlobal._CurruntUser.ID;

            license.Save();
            application.UpdateApplicationStatus(3);

        }


        private void btnIssue_Click(object sender, EventArgs e)
        {
            AddNewLicense();
                MessageBox.Show("Driver License Issued Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void txtNotes_Click(object sender, EventArgs e)
        {

        }

        private void ucApplicationDetails1_Load(object sender, EventArgs e)
        {

        }

        private void btnIssue_Load(object sender, EventArgs e)
        {

        }

        private void txtNotes_TextChanged(object sender, EventArgs e)
        {
            _Notes = txtNotes.Text;
        }

        private void ucBtn2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pbClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
