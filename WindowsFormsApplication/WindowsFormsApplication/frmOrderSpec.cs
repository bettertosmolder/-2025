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
    public partial class frmOrderSpec : Form
    {
        public String idworker;

        public frmOrderSpec()
        {
            InitializeComponent();
        }

        private void frmOrderSpec_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Состояние". При необходимости она может быть перемещена или удалена.
            this.состояниеTableAdapter.Fill(this.defaultDataSet.Состояние);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Клиент". При необходимости она может быть перемещена или удалена.
            this.клиентTableAdapter.Fill(this.defaultDataSet.Клиент);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Отметка". При необходимости она может быть перемещена или удалена.
            this.отметкаTableAdapter.Fill(this.defaultDataSet.Отметка);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Облуживание". При необходимости она может быть перемещена или удалена.
            this.облуживаниеTableAdapter.Fill(this.defaultDataSet.Облуживание);
            облуживаниеBindingSource.Filter = "СотрудникНомер="+idworker;
            dateTimePicker1.Value = DateTime.Today;
            dateTimePicker2.Value = DateTime.Today;



            button8_Click(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.облуживаниеTableAdapter.Fill(this.defaultDataSet.Облуживание);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            облуживаниеTableAdapter.Update(defaultDataSet.Облуживание);
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            облуживаниеBindingSource.Filter = "СотрудникНомер=" + idworker;
            if (checkBox1.Checked)
                облуживаниеBindingSource.Filter = облуживаниеBindingSource.Filter + " and ДатаЗаявки>='" + dateTimePicker1.Value.ToString("dd-MM-yyyy") + "'";
            if (checkBox2.Checked)
                облуживаниеBindingSource.Filter = облуживаниеBindingSource.Filter + " and ДатаЗаявки<='" + dateTimePicker2.Value.ToString("dd-MM-yyyy") + "'";
            if (comboBox1.Text.Length != 0)
                облуживаниеBindingSource.Filter = облуживаниеBindingSource.Filter + " and КлиентНомер=" + Convert.ToString(comboBox1.SelectedValue);
            if (comboBox2.Text.Length != 0)
                облуживаниеBindingSource.Filter = облуживаниеBindingSource.Filter + " and ОтметкаНомер=" + Convert.ToString(comboBox2.SelectedValue);
            if (comboBox3.Text.Length != 0)
                облуживаниеBindingSource.Filter = облуживаниеBindingSource.Filter + " and СостояниеНомер=" + Convert.ToString(comboBox3.SelectedValue);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "";
            comboBox2.Text = "";
            comboBox3.Text = "";
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            облуживаниеBindingSource.Filter = "СотрудникНомер=" + idworker;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (облуживаниеBindingSource.Count == 0)
            {
                MessageBox.Show("Ошибка экспорта в Excel! Нет данных!");
                return;
            }

            {// создаем приложение Excel 
                Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();
                // создаем новую книгу 
                Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);
                // создаем новый лист 
                Microsoft.Office.Interop.Excel._Worksheet worksheet = null;
                // приложение видимо 
                app.Visible = true;
                // связь с листом 
                worksheet = (Microsoft.Office.Interop.Excel._Worksheet)workbook.ActiveSheet;
                // переименование листа 
                worksheet.Name = "Заявки от " + DateTime.Today.ToString("dd-MM-yyyy");

                worksheet.Cells[2, 4] = "Заявки от " + DateTime.Today.ToString("dd-MM-yyyy");
                int offset = 4;

                // выводим заголовок 
                for (int i = 1; i < dataGridView1.Columns.Count + 1; i++)
                { worksheet.Cells[1 + offset, i] = dataGridView1.Columns[i - 1].HeaderText; }
                // экспорт данных 
                for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
                {
                    for (int j = 0; j < dataGridView1.Columns.Count; j++)
                    { worksheet.Cells[i + 2 + offset, j + 1] = dataGridView1.Rows[i].Cells[j].FormattedValue.ToString(); }
                }

                worksheet.Range["A" + Convert.ToString(1 + offset) + ":I" + Convert.ToString(dataGridView1.Rows.Count + offset)].Borders.LineStyle = 1;

                // устанавливаем жирный шрифт для заголовков 


                Microsoft.Office.Interop.Excel.Range rng = (Microsoft.Office.Interop.Excel.Range)worksheet.Rows[2];
                rng.Font.Bold = true;
                rng = (Microsoft.Office.Interop.Excel.Range)worksheet.Rows[5];
                rng.Font.Bold = true;

                // авто-размер столбцов 
                worksheet.Columns.AutoFit();

                // сохранение файла 
                workbook.SaveAs("Заявки от " + DateTime.Today.ToString("dd-MM-yyyy") + ".xlsx", Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

            }
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            return;
        }
    }
}
