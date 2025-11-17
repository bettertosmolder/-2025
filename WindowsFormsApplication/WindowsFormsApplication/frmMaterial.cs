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

    public partial class frmMaterial : Form
    {
        public int idworker;

        public frmMaterial()
        {
            InitializeComponent();
        }

        private void frmMaterial_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Материал". При необходимости она может быть перемещена или удалена.
            this.материалTableAdapter.Fill(this.defaultDataSet.Материал);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.материалTableAdapter.Fill(this.defaultDataSet.Материал);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.материалTableAdapter.Update(this.defaultDataSet.Материал);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            материалBindingSource.AddNew();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Удалить запись?", "Диалог удаления записи", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes) //Если нажал Да
            {
                материалBindingSource.RemoveCurrent();
            }
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            return;
        }
    }
}
