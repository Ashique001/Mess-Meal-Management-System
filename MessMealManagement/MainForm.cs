using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MessMealManagement
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

        }
        private void LoadForm(Form form)
        {
            panelContent.Controls.Clear();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            panelContent.Controls.Add(form);

            form.Show();
        }

        //Form Load
        private void btnMembers_Click(object sender, EventArgs e)
        {
            LoadForm(new MemberForm());
        }
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadForm(new DashboardForm());
        }

        private void lblMembersTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnDeposite_Click(object sender, EventArgs e)
        {
            LoadForm(new DepositeForm());
        }

        private void btnMarket_Click(object sender, EventArgs e)
        {
            LoadForm(new MarketForm());
        }

        private void btnMeals_Click(object sender, EventArgs e)
        {
            LoadForm(new MealsForm());
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            LoadForm(new ReportForm());
        }
    }
}
