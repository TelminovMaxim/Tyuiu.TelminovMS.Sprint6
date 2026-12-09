namespace Tyuiu.TelminovMS.Sprint6.Task0.V28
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
            labelTask = new Label();
            labelX = new Label();
            textBoxX = new TextBox();
            labelResult = new Label();
            textBoxResult = new TextBox();
            buttonCalc = new Button();
            SuspendLayout();
            // 
            // labelTask
            // 
            labelTask.AutoSize = true;
            labelTask.Font = new Font("Segoe UI", 17F);
            labelTask.Location = new Point(35, 22);
            labelTask.Name = "labelTask";
            labelTask.Size = new Size(294, 31);
            labelTask.TabIndex = 1;
            labelTask.Text = "F(x) = 6.1x³ + 0.23x² + 1.04x";
            // 
            // labelX
            // 
            labelX.AutoSize = true;
            labelX.Font = new Font("Segoe UI", 17F);
            labelX.Location = new Point(35, 75);
            labelX.Name = "labelX";
            labelX.Size = new Size(123, 31);
            labelX.TabIndex = 2;
            labelX.Text = "Введите Х:";
            // 
            // textBoxX
            // 
            textBoxX.Location = new Point(173, 83);
            textBoxX.Name = "textBoxX";
            textBoxX.Size = new Size(100, 23);
            textBoxX.TabIndex = 3;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Font = new Font("Segoe UI", 17F);
            labelResult.Location = new Point(35, 129);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(119, 31);
            labelResult.TabIndex = 4;
            labelResult.Text = "Результат:";
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(173, 137);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(100, 23);
            textBoxResult.TabIndex = 5;
            // 
            // buttonCalc
            // 
            buttonCalc.Font = new Font("Segoe UI", 17F);
            buttonCalc.Location = new Point(35, 205);
            buttonCalc.Name = "buttonCalc";
            buttonCalc.Size = new Size(140, 49);
            buttonCalc.TabIndex = 6;
            buttonCalc.Text = "Вычислить";
            buttonCalc.UseVisualStyleBackColor = true;
            buttonCalc.Click += buttonCalc_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonCalc);
            Controls.Add(textBoxResult);
            Controls.Add(labelResult);
            Controls.Add(textBoxX);
            Controls.Add(labelX);
            Controls.Add(labelTask);
            Name = "FormMain";
            Text = "Спринт6 | Таск 0| Вариант 28| Тельминов М. С.";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label labelTask;
        private Label labelX;
        private TextBox textBoxX;
        private Label labelResult;
        private TextBox textBoxResult;
        private Button buttonCalc;
    }
}
