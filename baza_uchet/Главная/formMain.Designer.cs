namespace baza_uchet
{
    partial class formMain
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
            btnAdd = new Button();
            btnExit = new Button();
            btnDelete = new Button();
            btnPrint = new Button();
            dataGridView1 = new DataGridView();
            menuStrip1 = new MenuStrip();
            справочникиToolStripMenuItem = new ToolStripMenuItem();
            подразделенияToolStripMenuItem1 = new ToolStripMenuItem();
            направленияToolStripMenuItem1 = new ToolStripMenuItem();
            профилиToolStripMenuItem1 = new ToolStripMenuItem();
            языкиИзученияToolStripMenuItem1 = new ToolStripMenuItem();
            гражданствоToolStripMenuItem1 = new ToolStripMenuItem();
            документыToolStripMenuItem1 = new ToolStripMenuItem();
            годыНабораToolStripMenuItem1 = new ToolStripMenuItem();
            подготовительныеКурсыToolStripMenuItem = new ToolStripMenuItem();
            предметыToolStripMenuItem = new ToolStripMenuItem();
            сметыToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnAdd.Location = new Point(12, 593);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(105, 44);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Добавить";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnExit.Location = new Point(978, 593);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(146, 44);
            btnExit.TabIndex = 1;
            btnExit.Text = "Выход";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDelete.Location = new Point(826, 593);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(146, 44);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Удалить ЛД";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnPrint
            // 
            btnPrint.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnPrint.Location = new Point(123, 593);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(105, 44);
            btnPrint.TabIndex = 3;
            btnPrint.Text = "Отчеты";
            btnPrint.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 96);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1112, 491);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { справочникиToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1136, 24);
            menuStrip1.TabIndex = 5;
            menuStrip1.Text = "menuStrip1";
            // 
            // справочникиToolStripMenuItem
            // 
            справочникиToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { подразделенияToolStripMenuItem1, направленияToolStripMenuItem1, профилиToolStripMenuItem1, языкиИзученияToolStripMenuItem1, гражданствоToolStripMenuItem1, документыToolStripMenuItem1, годыНабораToolStripMenuItem1, подготовительныеКурсыToolStripMenuItem, предметыToolStripMenuItem, сметыToolStripMenuItem });
            справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            справочникиToolStripMenuItem.Size = new Size(94, 20);
            справочникиToolStripMenuItem.Text = "Справочники";
            //
            // подразделенияToolStripMenuItem1
            //
            подразделенияToolStripMenuItem1.Name = "подразделенияToolStripMenuItem1";
            подразделенияToolStripMenuItem1.Size = new Size(180, 22);
            подразделенияToolStripMenuItem1.Text = "Подразделения";
            подразделенияToolStripMenuItem1.Click += подразделенияToolStripMenuItem_Click;
            //
            // направленияToolStripMenuItem1
            //
            направленияToolStripMenuItem1.Name = "направленияToolStripMenuItem1";
            направленияToolStripMenuItem1.Size = new Size(180, 22);
            направленияToolStripMenuItem1.Text = "Направления";
            направленияToolStripMenuItem1.Click += направленияToolStripMenuItem_Click;
            //
            // профилиToolStripMenuItem1
            //
            профилиToolStripMenuItem1.Name = "профилиToolStripMenuItem1";
            профилиToolStripMenuItem1.Size = new Size(180, 22);
            профилиToolStripMenuItem1.Text = "Профили";
            профилиToolStripMenuItem1.Click += профилиToolStripMenuItem_Click;
            //
            // языкиИзученияToolStripMenuItem1
            //
            языкиИзученияToolStripMenuItem1.Name = "языкиИзученияToolStripMenuItem1";
            языкиИзученияToolStripMenuItem1.Size = new Size(180, 22);
            языкиИзученияToolStripMenuItem1.Text = "Языки изучения";
            языкиИзученияToolStripMenuItem1.Click += языкиИзученияToolStripMenuItem_Click;
            //
            // гражданствоToolStripMenuItem1
            //
            гражданствоToolStripMenuItem1.Name = "гражданствоToolStripMenuItem1";
            гражданствоToolStripMenuItem1.Size = new Size(180, 22);
            гражданствоToolStripMenuItem1.Text = "Гражданство";
            гражданствоToolStripMenuItem1.Click += гражданствоToolStripMenuItem_Click;
            //
            // документыToolStripMenuItem1
            //
            документыToolStripMenuItem1.Name = "документыToolStripMenuItem1";
            документыToolStripMenuItem1.Size = new Size(180, 22);
            документыToolStripMenuItem1.Text = "Документы";
            документыToolStripMenuItem1.Click += документыToolStripMenuItem_Click;
            //
            // годыНабораToolStripMenuItem1
            //
            годыНабораToolStripMenuItem1.Name = "годыНабораToolStripMenuItem1";
            годыНабораToolStripMenuItem1.Size = new Size(180, 22);
            годыНабораToolStripMenuItem1.Text = "Годы набора";
            годыНабораToolStripMenuItem1.Click += годыНабораToolStripMenuItem_Click;
            //
            // подготовительныеКурсыToolStripMenuItem
            //
            подготовительныеКурсыToolStripMenuItem.Name = "подготовительныеКурсыToolStripMenuItem";
            подготовительныеКурсыToolStripMenuItem.Text = "Подготовительные курсы";
            подготовительныеКурсыToolStripMenuItem.Click += подготовительныеКурсыToolStripMenuItem_Click;
            //
            // предметыToolStripMenuItem
            //
            предметыToolStripMenuItem.Name = "предметыToolStripMenuItem";
            предметыToolStripMenuItem.Text = "Предметы";
            предметыToolStripMenuItem.Click += предметыToolStripMenuItem_Click;
            //
            // сметыToolStripMenuItem
            //
            сметыToolStripMenuItem.Name = "сметыToolStripMenuItem";
            сметыToolStripMenuItem.Text = "Сметы";
            сметыToolStripMenuItem.Click += сметыToolStripMenuItem_Click;
            //
            // formMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1136, 645);
            Controls.Add(dataGridView1);
            Controls.Add(btnPrint);
            Controls.Add(btnDelete);
            Controls.Add(btnExit);
            Controls.Add(btnAdd);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "formMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Список студентов";
            WindowState = FormWindowState.Maximized;
            Shown += formMain_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAdd;
        private Button btnExit;
        private Button btnDelete;
        private Button btnPrint;
        private DataGridView dataGridView1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem справочникиToolStripMenuItem;
        private ToolStripMenuItem подразделенияToolStripMenuItem1;
        private ToolStripMenuItem направленияToolStripMenuItem1;
        private ToolStripMenuItem профилиToolStripMenuItem1;
        private ToolStripMenuItem языкиИзученияToolStripMenuItem1;
        private ToolStripMenuItem гражданствоToolStripMenuItem1;
        private ToolStripMenuItem документыToolStripMenuItem1;
        private ToolStripMenuItem годыНабораToolStripMenuItem1;
        private ToolStripMenuItem подготовительныеКурсыToolStripMenuItem;
        private ToolStripMenuItem предметыToolStripMenuItem;
        private ToolStripMenuItem сметыToolStripMenuItem;
    }
}
