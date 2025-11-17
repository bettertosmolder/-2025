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
    public partial class frmServicing : Form
    {
        public String idorder;


        public frmServicing()
        {
            InitializeComponent();
        }

        private void frmServicing_Load(object sender, EventArgs e)
        {
            button4_Click(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {

            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Отметка". При необходимости она может быть перемещена или удалена.
            this.отметкаTableAdapter.Fill(this.defaultDataSet.Отметка);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Услуга". При необходимости она может быть перемещена или удалена.
            this.услугаTableAdapter.Fill(this.defaultDataSet.Услуга);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Облуживание". При необходимости она может быть перемещена или удалена.
            this.облуживаниеTableAdapter.Fill(this.defaultDataSet.Облуживание);

            облуживаниеBindingSource.Filter = "ЗаявкаНомер=" + idorder;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            облуживаниеTableAdapter.Update(defaultDataSet.Облуживание);
            this.облуживаниеTableAdapter.Fill(this.defaultDataSet.Облуживание);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            облуживаниеBindingSource.AddNew();

            DataRowView drw = облуживаниеBindingSource.Current as DataRowView;
            drw["ЗаявкаНомер"] = idorder;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Удалить запись?", "Диалог удаления записи", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes) //Если нажал Да
            {
                облуживаниеBindingSource.RemoveCurrent();
            }
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            return;
        }
    }
}
