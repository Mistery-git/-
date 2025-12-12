namespace WindowsFormsApp1
{
    partial class MainForm
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.bibliotekaDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bibliotekaDataSet = new WindowsFormsApp1.BibliotekaDataSet();
            this.autorTableAdapter = new WindowsFormsApp1.BibliotekaDataSetTableAdapters.autorTableAdapter();
            this.label1 = new System.Windows.Forms.Label();
            this.bookTableAdapter = new WindowsFormsApp1.BibliotekaDataSetTableAdapters.bookTableAdapter();
            this.autorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.izdBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.genreBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bookBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.izdTableAdapter = new WindowsFormsApp1.BibliotekaDataSetTableAdapters.izdTableAdapter();
            this.bibliotekaDataSet1 = new WindowsFormsApp1.BibliotekaDataSet1();
            this.bookBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.bookTableAdapter1 = new WindowsFormsApp1.BibliotekaDataSet1TableAdapters.bookTableAdapter();
            this.genreTableAdapter = new WindowsFormsApp1.BibliotekaDataSetTableAdapters.genreTableAdapter();
            this.Search = new System.Windows.Forms.TextBox();
            this.Sort = new System.Windows.Forms.ComboBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.GenreFilt = new System.Windows.Forms.ComboBox();
            this.IzdFilt = new System.Windows.Forms.ComboBox();
            this.fKbookkgenre5535A963BindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.izdBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.genreBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.Range = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.Doptb = new System.Windows.Forms.TextBox();
            this.Anntb = new System.Windows.Forms.TextBox();
            this.dataGridViewEx = new System.Windows.Forms.DataGridView();
            this.langtb = new System.Windows.Forms.TextBox();
            this.sttb = new System.Windows.Forms.TextBox();
            this.genretb = new System.Windows.Forms.TextBox();
            this.Autortb = new System.Windows.Forms.TextBox();
            this.Yeartb = new System.Windows.Forms.TextBox();
            this.Nametb = new System.Windows.Forms.TextBox();
            this.izdtb = new System.Windows.Forms.TextBox();
            this.izdaddrestb = new System.Windows.Forms.TextBox();
            this.ISBNtb = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.Izmbutton = new System.Windows.Forms.Button();
            this.Delbutton = new System.Windows.Forms.Button();
            this.ObnovButton = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SearchFieldComboBox = new System.Windows.Forms.ComboBox();
            this.CreateCardButton = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.iSBN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDGV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kautorDGV = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.yearDGV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kizdDGV = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.kgenreDGV = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.langDGV = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.bibliotekaDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bibliotekaDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.autorBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.izdBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.genreBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bookBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bibliotekaDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bookBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKbookkgenre5535A963BindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.izdBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.genreBindingSource1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEx)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // bibliotekaDataSetBindingSource
            // 
            this.bibliotekaDataSetBindingSource.DataSource = this.bibliotekaDataSet;
            this.bibliotekaDataSetBindingSource.Position = 0;
            // 
            // bibliotekaDataSet
            // 
            this.bibliotekaDataSet.DataSetName = "BibliotekaDataSet";
            this.bibliotekaDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // autorTableAdapter
            // 
            this.autorTableAdapter.ClearBeforeFill = true;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(359, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 27);
            this.label1.TabIndex = 2;
            this.label1.Text = "Список книг";
            // 
            // bookTableAdapter
            // 
            this.bookTableAdapter.ClearBeforeFill = true;
            // 
            // autorBindingSource
            // 
            this.autorBindingSource.DataMember = "autor";
            this.autorBindingSource.DataSource = this.bibliotekaDataSetBindingSource;
            // 
            // izdBindingSource
            // 
            this.izdBindingSource.DataMember = "izd";
            this.izdBindingSource.DataSource = this.bibliotekaDataSetBindingSource;
            // 
            // genreBindingSource
            // 
            this.genreBindingSource.DataMember = "genre";
            this.genreBindingSource.DataSource = this.bibliotekaDataSetBindingSource;
            // 
            // bookBindingSource
            // 
            this.bookBindingSource.DataMember = "book";
            this.bookBindingSource.DataSource = this.bibliotekaDataSetBindingSource;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.OldLace;
            this.button1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(162, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(95, 29);
            this.button1.TabIndex = 4;
            this.button1.Text = "Добавить";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // izdTableAdapter
            // 
            this.izdTableAdapter.ClearBeforeFill = true;
            // 
            // bibliotekaDataSet1
            // 
            this.bibliotekaDataSet1.DataSetName = "BibliotekaDataSet1";
            this.bibliotekaDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bookBindingSource1
            // 
            this.bookBindingSource1.DataMember = "book";
            this.bookBindingSource1.DataSource = this.bibliotekaDataSet1;
            // 
            // bookTableAdapter1
            // 
            this.bookTableAdapter1.ClearBeforeFill = true;
            // 
            // genreTableAdapter
            // 
            this.genreTableAdapter.ClearBeforeFill = true;
            // 
            // Search
            // 
            this.Search.BackColor = System.Drawing.Color.OldLace;
            this.Search.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Search.ForeColor = System.Drawing.Color.Black;
            this.Search.Location = new System.Drawing.Point(13, 108);
            this.Search.Name = "Search";
            this.Search.Size = new System.Drawing.Size(100, 25);
            this.Search.TabIndex = 5;
            this.Search.TextChanged += new System.EventHandler(this.Search_TextChanged);
            // 
            // Sort
            // 
            this.Sort.BackColor = System.Drawing.Color.OldLace;
            this.Sort.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Sort.FormattingEnabled = true;
            this.Sort.Items.AddRange(new object[] {
            "Без сортировки",
            "По названию",
            "По году"});
            this.Sort.Location = new System.Drawing.Point(246, 107);
            this.Sort.MaxDropDownItems = 15;
            this.Sort.Name = "Sort";
            this.Sort.Size = new System.Drawing.Size(129, 26);
            this.Sort.TabIndex = 6;
            this.Sort.Text = "Сортировка";
            this.Sort.SelectedIndexChanged += new System.EventHandler(this.Sort_SelectedIndexChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.checkBox1.Location = new System.Drawing.Point(381, 111);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(94, 22);
            this.checkBox1.TabIndex = 7;
            this.checkBox1.Text = "Убывание";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // GenreFilt
            // 
            this.GenreFilt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.GenreFilt.BackColor = System.Drawing.Color.OldLace;
            this.GenreFilt.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.GenreFilt.FormattingEnabled = true;
            this.GenreFilt.Location = new System.Drawing.Point(481, 110);
            this.GenreFilt.MaxDropDownItems = 30;
            this.GenreFilt.Name = "GenreFilt";
            this.GenreFilt.Size = new System.Drawing.Size(152, 26);
            this.GenreFilt.TabIndex = 8;
            this.GenreFilt.SelectedIndexChanged += new System.EventHandler(this.GenreFilt_SelectedIndexChanged);
            // 
            // IzdFilt
            // 
            this.IzdFilt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.IzdFilt.BackColor = System.Drawing.Color.OldLace;
            this.IzdFilt.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.IzdFilt.FormattingEnabled = true;
            this.IzdFilt.Location = new System.Drawing.Point(642, 110);
            this.IzdFilt.MaxDropDownItems = 30;
            this.IzdFilt.Name = "IzdFilt";
            this.IzdFilt.Size = new System.Drawing.Size(207, 26);
            this.IzdFilt.TabIndex = 9;
            this.IzdFilt.SelectedIndexChanged += new System.EventHandler(this.IzdFilt_SelectedIndexChanged);
            // 
            // fKbookkgenre5535A963BindingSource
            // 
            this.fKbookkgenre5535A963BindingSource.DataMember = "FK__book__kgenre__5535A963";
            this.fKbookkgenre5535A963BindingSource.DataSource = this.genreBindingSource;
            // 
            // izdBindingSource1
            // 
            this.izdBindingSource1.DataMember = "izd";
            this.izdBindingSource1.DataSource = this.bibliotekaDataSetBindingSource;
            // 
            // genreBindingSource1
            // 
            this.genreBindingSource1.DataMember = "genre";
            this.genreBindingSource1.DataSource = this.bibliotekaDataSetBindingSource;
            // 
            // Range
            // 
            this.Range.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Range.AutoSize = true;
            this.Range.Font = new System.Drawing.Font("Tahoma", 11F);
            this.Range.Location = new System.Drawing.Point(346, 58);
            this.Range.Name = "Range";
            this.Range.Size = new System.Drawing.Size(0, 18);
            this.Range.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(478, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(161, 18);
            this.label2.TabIndex = 12;
            this.label2.Text = "Фильтрация по жанру";
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(639, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(211, 18);
            this.label3.TabIndex = 13;
            this.label3.Text = "Фильтрация по издательству";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(13, 86);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 18);
            this.label4.TabIndex = 14;
            this.label4.Text = "Поиск";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.Color.AntiqueWhite;
            this.groupBox1.Controls.Add(this.Doptb);
            this.groupBox1.Controls.Add(this.Anntb);
            this.groupBox1.Controls.Add(this.dataGridViewEx);
            this.groupBox1.Controls.Add(this.langtb);
            this.groupBox1.Controls.Add(this.sttb);
            this.groupBox1.Controls.Add(this.genretb);
            this.groupBox1.Controls.Add(this.Autortb);
            this.groupBox1.Controls.Add(this.Yeartb);
            this.groupBox1.Controls.Add(this.Nametb);
            this.groupBox1.Controls.Add(this.izdtb);
            this.groupBox1.Controls.Add(this.izdaddrestb);
            this.groupBox1.Controls.Add(this.ISBNtb);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(859, 38);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(479, 674);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Выбранная книга";
            // 
            // Doptb
            // 
            this.Doptb.BackColor = System.Drawing.Color.OldLace;
            this.Doptb.Location = new System.Drawing.Point(32, 449);
            this.Doptb.Multiline = true;
            this.Doptb.Name = "Doptb";
            this.Doptb.ReadOnly = true;
            this.Doptb.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.Doptb.Size = new System.Drawing.Size(436, 66);
            this.Doptb.TabIndex = 23;
            // 
            // Anntb
            // 
            this.Anntb.BackColor = System.Drawing.Color.OldLace;
            this.Anntb.Location = new System.Drawing.Point(32, 339);
            this.Anntb.Multiline = true;
            this.Anntb.Name = "Anntb";
            this.Anntb.ReadOnly = true;
            this.Anntb.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.Anntb.Size = new System.Drawing.Size(436, 85);
            this.Anntb.TabIndex = 22;
            // 
            // dataGridViewEx
            // 
            this.dataGridViewEx.AllowUserToAddRows = false;
            this.dataGridViewEx.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.PeachPuff;
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.SandyBrown;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridViewEx.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridViewEx.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewEx.BackgroundColor = System.Drawing.Color.Linen;
            this.dataGridViewEx.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.Linen;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.Linen;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewEx.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridViewEx.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.PeachPuff;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.PeachPuff;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridViewEx.DefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridViewEx.EnableHeadersVisualStyles = false;
            this.dataGridViewEx.GridColor = System.Drawing.Color.Linen;
            this.dataGridViewEx.Location = new System.Drawing.Point(35, 553);
            this.dataGridViewEx.Name = "dataGridViewEx";
            this.dataGridViewEx.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.Linen;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.Linen;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.Desktop;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewEx.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.Linen;
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.PeachPuff;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridViewEx.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dataGridViewEx.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewEx.Size = new System.Drawing.Size(436, 118);
            this.dataGridViewEx.TabIndex = 21;
            // 
            // langtb
            // 
            this.langtb.BackColor = System.Drawing.Color.OldLace;
            this.langtb.Location = new System.Drawing.Point(368, 266);
            this.langtb.Name = "langtb";
            this.langtb.ReadOnly = true;
            this.langtb.Size = new System.Drawing.Size(100, 27);
            this.langtb.TabIndex = 20;
            // 
            // sttb
            // 
            this.sttb.BackColor = System.Drawing.Color.OldLace;
            this.sttb.Location = new System.Drawing.Point(191, 266);
            this.sttb.Name = "sttb";
            this.sttb.ReadOnly = true;
            this.sttb.Size = new System.Drawing.Size(100, 27);
            this.sttb.TabIndex = 19;
            // 
            // genretb
            // 
            this.genretb.BackColor = System.Drawing.Color.OldLace;
            this.genretb.Location = new System.Drawing.Point(96, 231);
            this.genretb.Name = "genretb";
            this.genretb.ReadOnly = true;
            this.genretb.Size = new System.Drawing.Size(372, 27);
            this.genretb.TabIndex = 18;
            // 
            // Autortb
            // 
            this.Autortb.BackColor = System.Drawing.Color.OldLace;
            this.Autortb.Location = new System.Drawing.Point(152, 83);
            this.Autortb.Name = "Autortb";
            this.Autortb.ReadOnly = true;
            this.Autortb.Size = new System.Drawing.Size(316, 27);
            this.Autortb.TabIndex = 17;
            // 
            // Yeartb
            // 
            this.Yeartb.BackColor = System.Drawing.Color.OldLace;
            this.Yeartb.Location = new System.Drawing.Point(152, 114);
            this.Yeartb.Name = "Yeartb";
            this.Yeartb.ReadOnly = true;
            this.Yeartb.Size = new System.Drawing.Size(316, 27);
            this.Yeartb.TabIndex = 16;
            // 
            // Nametb
            // 
            this.Nametb.BackColor = System.Drawing.Color.OldLace;
            this.Nametb.Location = new System.Drawing.Point(152, 53);
            this.Nametb.Name = "Nametb";
            this.Nametb.ReadOnly = true;
            this.Nametb.Size = new System.Drawing.Size(316, 27);
            this.Nametb.TabIndex = 15;
            // 
            // izdtb
            // 
            this.izdtb.BackColor = System.Drawing.Color.OldLace;
            this.izdtb.Location = new System.Drawing.Point(195, 153);
            this.izdtb.Name = "izdtb";
            this.izdtb.ReadOnly = true;
            this.izdtb.Size = new System.Drawing.Size(273, 27);
            this.izdtb.TabIndex = 14;
            // 
            // izdaddrestb
            // 
            this.izdaddrestb.BackColor = System.Drawing.Color.OldLace;
            this.izdaddrestb.Location = new System.Drawing.Point(195, 189);
            this.izdaddrestb.Name = "izdaddrestb";
            this.izdaddrestb.ReadOnly = true;
            this.izdaddrestb.Size = new System.Drawing.Size(273, 27);
            this.izdaddrestb.TabIndex = 13;
            // 
            // ISBNtb
            // 
            this.ISBNtb.BackColor = System.Drawing.Color.OldLace;
            this.ISBNtb.Location = new System.Drawing.Point(152, 22);
            this.ISBNtb.Name = "ISBNtb";
            this.ISBNtb.ReadOnly = true;
            this.ISBNtb.Size = new System.Drawing.Size(316, 27);
            this.ISBNtb.TabIndex = 12;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(32, 532);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(223, 19);
            this.label16.TabIndex = 11;
            this.label16.Text = "Информация об экземплярах";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(32, 427);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(229, 19);
            this.label15.TabIndex = 10;
            this.label15.Text = "Дополнительная информация";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(29, 307);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(89, 19);
            this.label14.TabIndex = 9;
            this.label14.Text = "Аннотация";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(306, 269);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(45, 19);
            this.label13.TabIndex = 8;
            this.label13.Text = "Язык";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(31, 269);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(159, 19);
            this.label12.TabIndex = 7;
            this.label12.Text = "Количество страниц";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(31, 234);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(49, 19);
            this.label11.TabIndex = 6;
            this.label11.Text = "Жанр";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(31, 192);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(155, 19);
            this.label10.TabIndex = 5;
            this.label10.Text = "Адрес издательства";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(31, 153);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(109, 19);
            this.label9.TabIndex = 4;
            this.label9.Text = "Издательство";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(31, 120);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(98, 19);
            this.label8.TabIndex = 3;
            this.label8.Text = "год издания";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(31, 90);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(54, 19);
            this.label7.TabIndex = 2;
            this.label7.Text = "Автор";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(31, 61);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(77, 19);
            this.label6.TabIndex = 1;
            this.label6.Text = "Название";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(31, 29);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 19);
            this.label5.TabIndex = 0;
            this.label5.Text = "ISBN";
            // 
            // Izmbutton
            // 
            this.Izmbutton.BackColor = System.Drawing.Color.OldLace;
            this.Izmbutton.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Izmbutton.Location = new System.Drawing.Point(13, 12);
            this.Izmbutton.Name = "Izmbutton";
            this.Izmbutton.Size = new System.Drawing.Size(143, 29);
            this.Izmbutton.TabIndex = 16;
            this.Izmbutton.Text = "Изменить Книгу";
            this.Izmbutton.UseVisualStyleBackColor = false;
            this.Izmbutton.Click += new System.EventHandler(this.Izmbutton_Click);
            // 
            // Delbutton
            // 
            this.Delbutton.BackColor = System.Drawing.Color.OldLace;
            this.Delbutton.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Delbutton.Location = new System.Drawing.Point(13, 47);
            this.Delbutton.Name = "Delbutton";
            this.Delbutton.Size = new System.Drawing.Size(143, 31);
            this.Delbutton.TabIndex = 17;
            this.Delbutton.Text = "Удалить Книгу";
            this.Delbutton.UseVisualStyleBackColor = false;
            this.Delbutton.Click += new System.EventHandler(this.Delbutton_Click);
            // 
            // ObnovButton
            // 
            this.ObnovButton.BackColor = System.Drawing.Color.OldLace;
            this.ObnovButton.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ObnovButton.Location = new System.Drawing.Point(162, 47);
            this.ObnovButton.Name = "ObnovButton";
            this.ObnovButton.Size = new System.Drawing.Size(95, 31);
            this.ObnovButton.TabIndex = 18;
            this.ObnovButton.Text = "Обновить";
            this.ObnovButton.UseVisualStyleBackColor = false;
            this.ObnovButton.Click += new System.EventHandler(this.ObnovButton_Click);
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button2.BackColor = System.Drawing.Color.OldLace;
            this.button2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button2.Location = new System.Drawing.Point(727, 7);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(122, 29);
            this.button2.TabIndex = 19;
            this.button2.Text = "Справочники";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // SearchFieldComboBox
            // 
            this.SearchFieldComboBox.BackColor = System.Drawing.Color.OldLace;
            this.SearchFieldComboBox.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.SearchFieldComboBox.FormattingEnabled = true;
            this.SearchFieldComboBox.Location = new System.Drawing.Point(119, 107);
            this.SearchFieldComboBox.Name = "SearchFieldComboBox";
            this.SearchFieldComboBox.Size = new System.Drawing.Size(121, 26);
            this.SearchFieldComboBox.TabIndex = 20;
            // 
            // CreateCardButton
            // 
            this.CreateCardButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CreateCardButton.BackColor = System.Drawing.Color.OldLace;
            this.CreateCardButton.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CreateCardButton.Location = new System.Drawing.Point(737, 38);
            this.CreateCardButton.Name = "CreateCardButton";
            this.CreateCardButton.Size = new System.Drawing.Size(103, 49);
            this.CreateCardButton.TabIndex = 21;
            this.CreateCardButton.Text = "Создать карточку";
            this.CreateCardButton.UseVisualStyleBackColor = false;
            this.CreateCardButton.Click += new System.EventHandler(this.CreateCardButton_Click);
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button3.BackColor = System.Drawing.Color.OldLace;
            this.button3.Font = new System.Drawing.Font("Tahoma", 12F);
            this.button3.Location = new System.Drawing.Point(1011, 7);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(232, 29);
            this.button3.TabIndex = 22;
            this.button3.Text = "работа с администраторами";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonExit.BackColor = System.Drawing.Color.OldLace;
            this.buttonExit.Font = new System.Drawing.Font("Tahoma", 12F);
            this.buttonExit.Location = new System.Drawing.Point(1269, 7);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(69, 29);
            this.buttonExit.TabIndex = 23;
            this.buttonExit.Text = "Выйти";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // dataGridView2
            // 
            this.dataGridView2.AllowUserToAddRows = false;
            this.dataGridView2.AllowUserToDeleteRows = false;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.Bisque;
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.SandyBrown;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridView2.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dataGridView2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.BackgroundColor = System.Drawing.Color.OldLace;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.PeachPuff;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.PeachPuff;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.iSBN,
            this.nameDGV,
            this.kautorDGV,
            this.yearDGV,
            this.kizdDGV,
            this.kgenreDGV,
            this.langDGV});
            this.dataGridView2.DataSource = this.bookBindingSource;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.OldLace;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.SandyBrown;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView2.DefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridView2.EnableHeadersVisualStyles = false;
            this.dataGridView2.GridColor = System.Drawing.Color.OldLace;
            this.dataGridView2.Location = new System.Drawing.Point(1, 0);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.ReadOnly = true;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.OldLace;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.SandyBrown;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView2.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dataGridView2.RowHeadersVisible = false;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.OldLace;
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.SandyBrown;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.Black;
            this.dataGridView2.RowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dataGridView2.RowTemplate.Height = 30;
            this.dataGridView2.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView2.Size = new System.Drawing.Size(836, 567);
            this.dataGridView2.TabIndex = 3;
            this.dataGridView2.SelectionChanged += new System.EventHandler(this.dataGridView2_SelectionChanged);
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.dataGridView2);
            this.panel1.Location = new System.Drawing.Point(12, 145);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(837, 567);
            this.panel1.TabIndex = 24;
            // 
            // iSBN
            // 
            this.iSBN.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.iSBN.DataPropertyName = "ISBN";
            this.iSBN.HeaderText = "ISBN";
            this.iSBN.Name = "iSBN";
            this.iSBN.ReadOnly = true;
            this.iSBN.Width = 59;
            // 
            // nameDGV
            // 
            this.nameDGV.DataPropertyName = "name";
            this.nameDGV.FillWeight = 500F;
            this.nameDGV.HeaderText = "Название";
            this.nameDGV.Name = "nameDGV";
            this.nameDGV.ReadOnly = true;
            this.nameDGV.Width = 140;
            // 
            // kautorDGV
            // 
            this.kautorDGV.DataPropertyName = "kautor";
            this.kautorDGV.DataSource = this.autorBindingSource;
            this.kautorDGV.DisplayMember = "surname";
            this.kautorDGV.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.kautorDGV.FillWeight = 300F;
            this.kautorDGV.HeaderText = "Автор";
            this.kautorDGV.Name = "kautorDGV";
            this.kautorDGV.ReadOnly = true;
            this.kautorDGV.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.kautorDGV.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.kautorDGV.ValueMember = "kautor";
            this.kautorDGV.Width = 90;
            // 
            // yearDGV
            // 
            this.yearDGV.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.ColumnHeader;
            this.yearDGV.DataPropertyName = "year";
            this.yearDGV.HeaderText = "Год";
            this.yearDGV.Name = "yearDGV";
            this.yearDGV.ReadOnly = true;
            this.yearDGV.Width = 53;
            // 
            // kizdDGV
            // 
            this.kizdDGV.DataPropertyName = "kizd";
            this.kizdDGV.DataSource = this.izdBindingSource;
            this.kizdDGV.DisplayMember = "nameizd";
            this.kizdDGV.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.kizdDGV.FillWeight = 400F;
            this.kizdDGV.HeaderText = "Издательство";
            this.kizdDGV.Name = "kizdDGV";
            this.kizdDGV.ReadOnly = true;
            this.kizdDGV.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.kizdDGV.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.kizdDGV.ValueMember = "kizd";
            this.kizdDGV.Width = 210;
            // 
            // kgenreDGV
            // 
            this.kgenreDGV.DataPropertyName = "kgenre";
            this.kgenreDGV.DataSource = this.genreBindingSource;
            this.kgenreDGV.DisplayMember = "namegenre";
            this.kgenreDGV.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.Nothing;
            this.kgenreDGV.FillWeight = 500F;
            this.kgenreDGV.HeaderText = "Жанр";
            this.kgenreDGV.Name = "kgenreDGV";
            this.kgenreDGV.ReadOnly = true;
            this.kgenreDGV.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.kgenreDGV.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.kgenreDGV.ValueMember = "kgenre";
            this.kgenreDGV.Width = 122;
            // 
            // langDGV
            // 
            this.langDGV.DataPropertyName = "lang";
            this.langDGV.FillWeight = 150F;
            this.langDGV.HeaderText = "Язык";
            this.langDGV.Name = "langDGV";
            this.langDGV.ReadOnly = true;
            this.langDGV.Width = 60;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(1351, 724);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.CreateCardButton);
            this.Controls.Add(this.SearchFieldComboBox);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.ObnovButton);
            this.Controls.Add(this.Delbutton);
            this.Controls.Add(this.Izmbutton);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Range);
            this.Controls.Add(this.IzdFilt);
            this.Controls.Add(this.GenreFilt);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.Sort);
            this.Controls.Add(this.Search);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MainForm";
            this.Text = "Информационная система \"Библиотека\"";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.bibliotekaDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bibliotekaDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.autorBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.izdBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.genreBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bookBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bibliotekaDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bookBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fKbookkgenre5535A963BindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.izdBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.genreBindingSource1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEx)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.BindingSource bibliotekaDataSetBindingSource;
        private BibliotekaDataSet bibliotekaDataSet;
        private BibliotekaDataSetTableAdapters.autorTableAdapter autorTableAdapter;
        private System.Windows.Forms.Label label1;
        private BibliotekaDataSetTableAdapters.bookTableAdapter bookTableAdapter;
        private System.Windows.Forms.Button button1;
        private BibliotekaDataSetTableAdapters.izdTableAdapter izdTableAdapter;
        private System.Windows.Forms.BindingSource bookBindingSource;
        private BibliotekaDataSet1 bibliotekaDataSet1;
        private System.Windows.Forms.BindingSource bookBindingSource1;
        private BibliotekaDataSet1TableAdapters.bookTableAdapter bookTableAdapter1;
        private System.Windows.Forms.BindingSource izdBindingSource;
        private System.Windows.Forms.BindingSource genreBindingSource;
        private BibliotekaDataSetTableAdapters.genreTableAdapter genreTableAdapter;
        private System.Windows.Forms.BindingSource autorBindingSource;
        private System.Windows.Forms.TextBox Search;
        private System.Windows.Forms.ComboBox Sort;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.ComboBox GenreFilt;
        private System.Windows.Forms.ComboBox IzdFilt;
        private System.Windows.Forms.BindingSource fKbookkgenre5535A963BindingSource;
        private System.Windows.Forms.BindingSource izdBindingSource1;
        private System.Windows.Forms.BindingSource genreBindingSource1;
        private System.Windows.Forms.Label Range;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox ISBNtb;
        private System.Windows.Forms.TextBox izdtb;
        private System.Windows.Forms.TextBox izdaddrestb;
        private System.Windows.Forms.TextBox langtb;
        private System.Windows.Forms.TextBox sttb;
        private System.Windows.Forms.TextBox genretb;
        private System.Windows.Forms.TextBox Autortb;
        private System.Windows.Forms.TextBox Yeartb;
        private System.Windows.Forms.TextBox Nametb;
        private System.Windows.Forms.DataGridView dataGridViewEx;
        private System.Windows.Forms.TextBox Anntb;
        private System.Windows.Forms.TextBox Doptb;
        private System.Windows.Forms.Button Izmbutton;
        private System.Windows.Forms.Button Delbutton;
        private System.Windows.Forms.Button ObnovButton;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ComboBox SearchFieldComboBox;
        private System.Windows.Forms.Button CreateCardButton;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridViewTextBoxColumn iSBN;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDGV;
        private System.Windows.Forms.DataGridViewComboBoxColumn kautorDGV;
        private System.Windows.Forms.DataGridViewTextBoxColumn yearDGV;
        private System.Windows.Forms.DataGridViewComboBoxColumn kizdDGV;
        private System.Windows.Forms.DataGridViewComboBoxColumn kgenreDGV;
        private System.Windows.Forms.DataGridViewTextBoxColumn langDGV;
    }
}

