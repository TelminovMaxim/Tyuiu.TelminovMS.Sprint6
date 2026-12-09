namespace Tyuiu.TelminovMS.Sprint6.Task6.V7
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            panel1 = new Panel();
            buttonHelp = new Button();
            buttonDone = new Button();
            buttonOpenFile = new Button();
            panel2 = new Panel();
            groupBoxTask = new GroupBox();
            labelTask = new Label();
            PanelIn = new Panel();
            groupBoxIn = new GroupBox();
            textBoxIn = new TextBox();
            PanelOut = new Panel();
            groupBoxOut = new GroupBox();
            textBoxOut = new TextBox();
            openFileDialogTask = new OpenFileDialog();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            groupBoxTask.SuspendLayout();
            PanelIn.SuspendLayout();
            groupBoxIn.SuspendLayout();
            PanelOut.SuspendLayout();
            groupBoxOut.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(buttonHelp);
            panel1.Controls.Add(buttonDone);
            panel1.Controls.Add(buttonOpenFile);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 84);
            panel1.TabIndex = 0;
            // 
            // buttonHelp
            // 
            buttonHelp.BackgroundImage = (Image)resources.GetObject("buttonHelp.BackgroundImage");
            buttonHelp.Location = new Point(712, 3);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(76, 75);
            buttonHelp.TabIndex = 0;
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonDone
            // 
            buttonDone.Image = (Image)resources.GetObject("buttonDone.Image");
            buttonDone.Location = new Point(84, 3);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(75, 75);
            buttonDone.TabIndex = 0;
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.Image = (Image)resources.GetObject("buttonOpenFile.Image");
            buttonOpenFile.Location = new Point(3, 3);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(75, 75);
            buttonOpenFile.TabIndex = 0;
            buttonOpenFile.UseVisualStyleBackColor = true;
            buttonOpenFile.Click += buttonOpenFile_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBoxTask);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 84);
            panel2.Name = "panel2";
            panel2.Size = new Size(800, 73);
            panel2.TabIndex = 1;
            // 
            // groupBoxTask
            // 
            groupBoxTask.Controls.Add(labelTask);
            groupBoxTask.Location = new Point(3, 3);
            groupBoxTask.Name = "groupBoxTask";
            groupBoxTask.Size = new Size(794, 64);
            groupBoxTask.TabIndex = 0;
            groupBoxTask.TabStop = false;
            groupBoxTask.Text = "Условие:";
            // 
            // labelTask
            // 
            labelTask.AutoSize = true;
            labelTask.Location = new Point(9, 19);
            labelTask.Name = "labelTask";
            labelTask.Size = new Size(726, 30);
            labelTask.TabIndex = 0;
            labelTask.Text = resources.GetString("labelTask.Text");
            // 
            // PanelIn
            // 
            PanelIn.Controls.Add(groupBoxIn);
            PanelIn.Dock = DockStyle.Left;
            PanelIn.Location = new Point(0, 157);
            PanelIn.Name = "PanelIn";
            PanelIn.Size = new Size(395, 293);
            PanelIn.TabIndex = 2;
            // 
            // groupBoxIn
            // 
            groupBoxIn.Controls.Add(textBoxIn);
            groupBoxIn.Dock = DockStyle.Fill;
            groupBoxIn.Location = new Point(0, 0);
            groupBoxIn.Name = "groupBoxIn";
            groupBoxIn.Size = new Size(395, 293);
            groupBoxIn.TabIndex = 0;
            groupBoxIn.TabStop = false;
            groupBoxIn.Text = "Ввод:";
            // 
            // textBoxIn
            // 
            textBoxIn.Dock = DockStyle.Fill;
            textBoxIn.Location = new Point(3, 19);
            textBoxIn.Multiline = true;
            textBoxIn.Name = "textBoxIn";
            textBoxIn.ReadOnly = true;
            textBoxIn.ScrollBars = ScrollBars.Vertical;
            textBoxIn.Size = new Size(389, 271);
            textBoxIn.TabIndex = 0;
            // 
            // PanelOut
            // 
            PanelOut.Controls.Add(groupBoxOut);
            PanelOut.Dock = DockStyle.Fill;
            PanelOut.Location = new Point(395, 157);
            PanelOut.Name = "PanelOut";
            PanelOut.Size = new Size(405, 293);
            PanelOut.TabIndex = 3;
            // 
            // groupBoxOut
            // 
            groupBoxOut.Controls.Add(textBoxOut);
            groupBoxOut.Dock = DockStyle.Fill;
            groupBoxOut.Location = new Point(0, 0);
            groupBoxOut.Name = "groupBoxOut";
            groupBoxOut.Size = new Size(405, 293);
            groupBoxOut.TabIndex = 0;
            groupBoxOut.TabStop = false;
            groupBoxOut.Text = "Вывод:";
            // 
            // textBoxOut
            // 
            textBoxOut.Dock = DockStyle.Fill;
            textBoxOut.Location = new Point(3, 19);
            textBoxOut.Multiline = true;
            textBoxOut.Name = "textBoxOut";
            textBoxOut.ReadOnly = true;
            textBoxOut.ScrollBars = ScrollBars.Vertical;
            textBoxOut.Size = new Size(399, 271);
            textBoxOut.TabIndex = 1;
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(PanelOut);
            Controls.Add(PanelIn);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 6 | Вариант 7 | Тельминов М. С.";
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            groupBoxTask.ResumeLayout(false);
            groupBoxTask.PerformLayout();
            PanelIn.ResumeLayout(false);
            groupBoxIn.ResumeLayout(false);
            groupBoxIn.PerformLayout();
            PanelOut.ResumeLayout(false);
            groupBoxOut.ResumeLayout(false);
            groupBoxOut.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Button buttonDone;
        private Button buttonHelp;
        private Button buttonOpenFile;
        private GroupBox groupBoxTask;
        private Label labelTask;

        private Panel PanelIn;
        private Panel PanelOut;
        private GroupBox groupBoxIn;
        private TextBox textBoxIn;
        private GroupBox groupBoxOut;
        private TextBox textBoxOut;
        private OpenFileDialog openFileDialogTask;
    }
}
