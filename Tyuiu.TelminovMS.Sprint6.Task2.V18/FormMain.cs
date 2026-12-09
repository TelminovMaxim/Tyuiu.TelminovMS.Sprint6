using System.Windows.Forms.VisualStyles;
using Tyuiu.TelminovMS.Sprint6.Task2.V18.Lib;

namespace Tyuiu.TelminovMS.Sprint6.Task2.V18
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
    
        DataService ds = new DataService();

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart.Text);
                int stopStep = Convert.ToInt32(textBoxEnd.Text);

                double[] valueArray = ds.GetMassFunction(startStep, stopStep);

                dataGridViewResult.ColumnCount = 2;
                dataGridViewResult.Columns[0].HeaderText = "X";
                dataGridViewResult.Columns[1].HeaderText = "f(x)";

                dataGridViewResult.Rows.Clear();

                for (int i = 0; i < valueArray.Length; i++)
                {
                    dataGridViewResult.Rows.Add(Convert.ToString(startStep), Convert.ToString(valueArray[i]));
                    startStep++;
                }
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    }
}