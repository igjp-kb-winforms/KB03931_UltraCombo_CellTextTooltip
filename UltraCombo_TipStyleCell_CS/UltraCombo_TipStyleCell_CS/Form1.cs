using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UltraCombo_TipStyleCell_CS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.UltraCombo1.DataSource = GetData();

            this.UltraCombo1.DisplayLayout.Override.TipStyleCell = Infragistics.Win.UltraWinGrid.TipStyle.Show;
        }

        public DataTable GetData()
        {
            DataTable table = new DataTable();

            table.Columns.Add("Col1", typeof(int));
            table.Columns.Add("Col2", typeof(string));
            table.Columns.Add("Col4", typeof(DateTime));

            table.Rows.Add(1, "text", DateTime.Now);
            table.Rows.Add(2, "text", DateTime.Now);
            table.Rows.Add(3, "text but this is long text in the cell", DateTime.Now);
            table.Rows.Add(4, "text", DateTime.Now);
            table.Rows.Add(5, "text", DateTime.Now);
            return table;
        }
    }
}
