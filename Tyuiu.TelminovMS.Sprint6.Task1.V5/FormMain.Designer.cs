namespace Tyuiu.TelminovMS.Sprint6.Task1.V5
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
            labelStart = new Label();
            textBoxStart = new TextBox();
            labelEnd = new Label();
            textBoxEnd = new TextBox();
            buttonDone = new Button();
            textBoxResult = new TextBox();
            SuspendLayout();
            // 
            // labelTask
            // 
            labelTask.AutoSize = true;
            labelTask.Font = new Font("Segoe UI", 17F);
            labelTask.Location = new Point(12, 9);
            labelTask.Name = "labelTask";
            labelTask.Size = new Size(408, 31);
            labelTask.TabIndex = 0;
            labelTask.Text = "F(x) = sin(x) + cos(2x)/2 - 1.5x на [-5; 5]";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Font = new Font("Segoe UI", 17F);
            labelStart.Location = new Point(29, 61);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(134, 31);
            labelStart.TabIndex = 1;
            labelStart.Text = "Старт шага:";
            // 
            // textBoxStart
            // 
            textBoxStart.Font = new Font("Segoe UI", 17F);
            textBoxStart.Location = new Point(187, 58);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(100, 38);
            textBoxStart.TabIndex = 2;
            textBoxStart.Text = "-5";
            // 
            // labelEnd
            // 
            labelEnd.AutoSize = true;
            labelEnd.Font = new Font("Segoe UI", 17F);
            labelEnd.Location = new Point(29, 123);
            labelEnd.Name = "labelEnd";
            labelEnd.Size = new Size(141, 31);
            labelEnd.TabIndex = 3;
            labelEnd.Text = "Конец шага:";
            // 
            // textBoxEnd
            // 
            textBoxEnd.Font = new Font("Segoe UI", 17F);
            textBoxEnd.Location = new Point(187, 120);
            textBoxEnd.Name = "textBoxEnd";
            textBoxEnd.Size = new Size(100, 38);
            textBoxEnd.TabIndex = 4;
            textBoxEnd.Text = "5";
            // 
            // buttonDone
            // 
            buttonDone.Font = new Font("Segoe UI", 17F);
            buttonDone.Location = new Point(29, 307);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(211, 94);
            buttonDone.TabIndex = 5;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // textBoxResult
            // 
            textBoxResult.Font = new Font("Segoe UI", 14F);
            textBoxResult.Location = new Point(29, 176);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(328, 116);
            textBoxResult.TabIndex = 6;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 450);
            Controls.Add(textBoxResult);
            Controls.Add(buttonDone);
            Controls.Add(textBoxEnd);
            Controls.Add(labelEnd);
            Controls.Add(textBoxStart);
            Controls.Add(labelStart);
            Controls.Add(labelTask);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 1 | Вариант 5 | Тельминов М. С.";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTask;
        private Label labelStart;
        private TextBox textBoxStart;
        private Label labelEnd;
        private TextBox textBoxEnd;
        private Button buttonDone;
        private TextBox textBoxResult;
    }
}
