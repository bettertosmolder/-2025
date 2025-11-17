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
    public partial class frmLabel : Form
    {
        public int idworker;
        public frmLabel()
        {
            InitializeComponent();
        }

        private void frmLabel_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Отметка". При необходимости она может быть перемещена или удалена.
            this.отметкаTableAdapter.Fill(this.defaultDataSet.Отметка);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.отметкаTableAdapter.Fill(this.defaultDataSet.Отметка);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            отметкаTableAdapter.Update(defaultDataSet.Отметка);
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            отметкаBindingSource.AddNew();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Удалить запись?", "Диалог удаления записи", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes) //Если нажал Да
            {
                отметкаBindingSource.RemoveCurrent();
            }
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            return;
        }
    }
}
