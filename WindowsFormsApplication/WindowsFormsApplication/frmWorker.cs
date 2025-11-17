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
    public partial class frmWorker : Form
    {
        public frmWorker()
        {
            InitializeComponent();
        }

       

        private void button4_Click(object sender, EventArgs e)
        {
            this.сотрудникTableAdapter.Fill(this.defaultDataSet.Сотрудник);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Удалить запись?", "Диалог удаления записи", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes) //Если нажал Да
            {
                сотрудникBindingSource.RemoveCurrent();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            сотрудникBindingSource.AddNew();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            сотрудникTableAdapter.Update(defaultDataSet.Сотрудник);
        }

        private void frmWorker_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Сотрудник". При необходимости она может быть перемещена или удалена.
            this.сотрудникTableAdapter.Fill(this.defaultDataSet.Сотрудник);

        }

        private void button5_Click(object sender, EventArgs e)
        {
            
        }
    }
}
