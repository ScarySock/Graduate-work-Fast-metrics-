using System;
using System.Windows.Forms;

namespace Diplom
{
    public partial class Report_form : Form
    {
        private Report report;

        public Report GetReport {  get { return report; } }

        public Report_form()
        {
            InitializeComponent();
            report = new Report();
            report.type = "Recap";
            textBox1.Text = DateTime.Now.ToString("dd/MM/yyyy");
            textBox2.Text = DateTime.Now.ToString("dd/MM/yyyy");
            monthCalendar1.SelectionStart = DateTime.Now;
            monthCalendar1.SelectionEnd = DateTime.Now;
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (sender == radioButton5)
                report.type = "Recap";
            else if (sender == radioButton6)
                report.type = "Sales_analise";
            else if (sender == radioButton7)
                report.type = "Report_prod";
            else if (sender == radioButton8)
                report.type = "Crew_labor";
            else if (sender == radioButton9)
                report.type = "GCPCH_report";
            else if (sender == radioButton10)
                report.type = "MOP_recap";
            else if (sender == radioButton11)
                report.type = "Expense_stat";
            else if (sender == radioButton12)
                report.type = "Standart_PL";
            else if (sender == radioButton13)
                report.type = "Budget_PL";
            else if (sender == radioButton14)
                report.type = "MOP_turn";
            else if (sender == radioButton15)
                report.type = "Business_indicators";
            else if (sender == radioButton16)
                report.type = "Shift_result";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (sender == button1)
            {
                report.date_in = monthCalendar1.SelectionStart;
                report.date_out = monthCalendar1.SelectionEnd;
                this.Close();
            }
            else if (sender == button2)
            {
                report.type = "zero";
                this.Close();
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                report.type = "Recap";
            }
            else if (tabControl1.SelectedIndex == 1)
            {
                report.type = "Expense_stat";
            }
            else if (tabControl1.SelectedIndex == 2)
            {
                report.type = "Business_indicators";
            }
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            textBox1.Text = monthCalendar1.SelectionStart.ToString("dd/MM/yyyy");
            textBox2.Text = monthCalendar1.SelectionEnd.ToString("dd/MM/yyyy");
        }
    }
}
