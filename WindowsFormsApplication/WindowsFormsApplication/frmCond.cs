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
    public partial class frmCond : Form
    {
        public int idworker;
        public frmCond()
        {
            InitializeComponent();
        }

        private void frmCond_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Состояние". При необходимости она может быть перемещена или удалена.
            this.состояниеTableAdapter.Fill(this.defaultDataSet.Состояние);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.состояниеTableAdapter.Fill(this.defaultDataSet.Состояние);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            состояниеTableAdapter.Update(defaultDataSet.Состояние);
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            состояниеBindingSource.AddNew();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Удалить запись?", "Диалог удаления записи", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes) //Если нажал Да
            {
                состояниеBindingSource.RemoveCurrent();
            }
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            return;
        }
    }
}
