using Tyuiu.TelminovMS.Sprint6.Task6.V7.Lib;

namespace Tyuiu.TelminovMS.Sprint6.Task6.V7
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        string openFilePath;
        DataService ds = new DataService();

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask.ShowDialog() == DialogResult.OK)
            {
                openFilePath = openFileDialogTask.FileName;
                textBoxIn.Text = File.ReadAllText(openFilePath);
                groupBoxIn.Text = "Ввод: " + openFileDialogTask.FileName;
                buttonDone.Enabled = true;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                textBoxOut.Text = ds.CollectTextFromFile(openFilePath);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обработке файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }
        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 6 выполнил студент группы ИСТНб-26-1 Тельминов Максим Сергеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
