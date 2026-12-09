using Tyuiu.TelminovMS.Sprint6.Task3.V26.Lib;

namespace Tyuiu.TelminovMS.Sprint6.Task3.V26
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();

        int[,] matrix = new int[5, 5]
        {
            {  16,  19,  17,   2,   8 },
            { -17,   8, -17,  -8,   1 },
            {  -7,  17,  -2,   1,  -3 },
            { -12,   0, -17,  15,   6 },
            {  17,  -6, -17,  18, -19 }
        };


        private void buttonDone_Click(object sender, EventArgs e)
        {
            int[,] res = ds.Calculate(matrix);
            dataGridViewMatrix.ColumnCount = matrix.GetLength(1);
            dataGridViewMatrix.RowCount = matrix.GetLength(0);

            for (int i = 0; i < res.GetLength(0); i++)
            {
                for (int j = 0; j < res.GetLength(1); j++)
                {
                    dataGridViewMatrix.Rows[i].Cells[j].Value = res[i, j];
                }
            }
            
        }



        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ИСТНб-26-1 Тельминов Максим Сергеевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


    }

}
