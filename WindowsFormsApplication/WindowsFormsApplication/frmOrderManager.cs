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
    public partial class frmOrderManager : Form
    {
        public int idworker;

        public frmOrderManager()
        {
            InitializeComponent();
        }



        private void button5_Click(object sender, EventArgs e)
        {

            if (заказBindingSource.Count == 0)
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
                worksheet = (Microsoft.Office.Interop.Excel._Worksheet) workbook.ActiveSheet;


                int idorder = Convert.ToInt16( dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].FormattedValue); 

                // переименование листа 
                worksheet.Name = "Акт приемки №" + idorder.ToString();

                worksheet.Cells[2, 3] = "Акт приемки №" + idorder.ToString();

                worksheet.Cells[4, 1] = "Дата приемки:";
                worksheet.Cells[4, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[1].FormattedValue.ToString();
                worksheet.Cells[5, 1] = "Клиент:";
                worksheet.Cells[5, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[2].FormattedValue.ToString() + " (" + dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[3].FormattedValue.ToString()+")";
                worksheet.Cells[6, 1] = "Исполнитель:";
                worksheet.Cells[6, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[4].FormattedValue.ToString();
                worksheet.Cells[7, 1] = "Состояние:";
                worksheet.Cells[7, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[5].FormattedValue.ToString();
                worksheet.Cells[8, 1] = "Дата готовности:";
                worksheet.Cells[8, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[6].FormattedValue.ToString();
                worksheet.Cells[9, 1] = "Примечание:";
                worksheet.Cells[10, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[7].FormattedValue.ToString();

                worksheet.Range["A4:B9"].Borders.LineStyle = 1;

                Microsoft.Office.Interop.Excel.Range rng;

                rng = (Microsoft.Office.Interop.Excel.Range)worksheet.Rows[2];
                rng.Font.Bold = true;


                worksheet.Cells[12, 3] = "Подпись заказчика   ______________________";
                worksheet.Cells[12, 4] = "Подпись исполнителя ______________________";

                worksheet.Range["C12:D12"].Borders.LineStyle = 1;

                // авто-размер столбцов 
                worksheet.Columns.AutoFit();

                // сохранение файла 
                //workbook.SaveAs("Акт приемки №" + dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].FormattedValue.ToString() + ".xlsx", Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

            }
        
        }


        private void frmOrderManager_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.МатериалыЗаявки". При необходимости она может быть перемещена или удалена.
            this.материалыЗаявкааTableAdapter.Fill(this.defaultDataSet.МатериалыЗаявки);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Оборудование". При необходимости она может быть перемещена или удалена.
            this.оборудованиеTableAdapter.Fill(this.defaultDataSet.Оборудование);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Облуживание". При необходимости она может быть перемещена или удалена.
            this.облуживаниеTableAdapter.Fill(this.defaultDataSet.Облуживание);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Состояние". При необходимости она может быть перемещена или удалена.
            this.состояниеTableAdapter.Fill(this.defaultDataSet.Состояние);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Сотрудник". При необходимости она может быть перемещена или удалена.
            this.СотрудникTableAdapter.Fill(this.defaultDataSet.Сотрудник);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Клиент". При необходимости она может быть перемещена или удалена.
            this.клиентTableAdapter.Fill(this.defaultDataSet.Клиент);
            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Заявка". При необходимости она может быть перемещена или удалена.
            this.заказTableAdapter.Fill(this.defaultDataSet.Заявка);

            dateTimePicker1.Value = DateTime.Today;
            dateTimePicker2.Value = DateTime.Today;

            сотрудникBindingSource.Filter = "ПраваДоступа = 'Исполнитель'";
            сотрудникBindingSource1.Filter = "ПраваДоступа = 'Исполнитель'";

            button8_Click(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {

            // TODO: данная строка кода позволяет загрузить данные в таблицу "defaultDataSet.Заявка". При необходимости она может быть перемещена или удалена.
            this.заказTableAdapter.Fill(this.defaultDataSet.Заявка);
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            заказTableAdapter.Update(defaultDataSet.Заявка);
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            заказBindingSource.AddNew();

            dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[1].Value = DateTime.Today;
            dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[6].Value = DateTime.Today;


        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Удалить запись?", "Диалог удаления записи", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes) //Если нажал Да
            {
                заказBindingSource.RemoveCurrent();
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            comboBox1.Text = "";
            comboBox2.Text = "";
            comboBox3.Text = "";

            checkBox1.Checked = false;
            checkBox2.Checked = false;
            заказBindingSource.Filter = "ЗаявкаНомер=ЗаявкаНомер";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            заказBindingSource.Filter = "ЗаявкаНомер=ЗаявкаНомер";
            if (checkBox1.Checked)
                заказBindingSource.Filter = заказBindingSource.Filter + " and ДатаЗаявки>='" + dateTimePicker1.Value.ToString("dd-MM-yyyy") + "'";
            if (checkBox2.Checked)
                заказBindingSource.Filter = заказBindingSource.Filter + " and ДатаЗаявки<='" + dateTimePicker2.Value.ToString("dd-MM-yyyy") + "'";
            if (comboBox1.Text.Length != 0)
                заказBindingSource.Filter = заказBindingSource.Filter + " and КлиентНомер=" + Convert.ToString(comboBox1.SelectedValue);
            if (comboBox2.Text.Length != 0)
                заказBindingSource.Filter = заказBindingSource.Filter + " and СотрудникНомер=" + Convert.ToString(comboBox2.SelectedValue);
            if (comboBox3.Text.Length != 0)
                заказBindingSource.Filter = заказBindingSource.Filter + " and СостояниеНомер=" + Convert.ToString(comboBox3.SelectedValue);
     
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (заказBindingSource.Count == 0)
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
                //workbook.SaveAs("Заявки от " + DateTime.Today.ToString("dd-MM-yyyy") + ".xlsx", Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            frmServicing newForm = new frmServicing();
            newForm.Text = "Услуги заявки №" + dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].FormattedValue.ToString();
            newForm.idorder = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].FormattedValue.ToString();
            newForm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            frmOrderMaterial newForm = new frmOrderMaterial();

            newForm.Text = "Материалы заявки №" + dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].FormattedValue.ToString();
            newForm.idorder = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].FormattedValue.ToString();
            newForm.Show();
        }

        private void dataGridView1_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            return;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (заказBindingSource.Count == 0)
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


                int idorder = Convert.ToInt16(dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].FormattedValue);

                // переименование листа 
                worksheet.Name = "Гарантийный талон №" + idorder.ToString();

                worksheet.Cells[2, 3] = "Гарантийный талон №" + idorder.ToString();

                worksheet.Cells[4, 1] = "Дата заявки:";

                worksheet.Cells[4, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[1].FormattedValue.ToString();
                worksheet.Cells[5, 1] = "Клиент:";
                worksheet.Cells[5, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[2].FormattedValue.ToString() + " (" + dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[3].FormattedValue.ToString() + ")";
                worksheet.Cells[6, 1] = "Исполнитель:";
                worksheet.Cells[6, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[4].FormattedValue.ToString();
                worksheet.Cells[7, 1] = "Состояние:";
                worksheet.Cells[7, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[5].FormattedValue.ToString();
                worksheet.Cells[8, 1] = "Дата готовности:";
                worksheet.Cells[8, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[6].FormattedValue.ToString();
                worksheet.Cells[9, 1] = "Примечание:";
                worksheet.Cells[10, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[7].FormattedValue.ToString();


                worksheet.Range["A4:B9"].Borders.LineStyle = 1;


                worksheet.Cells[11, 1] = "Услуги заявки:";


                worksheet.Cells[12, 1] = "Услуга";
                worksheet.Cells[12, 2] = "Отметка";
                worksheet.Cells[12, 3] = "Стоимость";


                int offset = 13;
                this.облуживаниеTableAdapter.Fill(this.defaultDataSet.Облуживание);
                облуживаниеBindingSource.Filter = "ЗаявкаНомер=" + idorder.ToString();
                int i, rowcount;
                rowcount = облуживаниеBindingSource.Count;
                облуживаниеBindingSource.MoveFirst();
                for (i = 0; i < rowcount; i++)
                {
                    DataRowView drw = облуживаниеBindingSource.Current as DataRowView;
                    worksheet.Cells[i + offset, 1] = drw["Наименование"].ToString();
                    worksheet.Cells[i + offset, 2] = drw["Отметка"].ToString();
                    worksheet.Cells[i + offset, 3] = drw["Стоимость"].ToString();
                    облуживаниеBindingSource.MoveNext();
                }


                Microsoft.Office.Interop.Excel.Range rng;
                double sum1 = 0, sum2 = 0;


                rng = worksheet.Range["C" + offset.ToString() + ":C" + (i + offset).ToString()];
                sum1 = app.WorksheetFunction.Sum(rng); //вычисляем сумму ячеек




                worksheet.Cells[(i + offset), 3] = sum1.ToString();

                offset = offset + rowcount;


                worksheet.Range["A12:C" + (offset).ToString()].Borders.LineStyle = 1;

                offset = offset + 2;


                worksheet.Cells[offset, 1] = "Материалы заявки:";
                offset++;
                worksheet.Cells[offset, 1] = "Материал";
                worksheet.Cells[offset, 2] = "Цена";
                worksheet.Cells[offset, 3] = "Количество";
                worksheet.Cells[offset, 4] = "Стоимость";


                offset++;

                this.материалыЗаявкааTableAdapter.Fill(this.defaultDataSet.МатериалыЗаявки);
                материалыЗаявкааBindingSource.Filter = "ЗаявкаНомер=" + idorder.ToString();

                rowcount = материалыЗаявкааBindingSource.Count;
                материалыЗаявкааBindingSource.MoveFirst();
                for (i = 0; i < rowcount; i++)
                {
                    DataRowView drw = материалыЗаявкааBindingSource.Current as DataRowView;
                    worksheet.Cells[i + offset, 1] = drw["Материал"].ToString();
                    worksheet.Cells[i + offset, 2] = drw["Цена"].ToString();
                    worksheet.Cells[i + offset, 3] = drw["Количество"].ToString();
                    worksheet.Cells[i + offset, 4] = drw["Стоимость"].ToString();
                    материалыЗаявкааBindingSource.MoveNext();
                }




                rng = worksheet.Range["D" + offset.ToString() + ":D" + (i + offset).ToString()];
                sum2 = app.WorksheetFunction.Sum(rng); //вычисляем сумму ячеек




                worksheet.Cells[(i + offset), 4] = sum2.ToString();

                offset = offset + rowcount;


                worksheet.Range["A" + (offset - rowcount - 1).ToString() + ":D" + (offset).ToString()].Borders.LineStyle = 1;



                // устанавливаем жирный шрифт для заголовков 
                rng = (Microsoft.Office.Interop.Excel.Range)worksheet.Rows[2];
                rng.Font.Bold = true;
                rng = (Microsoft.Office.Interop.Excel.Range)worksheet.Rows[11];
                rng.Font.Bold = true;
                rng = (Microsoft.Office.Interop.Excel.Range)worksheet.Rows[12];
                rng.Font.Bold = true;
                rng = (Microsoft.Office.Interop.Excel.Range)worksheet.Rows[offset - rowcount - 1];
                rng.Font.Bold = true;
                rng = (Microsoft.Office.Interop.Excel.Range)worksheet.Rows[offset - rowcount - 2];
                rng.Font.Bold = true;



                worksheet.Range["A4:A9"].Font.Bold = true;

                offset = offset + 2;
                worksheet.Cells[(offset), 1] = "Общая сумма заказа:";               
                // worksheet.Cells[(offset), 2] = (sum1 + sum2).ToString();
                worksheet.Cells[(offset), 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[8].FormattedValue.ToString();

                worksheet.Range["A"+ offset.ToString()+ ":A" + offset.ToString()].Font.Bold = true;
                worksheet.Range["A" + offset.ToString() + ":B"+ offset.ToString()].Borders.LineStyle = 1;

                offset = offset + 2;

                worksheet.Cells[(offset), 5] =  "Гарантия на работу: 30 дней.";
                worksheet.Cells[(offset), 6] = "Гарантия на материал: 60 дней.";

                worksheet.Range["E" + offset.ToString() + ":F" + offset.ToString()].Borders.LineStyle = 1;

                offset = offset + 2;

                worksheet.Cells[(offset), 5] = "Подпись заказчика   ______________________";
                worksheet.Cells[(offset), 6] = "Подпись исполнителя ______________________";

                worksheet.Range["E" + offset.ToString() + ":F" + offset.ToString()].Borders.LineStyle = 1;

                // авто-размер столбцов 
                worksheet.Columns.AutoFit();

                // сохранение файла 
                //workbook.SaveAs("Гарантийный талон №" + dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].FormattedValue.ToString() + ".xlsx", Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (заказBindingSource.Count == 0)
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


                int idorder = Convert.ToInt16(dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].FormattedValue);

                // переименование листа 
                worksheet.Name = "Акт выполненных работ №" + idorder.ToString();

                worksheet.Cells[2, 3] = "Акт выполненных работ №" + idorder.ToString();

                worksheet.Cells[4, 1] = "Дата заявки:";
                worksheet.Cells[4, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[1].FormattedValue.ToString();
                worksheet.Cells[5, 1] = "Клиент:";
                worksheet.Cells[5, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[2].FormattedValue.ToString() + " (" + dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[3].FormattedValue.ToString() + ")";
                worksheet.Cells[6, 1] = "Исполнитель:";
                worksheet.Cells[6, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[4].FormattedValue.ToString();
                worksheet.Cells[7, 1] = "Состояние:";
                worksheet.Cells[7, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[5].FormattedValue.ToString();
                worksheet.Cells[8, 1] = "Дата готовности:";
                worksheet.Cells[8, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[6].FormattedValue.ToString();
                worksheet.Cells[9, 1] = "Примечание:";
                worksheet.Cells[10, 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[7].FormattedValue.ToString();


                worksheet.Range["A4:B9"].Borders.LineStyle = 1;


                worksheet.Cells[11, 1] = "Услуги заявки:";


                worksheet.Cells[12, 1] = "Услуга";
                worksheet.Cells[12, 2] = "Отметка";
                worksheet.Cells[12, 3] = "Стоимость";


                int offset = 13;
                this.облуживаниеTableAdapter.Fill(this.defaultDataSet.Облуживание);
                облуживаниеBindingSource.Filter = "ЗаявкаНомер=" + idorder.ToString();
                int i, rowcount;
                rowcount = облуживаниеBindingSource.Count;
                облуживаниеBindingSource.MoveFirst();
                for (i = 0; i < rowcount; i++)
                {
                    DataRowView drw = облуживаниеBindingSource.Current as DataRowView;
                    worksheet.Cells[i + offset, 1] = drw["Наименование"].ToString();
                    worksheet.Cells[i + offset, 2] = drw["Отметка"].ToString();
                    worksheet.Cells[i + offset, 3] = drw["Стоимость"].ToString();
                    облуживаниеBindingSource.MoveNext();
                }


                Microsoft.Office.Interop.Excel.Range rng;
                double sum1 = 0, sum2 = 0;


                rng = worksheet.Range["C" + offset.ToString() + ":C" + (i + offset).ToString()];
                sum1 = app.WorksheetFunction.Sum(rng); //вычисляем сумму ячеек




                worksheet.Cells[(i + offset), 3] = sum1.ToString();

                offset = offset + rowcount;


                worksheet.Range["A12:C" + (offset).ToString()].Borders.LineStyle = 1;

                offset = offset + 2;


                worksheet.Cells[offset, 1] = "Материалы заявки:";
                offset++;
                worksheet.Cells[offset, 1] = "Материал";
                worksheet.Cells[offset, 2] = "Цена";
                worksheet.Cells[offset, 3] = "Количество";
                worksheet.Cells[offset, 4] = "Стоимость";


                offset++;

                this.материалыЗаявкааTableAdapter.Fill(this.defaultDataSet.МатериалыЗаявки);
                материалыЗаявкааBindingSource.Filter = "ЗаявкаНомер=" + idorder.ToString();

                rowcount = материалыЗаявкааBindingSource.Count;
                материалыЗаявкааBindingSource.MoveFirst();
                for (i = 0; i < rowcount; i++)
                {
                    DataRowView drw = материалыЗаявкааBindingSource.Current as DataRowView;
                    worksheet.Cells[i + offset, 1] = drw["Материал"].ToString();
                    worksheet.Cells[i + offset, 2] = drw["Цена"].ToString();
                    worksheet.Cells[i + offset, 3] = drw["Количество"].ToString();
                    worksheet.Cells[i + offset, 4] = drw["Стоимость"].ToString();
                    материалыЗаявкааBindingSource.MoveNext();
                }




                rng = worksheet.Range["D" + offset.ToString() + ":D" + (i + offset).ToString()];
                sum2 = app.WorksheetFunction.Sum(rng); //вычисляем сумму ячеек




                worksheet.Cells[(i + offset), 4] = sum2.ToString();

                offset = offset + rowcount;


                worksheet.Range["A" + (offset - rowcount - 1).ToString() + ":D" + (offset).ToString()].Borders.LineStyle = 1;



                // устанавливаем жирный шрифт для заголовков 
                rng = (Microsoft.Office.Interop.Excel.Range)worksheet.Rows[2];
                rng.Font.Bold = true;
                rng = (Microsoft.Office.Interop.Excel.Range)worksheet.Rows[11];
                rng.Font.Bold = true;
                rng = (Microsoft.Office.Interop.Excel.Range)worksheet.Rows[12];
                rng.Font.Bold = true;
                rng = (Microsoft.Office.Interop.Excel.Range)worksheet.Rows[offset - rowcount - 1];
                rng.Font.Bold = true;
                rng = (Microsoft.Office.Interop.Excel.Range)worksheet.Rows[offset - rowcount - 2];
                rng.Font.Bold = true;



                worksheet.Range["A4:A9"].Font.Bold = true;

                offset = offset + 2;
                worksheet.Cells[(offset), 1] = "Общая сумма заказа:";
                // worksheet.Cells[(offset), 2] = (sum1 + sum2).ToString();
                worksheet.Cells[(offset), 2] = dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[8].FormattedValue.ToString();
                worksheet.Range["A" + offset.ToString() + ":A" + offset.ToString()].Font.Bold = true;
                worksheet.Range["A" + offset.ToString() + ":B" + offset.ToString()].Borders.LineStyle = 1;

 
                offset = offset + 2;

                worksheet.Cells[(offset), 5] = "Подпись заказчика   ______________________";
                worksheet.Cells[(offset), 6] = "Подпись исполнителя ______________________";

                worksheet.Range["E" + offset.ToString() + ":F" + offset.ToString()].Borders.LineStyle = 1;

                // авто-размер столбцов 
                worksheet.Columns.AutoFit();

                // сохранение файла 
                //workbook.SaveAs("Акт выполненных работ №" + dataGridView1.Rows[dataGridView1.CurrentRow.Index].Cells[0].FormattedValue.ToString() + ".xlsx", Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

            }
        }
    }
}
