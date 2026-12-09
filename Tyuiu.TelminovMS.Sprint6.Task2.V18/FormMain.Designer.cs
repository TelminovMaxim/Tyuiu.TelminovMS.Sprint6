namespace Tyuiu.TelminovMS.Sprint6.Task2.V18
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
            labelStart = new Label();
            textBoxStart = new TextBox();
            labelTask = new Label();
            labelEnd = new Label();
            textBoxEnd = new TextBox();
            dataGridViewResult = new DataGridView();
            buttonDone = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).BeginInit();
            SuspendLayout();
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Font = new Font("Segoe UI", 14F);
            labelStart.Location = new Point(12, 91);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(112, 25);
            labelStart.TabIndex = 0;
            labelStart.Text = "Старт шага:";
            // 
            // textBoxStart
            // 
            textBoxStart.Font = new Font("Segoe UI", 14F);
            textBoxStart.Location = new Point(130, 88);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(100, 32);
            textBoxStart.TabIndex = 1;
            textBoxStart.Text = "-5";
            // 
            // labelTask
            // 
            labelTask.AutoSize = true;
            labelTask.Font = new Font("Segoe UI", 14F);
            labelTask.Location = new Point(12, 21);
            labelTask.Name = "labelTask";
            labelTask.Size = new Size(417, 25);
            labelTask.TabIndex = 2;
            labelTask.Text = "F(x) = 3cos(x)/(4x - 0.5) + sin(x) - 5x - 2 на [-5; 5]";
            // 
            // labelEnd
            // 
            labelEnd.AutoSize = true;
            labelEnd.Font = new Font("Segoe UI", 14F);
            labelEnd.Location = new Point(12, 150);
            labelEnd.Name = "labelEnd";
            labelEnd.Size = new Size(117, 25);
            labelEnd.TabIndex = 3;
            labelEnd.Text = "Конец шага:";
            // 
            // textBoxEnd
            // 
            textBoxEnd.Font = new Font("Segoe UI", 14F);
            textBoxEnd.Location = new Point(130, 147);
            textBoxEnd.Name = "textBoxEnd";
            textBoxEnd.Size = new Size(100, 32);
            textBoxEnd.TabIndex = 4;
            textBoxEnd.Text = "5";
            // 
            // dataGridViewResult
            // 
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult.Location = new Point(12, 205);
            dataGridViewResult.Name = "dataGridViewResult";
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.RowHeadersVisible = false;
            dataGridViewResult.Size = new Size(240, 150);
            dataGridViewResult.TabIndex = 5;
            // 
            // buttonDone
            // 
            buttonDone.Font = new Font("Segoe UI", 14F);
            buttonDone.Location = new Point(12, 389);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(145, 49);
            buttonDone.TabIndex = 6;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonDone);
            Controls.Add(dataGridViewResult);
            Controls.Add(textBoxEnd);
            Controls.Add(labelEnd);
            Controls.Add(labelTask);
            Controls.Add(textBoxStart);
            Controls.Add(labelStart);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 2 | Вариант 18 | Тельминов М. С.";
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelStart;
        private TextBox textBoxStart;
        private Label labelTask;
        private Label labelEnd;
        private TextBox textBoxEnd;
        private DataGridView dataGridViewResult;
        private Button buttonDone;
    }
}
