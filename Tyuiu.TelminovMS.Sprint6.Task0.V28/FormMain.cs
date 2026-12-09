using Tyuiu.TelminovMS.Sprint6.Task0.V28.Lib;

namespace Tyuiu.TelminovMS.Sprint6.Task0.V28
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }


        
        private void buttonCalc_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                int x = Convert.ToInt32(textBoxX.Text);
                double result = ds.Calculate(x);
                textBoxResult.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Ошибка при вычислении функции. Проверьте введенные данные.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
