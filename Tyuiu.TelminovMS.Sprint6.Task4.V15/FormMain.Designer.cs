namespace Tyuiu.TelminovMS.Sprint6.Task4.V15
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
            groupBoxTask = new GroupBox();
            labelTask = new Label();
            groupBoxControl = new GroupBox();
            textBoxEnd = new TextBox();
            labelEnd = new Label();
            textBoxStart = new TextBox();
            labelStart = new Label();
            buttonDone = new Button();
            buttonSave = new Button();
            buttonHelp = new Button();
            groupBoxOutput = new GroupBox();
            textBoxResult = new TextBox();
            chartFunction = new System.Windows.Forms.DataVisualization.Charting.Chart();
            groupBoxTask.SuspendLayout();
            groupBoxControl.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask
            // 
            groupBoxTask.Controls.Add(labelTask);
            groupBoxTask.Location = new Point(12, 12);
            groupBoxTask.Name = "groupBoxTask";
            groupBoxTask.Size = new Size(250, 74);
            groupBoxTask.TabIndex = 0;
            groupBoxTask.TabStop = false;
            groupBoxTask.Text = "Условие";
            // 
            // labelTask
            // 
            labelTask.AutoSize = true;
            labelTask.Location = new Point(0, 21);
            labelTask.Name = "labelTask";
            labelTask.Size = new Size(224, 45);
            labelTask.TabIndex = 0;
            labelTask.Text = "Вычислить таблицу значений функции\r\nF(x) = sin(x) + 2x/3 - cos(x)*4x на [-5; 5] с \r\nшагом 1.";
            // 
            // groupBoxControl
            // 
            groupBoxControl.Controls.Add(textBoxEnd);
            groupBoxControl.Controls.Add(labelEnd);
            groupBoxControl.Controls.Add(textBoxStart);
            groupBoxControl.Controls.Add(labelStart);
            groupBoxControl.Location = new Point(279, 12);
            groupBoxControl.Name = "groupBoxControl";
            groupBoxControl.Size = new Size(273, 74);
            groupBoxControl.TabIndex = 1;
            groupBoxControl.TabStop = false;
            groupBoxControl.Text = "Управление";
            // 
            // textBoxEnd
            // 
            textBoxEnd.Location = new Point(169, 26);
            textBoxEnd.Name = "textBoxEnd";
            textBoxEnd.Size = new Size(42, 23);
            textBoxEnd.TabIndex = 3;
            textBoxEnd.Text = "5";
            // 
            // labelEnd
            // 
            labelEnd.AutoSize = true;
            labelEnd.Location = new Point(119, 29);
            labelEnd.Name = "labelEnd";
            labelEnd.Size = new Size(44, 15);
            labelEnd.TabIndex = 2;
            labelEnd.Text = "Конец:";
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(71, 25);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(42, 23);
            textBoxStart.TabIndex = 1;
            textBoxStart.Text = "-5";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(13, 28);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(52, 15);
            labelStart.TabIndex = 0;
            labelStart.Text = "Начало:";
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(563, 12);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(111, 74);
            buttonDone.TabIndex = 2;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(680, 12);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(111, 74);
            buttonSave.TabIndex = 3;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(797, 12);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(111, 74);
            buttonHelp.TabIndex = 4;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(textBoxResult);
            groupBoxOutput.Location = new Point(12, 92);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(250, 346);
            groupBoxOutput.TabIndex = 5;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных";
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(6, 22);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(229, 318);
            textBoxResult.TabIndex = 0;
            // 
            // chartFunction
            // 
            chartArea1.Name = "ChartArea1";
            chartFunction.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartFunction.Legends.Add(legend1);
            chartFunction.Location = new Point(279, 92);
            chartFunction.Name = "chartFunction";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartFunction.Series.Add(series1);
            chartFunction.Size = new Size(629, 340);
            chartFunction.TabIndex = 6;
            chartFunction.Text = "График функции";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(915, 450);
            Controls.Add(chartFunction);
            Controls.Add(groupBoxOutput);
            Controls.Add(buttonHelp);
            Controls.Add(buttonSave);
            Controls.Add(buttonDone);
            Controls.Add(groupBoxControl);
            Controls.Add(groupBoxTask);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 4 | Вариант 15 | Тельминов М. С.";
            groupBoxTask.ResumeLayout(false);
            groupBoxTask.PerformLayout();
            groupBoxControl.ResumeLayout(false);
            groupBoxControl.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)chartFunction).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask;
        private Label labelTask;
        private GroupBox groupBoxControl;
        private Label labelStart;
        private TextBox textBoxEnd;
        private Label labelEnd;
        private TextBox textBoxStart;
        private Button buttonDone;
        private Button buttonSave;
        private Button buttonHelp;
        private GroupBox groupBoxOutput;
        private TextBox textBoxResult;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFunction;
    }
}
