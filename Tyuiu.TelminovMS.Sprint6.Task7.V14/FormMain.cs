using Tyuiu.TelminovMS.Sprint6.Task7.V14.Lib;

namespace Tyuiu.TelminovMS.Sprint6.Task7.V14
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask.ShowDialog() == DialogResult.OK)
            {
                string[] lines = File.ReadAllLines(openFileDialogTask.FileName);
                int rows = lines.Length;
                int cols = lines[0].Split(';').Length;

                dataGridViewIn.RowCount = rows;
                dataGridViewIn.ColumnCount = cols;
                dataGridViewOut.RowCount = rows;
                dataGridViewOut.ColumnCount = cols;

                for (int r = 0; r < rows; r++)
                {
                    string[] nums = lines[r].Split(';');
                    for (int c = 0; c < cols; c++)
                    {
                        dataGridViewIn.Rows[r].Cells[c].Value = nums[c];
                    }
                }

                buttonDone.Enabled = true;
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            int[,] matrix = ds.GetMatrix(openFileDialogTask.FileName);

            for (int r = 0; r < matrix.GetLength(0); r++)
            {
                for (int c = 0; c < matrix.GetLength(1); c++)
                {
                    dataGridViewOut.Rows[r].Cells[c].Value = matrix[r, c];
                }
            }

            buttonSaveFile.Enabled = true;
        }

        private void buttonSaveFile_Click(object sender, EventArgs e)
        {
            saveFileDialogMatrix.FileName = "OutPutFileTask7.csv";

            if (saveFileDialogMatrix.ShowDialog() == DialogResult.OK)
            {
                int rows = dataGridViewOut.RowCount;
                int cols = dataGridViewOut.ColumnCount;
                string[] lines = new string[rows];

                for (int r = 0; r < rows; r++)
                {
                    string[] row = new string[cols];
                    for (int c = 0; c < cols; c++)
                    {
                        row[c] = dataGridViewOut.Rows[r].Cells[c].Value.ToString();
                    }
                    lines[r] = string.Join(";", row);
                }

                File.WriteAllLines(saveFileDialogMatrix.FileName, lines);
            }
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 7 выполнил студент группы ИСТНб-26-1 Тельминов Максим Сергеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}