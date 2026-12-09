using Tyuiu.TelminovMS.Sprint6.Task1.V5.Lib;

namespace Tyuiu.TelminovMS.Sprint6.Task1.V5
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
    
    private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                int startValue = Convert.ToInt32(textBoxStart.Text);
                int stopValue = Convert.ToInt32(textBoxEnd.Text);
                double[] result = ds.GetMassFunction(startValue, stopValue);
                textBoxResult.Text = "X\tf(x)" + Environment.NewLine;

                int x = startValue;
                for (int i = 0; i < result.Length; i++)
                {
                    textBoxResult.AppendText($"{x}\t{result[i]}" + Environment.NewLine);
                    x++;
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при вычислении функции. Проверьте введенные данные.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}