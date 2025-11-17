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


    public partial class frmService : Form
    {
        public int idworker;

        public frmService()
        {
            InitializeComponent();
        }

        private void frmService_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Услуга". При необходимости она может быть перемещена или удалена.
            this.услугаTableAdapter.Fill(this.defaultDataSet.Услуга);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.услугаTableAdapter.Fill(this.defaultDataSet.Услуга);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            услугаTableAdapter.Update(defaultDataSet.Услуга);
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            услугаBindingSource.AddNew();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Удалить запись?", "Диалог удаления записи", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes) //Если нажал Да
            {
                услугаBindingSource.RemoveCurrent();
            }
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            return;
        }
    }
}
