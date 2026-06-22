using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;


namespace Diplom
{
    public partial class Main_form : Form
    {
        private DataSet ds;
        private SqlDataAdapter adapter;
        private string sql;
        private string connectionString = $@"Data Source=DESKTOP-7CADIME\SQLEXPRESS;Initial Catalog=PBO;Integrated Security=True";

        private Report_form report_form = new Report_form();
        private Report rep;
        private GridStyle gridStyle = new GridStyle();

        public Main_form()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = false;
            dataGridView2.AutoGenerateColumns = false;
            dataGridView2.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView2.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Hide();
            dataGridView2.Hide();

        }

        private void newFolderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            report_form.Owner = this;
            report_form.ShowDialog();
            rep = report_form.GetReport;
            if (rep.type != "zero")
                CreateReport(rep);    
        }

        private void CreateReport(Report report)
        {
            switch (report.type)
            {
                case "Recap":
                    dataGridView1.Show();
                    dataGridView2.Hide();
                    dataGridView1.ColumnCount = 3;
                    dataGridView1.RowCount = 48;
                    dataGridView1.Rows[0].Cells[0].Value = "Recap:";
                    dataGridView1.Rows[1].Cells[0].Value = "Period";
                    dataGridView1.Rows[1].Cells[1].Value = report.date_in.ToString("dd/MM/yyyy");
                    dataGridView1.Rows[1].Cells[2].Value = report.date_out.ToString("dd/MM/yyyy");
                    dataGridView1.Rows[2].Cells[0].Value = "Товарооборот";
                    dataGridView1.Rows[2].Cells[1].Value = "Net Prod Sales";
                    dataGridView1.Rows[3].Cells[1].Value = "Plan Net Prod Sales";
                    dataGridView1.Rows[4].Cells[1].Value = "Прогноз Net Prod Sales";
                    dataGridView1.Rows[5].Cells[1].Value = "GC";
                    dataGridView1.Rows[6].Cells[1].Value = "SPMH";
                    dataGridView1.Rows[7].Cells[1].Value = "Ср. Чек";
                    dataGridView1.Rows[8].Cells[1].Value = "Comp's Sales, %";
                    dataGridView1.Rows[9].Cells[1].Value = "Comp's GC, %";
                    dataGridView1.Rows[10].Cells[1].Value = "Прирост среднечасового GC в пиковые часы";
                    dataGridView1.Rows[11].Cells[0].Value = "ККЧ";
                    dataGridView1.Rows[11].Cells[1].Value = "Среднее время обслуживание на прилавке";
                    dataGridView1.Rows[12].Cells[1].Value = "Среднее время обслуживание на DT";
                    dataGridView1.Rows[13].Cells[0].Value = "Прибыльность";
                    dataGridView1.Rows[13].Cells[1].Value = "GCPCH план";
                    dataGridView1.Rows[14].Cells[1].Value = "GCPCH факт";
                    dataGridView1.Rows[15].Cells[1].Value = "R.W., %";
                    dataGridView1.Rows[16].Cells[1].Value = "C.W., %";
                    dataGridView1.Rows[17].Cells[0].Value = "Люди";
                    dataGridView1.Rows[17].Cells[1].Value = "Staff план";
                    dataGridView1.Rows[18].Cells[1].Value = "Staff факт";
                    dataGridView1.Rows[19].Cells[1].Value = "Принято";
                    dataGridView1.Rows[20].Cells[1].Value = "Уволено";
                    dataGridView1.Rows[21].Cells[0].Value = "DT/Авто";
                    dataGridView1.Rows[21].Cells[1].Value = "% Net Prod Sales";
                    dataGridView1.Rows[22].Cells[1].Value = "Среднедневное GC";
                    dataGridView1.Rows[23].Cells[1].Value = "Ср. Чек";
                    dataGridView1.Rows[24].Cells[1].Value = "Comp's Sales, %";
                    dataGridView1.Rows[25].Cells[1].Value = "Comp's GC, %";
                    dataGridView1.Rows[26].Cells[0].Value = "Доставка";
                    dataGridView1.Rows[26].Cells[1].Value = "% Net Prod Sales";
                    dataGridView1.Rows[27].Cells[1].Value = "Среднедневное GC";
                    dataGridView1.Rows[28].Cells[1].Value = "Ср. Чек";
                    dataGridView1.Rows[29].Cells[1].Value = "Comp's Sales, %";
                    dataGridView1.Rows[30].Cells[1].Value = "Comp's GC, %";
                    dataGridView1.Rows[31].Cells[0].Value = "Кафе";
                    dataGridView1.Rows[31].Cells[1].Value = "% Net Prod Sales";
                    dataGridView1.Rows[32].Cells[1].Value = "Среднедневное GC";
                    dataGridView1.Rows[33].Cells[0].Value = "МОР";
                    dataGridView1.Rows[33].Cells[1].Value = "% Net Prod Sales";
                    dataGridView1.Rows[34].Cells[1].Value = "Среднедневное GC";
                    dataGridView1.Rows[35].Cells[1].Value = "Ср. Чек";
                    dataGridView1.Rows[36].Cells[1].Value = "Comp's Sales, %";
                    dataGridView1.Rows[37].Cells[1].Value = "Comp's GC, %";
                    dataGridView1.Rows[38].Cells[0].Value = "Киоск";
                    dataGridView1.Rows[38].Cells[1].Value = "% Net Prod Sales";
                    dataGridView1.Rows[39].Cells[1].Value = "Среднедневное GC";
                    dataGridView1.Rows[40].Cells[1].Value = "Ср. Чек";
                    dataGridView1.Rows[41].Cells[1].Value = "Comp's Sales, %";
                    dataGridView1.Rows[42].Cells[1].Value = "Comp's GC, %";
                    dataGridView1.Rows[43].Cells[0].Value = "Table service";
                    dataGridView1.Rows[43].Cells[1].Value = "% Net Prod Sales";
                    dataGridView1.Rows[44].Cells[1].Value = "Среднедневное GC";
                    dataGridView1.Rows[45].Cells[1].Value = "Ср. Чек";
                    dataGridView1.Rows[46].Cells[1].Value = "Comp's Sales, %";
                    dataGridView1.Rows[47].Cells[1].Value = "Comp's GC, %";

                    DataRow temp;
                    double temp2, temp3;

                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    dataGridView1.Rows[2].Cells[2].Value = temp.ItemArray[0];
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);

                    sql = $"SELECT COUNT([index])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    dataGridView1.Rows[5].Cells[2].Value = temp.ItemArray[0];

                    sql = $"SELECT SUM(amount)/COUNT([index])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    dataGridView1.Rows[7].Cells[2].Value = Math.Round(Convert.ToDouble(temp.ItemArray[0]),2);

                    sql = $"SELECT SUM(amount)/SUM(staff)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    dataGridView1.Rows[6].Cells[2].Value = Math.Round(Convert.ToDouble(temp.ItemArray[0]), 2);

                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in.AddYears(-1)}' AND date_And_Time <= '{report.date_out.AddYears(-1)}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 =Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[8].Cells[2].Value = Math.Round((100 - (temp3/(temp2/100))));

                    sql = $"SELECT COUNT([index])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT COUNT([index])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in.AddYears(-1)}' AND date_And_Time <= '{report.date_out.AddYears(-1)}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[9].Cells[2].Value = Math.Round(100 - (temp3 / (temp2 / 100)), 2);

                    sql = $"SELECT SUM([time])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT COUNT([index])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    dataGridView1.Rows[11].Cells[2].Value = Math.Round(temp2 / temp3, 2);

                    sql = $"SELECT SUM([time])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'DT';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT COUNT([index])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'DT';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    dataGridView1.Rows[12].Cells[2].Value = Math.Round(temp2 / temp3, 2);

                    sql = $"SELECT COUNT([index])/COUNT(staff)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'DT';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    dataGridView1.Rows[14].Cells[2].Value = Math.Round(Convert.ToDouble(temp.ItemArray[0]), 2);

                    //--------------------------------------------------------------------------------------DT
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'DT';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[21].Cells[2].Value = Math.Round((temp3 / temp2) * 100, 2);

                    sql = $"SELECT COUNT([index])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'DT';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    dataGridView1.Rows[22].Cells[2].Value = Math.Round(Convert.ToDouble(temp.ItemArray[0]), 2);

                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'   AND [location] = 'DT';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'DT';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[23].Cells[2].Value = Math.Round(temp2 / temp3, 2);

                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'DT';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in.AddYears(-1)}' AND date_And_Time <= '{report.date_out.AddYears(-1)}'  AND [location] = 'DT';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[24].Cells[2].Value = Math.Round(100 - (temp3 / (temp2 / 100)), 2);

                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'DT';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in.AddYears(-1)}' AND date_And_Time <= '{report.date_out.AddYears(-1)}'  AND [location] = 'DT';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[25].Cells[2].Value = Math.Round(100 - (temp3 / (temp2 / 100)), 2);

                    //----------------------------------------------------delivery
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Delivery';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[26].Cells[2].Value = Math.Round((temp3 / temp2) * 100, 2);

                    sql = $"SELECT COUNT([index])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Delivery';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    dataGridView1.Rows[27].Cells[2].Value = Math.Round(Convert.ToDouble(temp.ItemArray[0]), 2);

                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'   AND [location] = 'Delivery';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Delivery';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[28].Cells[2].Value = Math.Round(temp2 / temp3, 2);

                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Delivery';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in.AddYears(-1)}' AND date_And_Time <= '{report.date_out.AddYears(-1)}'  AND [location] = 'Delivery';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[29].Cells[2].Value = Math.Round(100 - (temp3 / (temp2 / 100)), 2);

                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Delivery';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in.AddYears(-1)}' AND date_And_Time <= '{report.date_out.AddYears(-1)}'  AND [location] = 'Delivery';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[30].Cells[2].Value = Math.Round(100 - (temp3 / (temp2 / 100)), 2);

                    //-----------------------------------cafe
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Cafe';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[31].Cells[2].Value = Math.Round((temp3 / temp2) * 100, 2);

                    sql = $"SELECT COUNT([index])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Cafe';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    dataGridView1.Rows[32].Cells[2].Value = Math.Round(Convert.ToDouble(temp.ItemArray[0]), 2);

                    //----------------------------------------------------MOP
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'MOP';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[33].Cells[2].Value = Math.Round((temp3 / temp2) * 100, 2);

                    sql = $"SELECT COUNT([index])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'MOP';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    dataGridView1.Rows[34].Cells[2].Value = Math.Round(Convert.ToDouble(temp.ItemArray[0]), 2);

                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'   AND [location] = 'MOP';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'MOP';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[35].Cells[2].Value = Math.Round(temp2 / temp3, 2);

                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'MOP';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in.AddYears(-1)}' AND date_And_Time <= '{report.date_out.AddYears(-1)}'  AND [location] = 'MOP';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[36].Cells[2].Value = Math.Round(100 - (temp3 / (temp2 / 100)), 2);

                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'MOP';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in.AddYears(-1)}' AND date_And_Time <= '{report.date_out.AddYears(-1)}'  AND [location] = 'MOP';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[37].Cells[2].Value = Math.Round(100 - (temp3 / (temp2 / 100)), 2);

                    //------------------------------------------------------------kiosk
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Kiosk';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[38].Cells[2].Value = Math.Round((temp3 / temp2) * 100, 2);

                    sql = $"SELECT COUNT([index])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Kiosk';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    dataGridView1.Rows[39].Cells[2].Value = Math.Round(Convert.ToDouble(temp.ItemArray[0]), 2);

                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'   AND [location] = 'Kiosk';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Kiosk';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[40].Cells[2].Value = Math.Round(temp2 / temp3, 2);

                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Kiosk';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in.AddYears(-1)}' AND date_And_Time <= '{report.date_out.AddYears(-1)}'  AND [location] = 'Kiosk';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[41].Cells[2].Value = Math.Round(100 - (temp3 / (temp2 / 100)), 2);

                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Kiosk';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in.AddYears(-1)}' AND date_And_Time <= '{report.date_out.AddYears(-1)}'  AND [location] = 'Kiosk';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[42].Cells[2].Value = Math.Round(100 - (temp3 / (temp2 / 100)), 2);

                    //---------------------------------------Table service

                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Table service';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[43].Cells[2].Value = Math.Round((temp3 / temp2) * 100, 2);

                    sql = $"SELECT COUNT([index])\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Table service';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    dataGridView1.Rows[44].Cells[2].Value = Math.Round(Convert.ToDouble(temp.ItemArray[0]), 2);

                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'   AND [location] = 'Table service';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Table service';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[45].Cells[2].Value = Math.Round(temp2 / temp3, 2);

                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Table service';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT SUM(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in.AddYears(-1)}' AND date_And_Time <= '{report.date_out.AddYears(-1)}'  AND [location] = 'Table service';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[46].Cells[2].Value = Math.Round(100 - (temp3 / (temp2 / 100)), 2);

                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in}' AND date_And_Time <= '{report.date_out}'  AND [location] = 'Table service';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp2 = Convert.ToDouble(temp.ItemArray[0]);
                    sql = $"SELECT COUNT(amount)\r\nFROM Sales\r\nWHERE date_And_Time >= '{report.date_in.AddYears(-1)}' AND date_And_Time <= '{report.date_out.AddYears(-1)}'  AND [location] = 'Table service';";
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        adapter = new SqlDataAdapter(sql, connection);
                        ds = new DataSet();
                        adapter.Fill(ds);
                        temp = ds.Tables[0].Rows[0];
                        connection.Close();
                    }
                    temp3 = Convert.ToDouble(temp.ItemArray[0]);
                    dataGridView1.Rows[47].Cells[2].Value = Math.Round(100 - (temp3 / (temp2 / 100)), 2);
                    break;
                case "Sales_analise":
                    break;
                case "Report_prod":
                    break;
                case "Crew_labor":
                    break;
                case "GCPCH_report":
                    break;
                case "MOP_recap":
                    dataGridView2.Show();
                    dataGridView1.Hide();
                    dataGridView2.ColumnCount = 26;
                    dataGridView2.RowCount = 4;
                    dataGridView2.Rows[0].Cells[0].Value = "№";
                    dataGridView2.Rows[0].Cells[1].Value = "ПБО";
                    dataGridView2.Rows[0].Cells[4].Value = "За";
                    dataGridView2.Rows[0].Cells[5].Value = "период";
                    dataGridView2.Rows[0].Cells[11].Value = "С начала";
                    dataGridView2.Rows[0].Cells[12].Value = "года";
                    dataGridView2.Rows[0].Cells[19].Value = "Способы";
                    dataGridView2.Rows[0].Cells[20].Value = "получения";
                    dataGridView2.Rows[0].Cells[21].Value = "заказов";
                    dataGridView2.Rows[1].Cells[17].Value = "На";
                    dataGridView2.Rows[1].Cells[18].Value = "прилавке";
                    dataGridView2.Rows[1].Cells[19].Value = "на подносе";
                    dataGridView2.Rows[1].Cells[22].Value = "На";
                    dataGridView2.Rows[1].Cells[23].Value = "прилавке";
                    dataGridView2.Rows[1].Cells[24].Value = "с собой";
                    dataGridView2.Rows[2].Cells[2].Value = "Чистый ТО\nMOP";
                    dataGridView2.Rows[2].Cells[3].Value = "GC MOP";
                    dataGridView2.Rows[2].Cells[4].Value = "Чистый Ср.чек\nMOP";
                    dataGridView2.Rows[2].Cells[5].Value = "Comp MOP\nNet Sales %";
                    dataGridView2.Rows[2].Cells[6].Value = "Comp MOP\nGC %";
                    dataGridView2.Rows[2].Cells[7].Value = "% MOP";
                    dataGridView2.Rows[2].Cells[8].Value = "Среднедневное\nGC MOP";
                    dataGridView2.Rows[2].Cells[9].Value = "Чистый ТО\nMOP";
                    dataGridView2.Rows[2].Cells[10].Value = "GC MOP";
                    dataGridView2.Rows[2].Cells[11].Value = "Чистый Ср.чек\nMOP";
                    dataGridView2.Rows[2].Cells[12].Value = "Comp MOP\nNet Sales %";
                    dataGridView2.Rows[2].Cells[13].Value = "Comp MOP\nGC %";
                    dataGridView2.Rows[2].Cells[14].Value = "% MOP";
                    dataGridView2.Rows[2].Cells[15].Value = "Среднедневное\nGC MOP";
                    dataGridView2.Rows[2].Cells[16].Value = "% MOP";
                    dataGridView2.Rows[2].Cells[17].Value = "Среднедневное\nGC";
                    dataGridView2.Rows[2].Cells[18].Value = "Чистый Ср.чек";
                    dataGridView2.Rows[2].Cells[19].Value = "Comp Sales\n%";
                    dataGridView2.Rows[2].Cells[20].Value = "Comp GC\n%";
                    dataGridView2.Rows[2].Cells[21].Value = "% MOP";
                    dataGridView2.Rows[2].Cells[22].Value = "Среднедневное\nGC";
                    dataGridView2.Rows[2].Cells[23].Value = "Чистый Ср.чек";
                    dataGridView2.Rows[2].Cells[24].Value = "Comp Sales\n%";
                    dataGridView2.Rows[2].Cells[25].Value = "Comp GC\n%";

                    dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dataGridView2.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    break;
                case "Expense_stat":
                    break;
                case "Standart_PL":
                    break;
                case "Budget_PL":
                    break;
                case "MOP_turn":
                    break;
                case "Busieness_indicators":
                    break;
                case "Shift_result":
                    break;
                default:
                    break;
            }


        }

        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            switch(rep.type)
            {
                case "Recap":
                    if (e.ColumnIndex == 0 && e.RowIndex == 0)
                        e.AdvancedBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
                    if (e.ColumnIndex == 0 && (e.RowIndex >= 2 && e.RowIndex <= 9))
                    {
                        e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    }
                    if (e.ColumnIndex == 0 && e.RowIndex == 11)
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    if (e.ColumnIndex == 0 && (e.RowIndex >= 13 && e.RowIndex <= 15))
                    {
                        e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    }
                    if (e.ColumnIndex == 0 && (e.RowIndex >= 17 && e.RowIndex <= 19))
                    {
                        e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    }
                    if (e.ColumnIndex == 0 && (e.RowIndex >= 21 && e.RowIndex <= 24))
                    {
                        e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    }
                    if (e.ColumnIndex == 0 && (e.RowIndex >= 26 && e.RowIndex <= 29))
                    {
                        e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    }
                    if (e.ColumnIndex == 0 && e.RowIndex == 31)
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    if (e.ColumnIndex == 0 && (e.RowIndex >= 33 && e.RowIndex <= 36))
                    {
                        e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    }
                    if (e.ColumnIndex == 0 && (e.RowIndex >= 38 && e.RowIndex <= 41))
                    {
                        e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    }
                    if (e.ColumnIndex == 0 && (e.RowIndex >= 43 && e.RowIndex <= 46))
                    {
                        e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    }
                    if (e.ColumnIndex == 0 && (e.RowIndex >= 48 && e.RowIndex <= 51))
                    {
                        e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    }
                    break;
                case "Sales_analise":

                    break;
                case "Report_prod":
                    break;
                case "Crew_labor":
                    break;
                case "GCPCH_report":
                    break;
                case "MOP_recap":
                    if (e.ColumnIndex == 0 && e.RowIndex == 0)
                    {
                        e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    }
                    if (e.ColumnIndex == 0 && e.RowIndex == 1)
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    if (e.ColumnIndex == 1 && e.RowIndex == 0)
                    {
                        e.AdvancedBorderStyle.Top = DataGridViewAdvancedCellBorderStyle.None;
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    }
                    if (e.ColumnIndex == 1 && e.RowIndex == 1)
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;

                    if ((e.ColumnIndex >= 2 && e.ColumnIndex <= 8) && e.RowIndex == 0)
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    if ((e.ColumnIndex >= 2 && e.ColumnIndex <= 7) && (e.RowIndex == 0 || e.RowIndex == 1))
                        e.AdvancedBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
                    if ((e.ColumnIndex >= 9 && e.ColumnIndex <= 15) && e.RowIndex == 0)
                        e.AdvancedBorderStyle.Bottom = DataGridViewAdvancedCellBorderStyle.None;
                    if ((e.ColumnIndex >= 9 && e.ColumnIndex <= 14) && (e.RowIndex == 0 || e.RowIndex == 1))
                        e.AdvancedBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
                    if ((e.ColumnIndex >= 16 && e.ColumnIndex <= 26) && e.RowIndex == 0)
                        e.AdvancedBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
                    if ((e.ColumnIndex >= 16 && e.ColumnIndex <= 19) && e.RowIndex == 1)
                        e.AdvancedBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
                    if ((e.ColumnIndex >= 21 && e.ColumnIndex <= 26) && e.RowIndex == 1)
                        e.AdvancedBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;


                    break;
                case "Expense_stat":
                    break;
                case "Standart_PL":
                    break;
                case "Budget_PL":
                    break;
                case "MOP_turn":
                    break;
                case "Busieness_indicators":
                    break;
                case "Shift_result":
                    break;
                default:
                    break;
            }
        }

        private void fileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            gridStyle.ShowDialog();
        }
    }
}
