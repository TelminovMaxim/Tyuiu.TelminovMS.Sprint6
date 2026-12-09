namespace Tyuiu.TelminovMS.Sprint6.Task7.V14
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            panelTop = new Panel();
            buttonHelp = new Button();
            buttonSaveFile = new Button();
            buttonDone = new Button();
            buttonOpenFile = new Button();
            groupBoxCondition = new GroupBox();
            labelCondition = new Label();
            splitContainerTask = new SplitContainer();
            groupBoxIn = new GroupBox();
            dataGridViewIn = new DataGridView();
            groupBoxOut = new GroupBox();
            dataGridViewOut = new DataGridView();
            openFileDialogTask = new OpenFileDialog();
            saveFileDialogMatrix = new SaveFileDialog();
            toolTipTask = new ToolTip(components);
            panelTop.SuspendLayout();
            groupBoxCondition.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainerTask).BeginInit();
            splitContainerTask.Panel1.SuspendLayout();
            splitContainerTask.Panel2.SuspendLayout();
            splitContainerTask.SuspendLayout();
            groupBoxIn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).BeginInit();
            groupBoxOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).BeginInit();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.Controls.Add(buttonHelp);
            panelTop.Controls.Add(buttonSaveFile);
            panelTop.Controls.Add(buttonDone);
            panelTop.Controls.Add(buttonOpenFile);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1034, 52);
            panelTop.TabIndex = 0;
            // 
            // buttonHelp
            // 
            buttonHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonHelp.Location = new Point(982, 6);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(40, 40);
            buttonHelp.TabIndex = 3;
            buttonHelp.Text = "?";
            toolTipTask.SetToolTip(buttonHelp, "Справка");
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // buttonSaveFile
            // 
            buttonSaveFile.Enabled = false;
            buttonSaveFile.Location = new Point(104, 6);
            buttonSaveFile.Name = "buttonSaveFile";
            buttonSaveFile.Size = new Size(40, 40);
            buttonSaveFile.TabIndex = 2;
            buttonSaveFile.Text = "💾";
            toolTipTask.SetToolTip(buttonSaveFile, "Сохранить в файл");
            buttonSaveFile.UseVisualStyleBackColor = true;
            buttonSaveFile.Click += buttonSaveFile_Click;
            // 
            // buttonDone
            // 
            buttonDone.Enabled = false;
            buttonDone.Location = new Point(58, 6);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(40, 40);
            buttonDone.TabIndex = 1;
            buttonDone.Text = "▶";
            toolTipTask.SetToolTip(buttonDone, "Выполнить");
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.Location = new Point(12, 6);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(40, 40);
            buttonOpenFile.TabIndex = 0;
            buttonOpenFile.Text = "📂";
            toolTipTask.SetToolTip(buttonOpenFile, "Открыть файл");
            buttonOpenFile.UseVisualStyleBackColor = true;
            buttonOpenFile.Click += buttonOpenFile_Click;
            // 
            // groupBoxCondition
            // 
            groupBoxCondition.Controls.Add(labelCondition);
            groupBoxCondition.Dock = DockStyle.Top;
            groupBoxCondition.Location = new Point(0, 52);
            groupBoxCondition.Name = "groupBoxCondition";
            groupBoxCondition.Size = new Size(1034, 72);
            groupBoxCondition.TabIndex = 1;
            groupBoxCondition.TabStop = false;
            groupBoxCondition.Text = "Условие:";
            // 
            // labelCondition
            // 
            labelCondition.Dock = DockStyle.Fill;
            labelCondition.Location = new Point(3, 19);
            labelCondition.Name = "labelCondition";
            labelCondition.Size = new Size(1028, 50);
            labelCondition.TabIndex = 0;
            labelCondition.Text = resources.GetString("labelCondition.Text");
            // 
            // splitContainerTask
            // 
            splitContainerTask.Dock = DockStyle.Fill;
            splitContainerTask.Location = new Point(0, 124);
            splitContainerTask.Name = "splitContainerTask";
            // 
            // splitContainerTask.Panel1
            // 
            splitContainerTask.Panel1.Controls.Add(groupBoxIn);
            // 
            // splitContainerTask.Panel2
            // 
            splitContainerTask.Panel2.Controls.Add(groupBoxOut);
            splitContainerTask.Size = new Size(1034, 487);
            splitContainerTask.SplitterDistance = 515;
            splitContainerTask.TabIndex = 2;
            // 
            // groupBoxIn
            // 
            groupBoxIn.Controls.Add(dataGridViewIn);
            groupBoxIn.Dock = DockStyle.Fill;
            groupBoxIn.Location = new Point(0, 0);
            groupBoxIn.Name = "groupBoxIn";
            groupBoxIn.Size = new Size(515, 487);
            groupBoxIn.TabIndex = 0;
            groupBoxIn.TabStop = false;
            groupBoxIn.Text = "Ввод:";
            // 
            // dataGridViewIn
            // 
            dataGridViewIn.AllowUserToAddRows = false;
            dataGridViewIn.AllowUserToDeleteRows = false;
            dataGridViewIn.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewIn.ColumnHeadersVisible = false;
            dataGridViewIn.Dock = DockStyle.Fill;
            dataGridViewIn.Location = new Point(3, 19);
            dataGridViewIn.Name = "dataGridViewIn";
            dataGridViewIn.ReadOnly = true;
            dataGridViewIn.RowHeadersVisible = false;
            dataGridViewIn.Size = new Size(509, 465);
            dataGridViewIn.TabIndex = 0;
            // 
            // groupBoxOut
            // 
            groupBoxOut.Controls.Add(dataGridViewOut);
            groupBoxOut.Dock = DockStyle.Fill;
            groupBoxOut.Location = new Point(0, 0);
            groupBoxOut.Name = "groupBoxOut";
            groupBoxOut.Size = new Size(515, 487);
            groupBoxOut.TabIndex = 0;
            groupBoxOut.TabStop = false;
            groupBoxOut.Text = "Вывод:";
            // 
            // dataGridViewOut
            // 
            dataGridViewOut.AllowUserToAddRows = false;
            dataGridViewOut.AllowUserToDeleteRows = false;
            dataGridViewOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewOut.ColumnHeadersVisible = false;
            dataGridViewOut.Dock = DockStyle.Fill;
            dataGridViewOut.Location = new Point(3, 19);
            dataGridViewOut.Name = "dataGridViewOut";
            dataGridViewOut.ReadOnly = true;
            dataGridViewOut.RowHeadersVisible = false;
            dataGridViewOut.Size = new Size(509, 465);
            dataGridViewOut.TabIndex = 0;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1034, 611);
            Controls.Add(splitContainerTask);
            Controls.Add(groupBoxCondition);
            Controls.Add(panelTop);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7 | Вариант 14 | Тельминов М. С.";
            panelTop.ResumeLayout(false);
            groupBoxCondition.ResumeLayout(false);
            splitContainerTask.Panel1.ResumeLayout(false);
            splitContainerTask.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainerTask).EndInit();
            splitContainerTask.ResumeLayout(false);
            groupBoxIn.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).EndInit();
            groupBoxOut.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button buttonHelp;
        private System.Windows.Forms.Button buttonSaveFile;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.Button buttonOpenFile;
        private System.Windows.Forms.GroupBox groupBoxCondition;
        private System.Windows.Forms.Label labelCondition;
        private System.Windows.Forms.SplitContainer splitContainerTask;
        private System.Windows.Forms.GroupBox groupBoxIn;
        private System.Windows.Forms.DataGridView dataGridViewIn;
        private System.Windows.Forms.GroupBox groupBoxOut;
        private System.Windows.Forms.DataGridView dataGridViewOut;
        private System.Windows.Forms.OpenFileDialog openFileDialogTask;
        private System.Windows.Forms.SaveFileDialog saveFileDialogMatrix;
        private System.Windows.Forms.ToolTip toolTipTask;
    }
}