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
    public partial class frmDevice : Form
    {
        public int idworker;

        public frmDevice()
        {
            InitializeComponent();
        }

        private void frmAuto_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Оборудование". При необходимости она может быть перемещена или удалена.
            this.оборудованиеTableAdapter.Fill(this.defaultDataSet.Оборудование);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.оборудованиеTableAdapter.Fill(this.defaultDataSet.Оборудование);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.оборудованиеTableAdapter.Update(this.defaultDataSet.Оборудование);
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            оборудованиеBindingSource.AddNew();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Удалить запись?", "Диалог удаления записи", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes) //Если нажал Да
            {
                оборудованиеBindingSource.RemoveCurrent();
            }
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            return;
        }
    }
}
