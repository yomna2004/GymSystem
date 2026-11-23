using GymSystem_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GymSystem.Members
{
    public partial class FrmMemberAttendanceDetails : Form
    {
        private int _MemberID;
        private DataTable _dtMembersAttendance = clsMembersAttendanceLog.GetAllAttendanceLogs();
        enum enOpenMode { MainScreen = 0 , MemberDetails = 1};
        private enOpenMode _Mode = enOpenMode.MainScreen;
        public FrmMemberAttendanceDetails(int MemberID)
        {
            InitializeComponent();
            _MemberID = MemberID;
            _Mode = enOpenMode.MemberDetails;
        }
        public FrmMemberAttendanceDetails()
        {
            InitializeComponent();
            _Mode = enOpenMode.MainScreen;
        }
        private void FrmMemberAttendanceDetails_Load(object sender, EventArgs e)
        {
            if(_Mode == enOpenMode.MemberDetails)
            {
                txtFilterValue.Text = _MemberID.ToString();
                cbFilterBy.Enabled = false;
                txtFilterValue.Enabled = false;
            }
            dgvMemberAttendance.DataSource = _dtMembersAttendance;
            cbFilterBy.SelectedIndex = 0;
            dgvMemberAttendance.AllowUserToAddRows = false;
            dgvMemberAttendance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvMemberAttendance.Rows.Count > 0)
            {
                dgvMemberAttendance.Columns[0].HeaderText = "Log ID";
                dgvMemberAttendance.Columns[0].FillWeight = 70;

                dgvMemberAttendance.Columns[1].HeaderText = "Member Code";
                dgvMemberAttendance.Columns[1].FillWeight = 110;

                dgvMemberAttendance.Columns[2].HeaderText = "Full Name";
                dgvMemberAttendance.Columns[2].FillWeight = 200;

                dgvMemberAttendance.Columns[3].HeaderText = "CheckIn Date";
                dgvMemberAttendance.Columns[3].FillWeight = 150;
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            switch (cbFilterBy.Text)
            {
                case "Member Code":
                    FilterColumn = "MemberCode";
                    break;
                case "Phone":
                    FilterColumn = "Phone";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtMembersAttendance.DefaultView.RowFilter = "";
                return;
            }
            if (FilterColumn != "FullName")
            {
                _dtMembersAttendance.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text);
            }
            else
            {
                _dtMembersAttendance.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text);
            }

        }
        private void _RefreshAttendanceLogs()
        {
            _dtMembersAttendance = clsMembersAttendanceLog.GetAllAttendanceLogs();
            dgvMemberAttendance.DataSource = _dtMembersAttendance;
        }
        private void deleteLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvMemberAttendance.CurrentRow == null ||
        dgvMemberAttendance.CurrentRow.Cells["LogID"]?.Value == null ||
        dgvMemberAttendance.CurrentRow.Cells["LogID"].Value == DBNull.Value)
            {
                MessageBox.Show("Please select a valid record to delete.", "Select Record", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(dgvMemberAttendance.CurrentRow.Cells["LogID"].Value.ToString(), out int logID) || logID <= 0)
            {
                MessageBox.Show("Invalid Log ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this attendance log?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (clsMembersAttendanceLog.DeleteAttendanceLog(logID))
                {
                    MessageBox.Show("Log deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _RefreshAttendanceLogs();
                }
                else
                {
                    MessageBox.Show("Failed to delete log.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
