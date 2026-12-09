namespace Tyuiu.TelminovMS.Sprint6.Task5.V4
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            panelTop = new Panel();
            buttonHelp = new Button();
            buttonOpenFile = new Button();
            buttonDone = new Button();
            groupBoxCondition = new GroupBox();
            label1 = new Label();
            panel1 = new Panel();
            groupBoxOutput = new GroupBox();
            dataGridViewNums = new DataGridView();
            panel2 = new Panel();
            chartDiag = new System.Windows.Forms.DataVisualization.Charting.Chart();
            panelTop.SuspendLayout();
            groupBoxCondition.SuspendLayout();
            panel1.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartDiag).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(buttonHelp);
            panelTop.Controls.Add(buttonOpenFile);
            panelTop.Controls.Add(buttonDone);
            panelTop.Controls.Add(groupBoxCondition);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1074, 77);
            panelTop.TabIndex = 0;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(956, 12);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(106, 58);
            buttonHelp.TabIndex = 1;
            buttonHelp.Text = "Справка";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.Location = new Point(831, 12);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(106, 58);
            buttonOpenFile.TabIndex = 1;
            buttonOpenFile.Text = "Открыть файл";
            buttonOpenFile.UseVisualStyleBackColor = true;
            buttonOpenFile.Click += buttonOpenFile_Click;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(704, 12);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(106, 58);
            buttonDone.TabIndex = 1;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // groupBoxCondition
            // 
            groupBoxCondition.Controls.Add(label1);
            groupBoxCondition.Location = new Point(3, 3);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Size = new Size(643, 67);
            groupBoxCondition.TabIndex = 0;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 19);
            label1.Name = "label1";
            label1.Size = new Size(631, 30);
            label1.TabIndex = 0;
            label1.Text = "Прочитать данные из файла InPutFileTask5V4.txt. Вывести в dataGridView все целые числа. Построить диаграмму \r\nпо этим значениям.";
            // 
            // panel1
            // 
            panel1.Controls.Add(groupBoxOutput);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 77);
            panel1.Name = "panel1";
            panel1.Size = new Size(213, 463);
            panel1.TabIndex = 1;
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(dataGridViewNums);
            groupBoxOutput.Dock = DockStyle.Fill;
            groupBoxOutput.Location = new Point(0, 0);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(213, 463);
            groupBoxOutput.TabIndex = 0;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных:";
            // 
            // dataGridViewNums
            // 
            dataGridViewNums.AllowUserToAddRows = false;
            dataGridViewNums.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewNums.Dock = DockStyle.Fill;
            dataGridViewNums.Location = new Point(3, 19);
            dataGridViewNums.Name = "dataGridViewNums";
            dataGridViewNums.ReadOnly = true;
            dataGridViewNums.RowHeadersVisible = false;
            dataGridViewNums.Size = new Size(207, 441);
            dataGridViewNums.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(chartDiag);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(213, 77);
            panel2.Name = "panel2";
            panel2.Size = new Size(861, 463);
            panel2.TabIndex = 2;
            // 
            // chartDiag
            // 
            chartArea1.Name = "ChartArea1";
            chartDiag.ChartAreas.Add(chartArea1);
            chartDiag.Dock = DockStyle.Fill;
            legend1.Name = "Legend1";
            chartDiag.Legends.Add(legend1);
            chartDiag.Location = new Point(0, 0);
            chartDiag.Name = "chartDiag";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartDiag.Series.Add(series1);
            chartDiag.Size = new Size(861, 463);
            chartDiag.TabIndex = 0;
            chartDiag.Text = "chart1";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1074, 540);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(panelTop);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 4 | Тельминов М. С.";
            panelTop.ResumeLayout(false);
            groupBoxCondition.ResumeLayout(false);
            groupBoxCondition.PerformLayout();
            panel1.ResumeLayout(false);
            groupBoxOutput.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewNums).EndInit();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chartDiag).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Button button2;
        private Button buttonOpenFile;
        private Button buttonDone;
        private GroupBox groupBoxCondition;
        private Label label1;
        private Panel panel1;
        private GroupBox groupBoxOutput;
        private Panel panel2;
        private DataGridView dataGridViewNums;

        private Button buttonHelp;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartDiag;
    }
}
