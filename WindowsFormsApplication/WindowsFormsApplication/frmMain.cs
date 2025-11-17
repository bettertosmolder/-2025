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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
           

        }

        private void button1_Click(object sender, EventArgs e)
        {
            сотрудникTableAdapter.Fill(defaultDataSet.Сотрудник);

            bindingSource1.Filter = "Логин='" + textBox1.Text + "' and Пароль='" + maskedTextBox1.Text + "'";
            DataRowView drw = bindingSource1.Current as DataRowView;

            if (drw == null)
            {
                textBox1.Clear();
                maskedTextBox1.Clear();
                MessageBox.Show("Пароль введен неверно!");
            }
            else
            {
                textBox1.Clear();
                maskedTextBox1.Clear();


                if (drw["ПраваДоступа"] as string == "Администратор")
                {
                    frmWorker newForm = new frmWorker();
                    newForm.Show();
                }
                if (drw["ПраваДоступа"] as string == "Менеджер")
                {

                    textBox1.Visible = false;
                    maskedTextBox1.Visible = false;
                    menuItem1.Visible = true;
                    menuItem6.Visible = true;
                    button1.Visible = false;
 
                    
                }

                if (drw["ПраваДоступа"] as string == "Исполнитель")
                {
                    frmOrderSpec newForm = new frmOrderSpec();
                    newForm.Text = "Заявки в режиме исполнителя (" + drw["ФИО"].ToString()+")";
                    newForm.idworker = drw["СотрудникНомер"].ToString();
                    newForm.Show();                   
                }
            }
        }

        private void menuItem9_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void menuItem7_Click(object sender, EventArgs e)
        {
            frmOrderManager newForm = new frmOrderManager();
            newForm.Show();
        }

        private void menuItem4_Click(object sender, EventArgs e)
        {
            frmCond newForm = new frmCond();
            newForm.Show();
        }

        private void menuItem2_Click(object sender, EventArgs e)
        {
            frmService newForm = new frmService();
            newForm.Show();
        }

        private void menuItem5_Click(object sender, EventArgs e)
        {
            frmLabel newForm = new frmLabel();
            newForm.Show();
        }

        private void menuItem3_Click(object sender, EventArgs e)
        {
            frmClient newForm = new frmClient();
            newForm.Show();
        }



        private void menuItem12_Click(object sender, EventArgs e)
        {
            frmDevice newForm = new frmDevice();
            newForm.Show();
        }

        private void menuItem11_Click(object sender, EventArgs e)
        {
            frmMaterial newForm = new frmMaterial();
            newForm.Show();
        }
    }
}
