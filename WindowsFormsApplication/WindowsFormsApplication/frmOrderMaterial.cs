using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication
{
    public partial class frmOrderMaterial : Form
    {
        public String idorder;

        public frmOrderMaterial()
        {
            InitializeComponent();
        }

        private void frmOrderMaterial_Load(object sender, EventArgs e)
        {
            button4_Click(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.материалTableAdapter.Fill(this.defaultDataSet.Материал);
            this.материалыЗаявкааTableAdapter.Fill(this.defaultDataSet.МатериалыЗаявки);

            материалыЗаявкааBindingSource.Filter = "ЗаявкаНомер=" + idorder;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.материалыЗаявкааTableAdapter.Update(this.defaultDataSet.МатериалыЗаявки);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            материалыЗаявкааBindingSource.AddNew();

            DataRowView drw = материалыЗаявкааBindingSource.Current as DataRowView;
            drw["ЗаявкаНомер"] = idorder;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Удалить запись?", "Диалог удаления записи", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes) //Если нажал Да
            {
                материалыЗаявкааBindingSource.RemoveCurrent();
            }
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            return;
        }
    }
}
