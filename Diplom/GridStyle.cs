using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Diplom
{
    public partial class GridStyle : Form
    {
        DataGridView gridView1;
        DataGridView gridView2;
        DataGridView gridView3;
        DataGridView gridView4;
        DataGridView gridView5;
        DataGridView gridView6;
        DataGridView gridView7;
        DataGridView gridView8;
        DataGridView gridView9;
        DataGridView gridView10;
        DataGridView gridView11;
        DataGridView gridView12;

        public GridStyle()
        {
            InitializeComponent();
            gridView1 = new DataGridView();
            this.gridView1.CellPainting += new System.Windows.Forms.DataGridViewCellPaintingEventHandler(this.gridView1_CellPainting);
            gridView1.RowCount = 53;
            gridView1.ColumnCount = 3;
            gridView2 = new DataGridView();
            gridView3 = new DataGridView();
            gridView4 = new DataGridView();
            gridView5 = new DataGridView();
            gridView6 = new DataGridView();
            gridView7 = new DataGridView();
            gridView8 = new DataGridView();
            gridView9 = new DataGridView();
            gridView10 = new DataGridView();
            gridView11 = new DataGridView();
            gridView12 = new DataGridView();


            dataGridView1.RowCount = 53;
            dataGridView1.ColumnCount = 3;

            dataGridView1.AutoGenerateColumns = false;
        }

        private void GridPaint()
        {
            //(DataGridViewCell)(gridView1.Rows[0].Cells[0]).AdvancedBorderStyle.
            for (int i = 0; i < gridView1.Rows.Count; i++)
            {
                for (int j = 0; j < gridView1.Columns.Count; j++)
                {

                }
            }
        }

        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.RowIndex == 0) 
                e.AdvancedBorderStyle.Right = DataGridViewAdvancedCellBorderStyle.None;
            if(e.ColumnIndex == 0 && (e.RowIndex >= 2 && e.RowIndex <= 9))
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
        }

        private void gridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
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
        }

        public DataGridView GetGrid1 { get { return gridView1; } }
        public DataGridView GetGrid2 { get { return gridView2; } }
        public DataGridView GetGrid3 { get {  return gridView3; } }
        public DataGridView GetGrid4 { get { return gridView4; } }
        public DataGridView GetGrid5 { get { return gridView5; } }
        public DataGridView GetGrid6 { get { return gridView6; } }
        public DataGridView GetGrid7 { get { return gridView7; } }
        public DataGridView GetGrid8 { get { return gridView8; } }
        public DataGridView GetGrid9 { get { return gridView9; } }
        public DataGridView GetGrid10 { get { return gridView10; } }
        public DataGridView GetGrid11 { get { return gridView11; } }
        public DataGridView GetGrid12 { get { return gridView12; } }

    }
}
