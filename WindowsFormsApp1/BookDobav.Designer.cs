namespace WindowsFormsApp1
{
    partial class BookDobav
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label iSBNLabel;
            System.Windows.Forms.Label nameLabel;
            System.Windows.Forms.Label yearLabel;
            System.Windows.Forms.Label stLabel;
            System.Windows.Forms.Label langLabel;
            System.Windows.Forms.Label annotLabel;
            System.Windows.Forms.Label dopLabel;
            System.Windows.Forms.Label kautorLabel;
            System.Windows.Forms.Label kizdLabel;
            System.Windows.Forms.Label kgenreLabel;
            System.Windows.Forms.Label dateLabel;
            System.Windows.Forms.Label mestLabel;
            System.Windows.Forms.Label coastLabel;
            System.Windows.Forms.Label colvoLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookDobav));
            this.label1 = new System.Windows.Forms.Label();
            this.savebutton = new System.Windows.Forms.Button();
            this.exitbutton = new System.Windows.Forms.Button();
            this.bibliotekaDataSet1 = new WindowsFormsApp1.BibliotekaDataSet1();
            this.bookBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bookTableAdapter = new WindowsFormsApp1.BibliotekaDataSet1TableAdapters.bookTableAdapter();
            this.tableAdapterManager = new WindowsFormsApp1.BibliotekaDataSet1TableAdapters.TableAdapterManager();
            this.autorTableAdapter = new WindowsFormsApp1.BibliotekaDataSet1TableAdapters.autorTableAdapter();
            this.iSBNTextBox = new System.Windows.Forms.TextBox();
            this.nameTextBox = new System.Windows.Forms.TextBox();
            this.yearTextBox = new System.Windows.Forms.TextBox();
            this.stTextBox = new System.Windows.Forms.TextBox();
            this.langTextBox = new System.Windows.Forms.TextBox();
            this.annotTextBox = new System.Windows.Forms.TextBox();
            this.dopTextBox = new System.Windows.Forms.TextBox();
            this.kautorComboBox = new System.Windows.Forms.ComboBox();
            this.autorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.kizdComboBox = new System.Windows.Forms.ComboBox();
            this.izdBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.kgenreComboBox = new System.Windows.Forms.ComboBox();
            this.genreBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.exBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.izdTableAdapter = new WindowsFormsApp1.BibliotekaDataSet1TableAdapters.izdTableAdapter();
            this.genreTableAdapter = new WindowsFormsApp1.BibliotekaDataSet1TableAdapters.genreTableAdapter();
            this.exTableAdapter = new WindowsFormsApp1.BibliotekaDataSet1TableAdapters.exTableAdapter();
            this.dateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.mestTextBox = new System.Windows.Forms.TextBox();
            this.coastTextBox = new System.Windows.Forms.TextBox();
            this.colvoTextBox = new System.Windows.Forms.TextBox();
            iSBNLabel = new System.Windows.Forms.Label();
            nameLabel = new System.Windows.Forms.Label();
            yearLabel = new System.Windows.Forms.Label();
            stLabel = new System.Windows.Forms.Label();
            langLabel = new System.Windows.Forms.Label();
            annotLabel = new System.Windows.Forms.Label();
            dopLabel = new System.Windows.Forms.Label();
            kautorLabel = new System.Windows.Forms.Label();
            kizdLabel = new System.Windows.Forms.Label();
            kgenreLabel = new System.Windows.Forms.Label();
            dateLabel = new System.Windows.Forms.Label();
            mestLabel = new System.Windows.Forms.Label();
            coastLabel = new System.Windows.Forms.Label();
            colvoLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.bibliotekaDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bookBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.autorBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.izdBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.genreBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.exBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // iSBNLabel
            // 
            iSBNLabel.AutoSize = true;
            iSBNLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            iSBNLabel.Location = new System.Drawing.Point(12, 41);
            iSBNLabel.Name = "iSBNLabel";
            iSBNLabel.Size = new System.Drawing.Size(50, 19);
            iSBNLabel.TabIndex = 4;
            iSBNLabel.Text = "ISBN:";
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            nameLabel.Location = new System.Drawing.Point(10, 95);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new System.Drawing.Size(77, 19);
            nameLabel.TabIndex = 6;
            nameLabel.Text = "Название";
            // 
            // yearLabel
            // 
            yearLabel.AutoSize = true;
            yearLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            yearLabel.Location = new System.Drawing.Point(254, 326);
            yearLabel.Name = "yearLabel";
            yearLabel.Size = new System.Drawing.Size(35, 19);
            yearLabel.TabIndex = 10;
            yearLabel.Text = "Год";
            // 
            // stLabel
            // 
            stLabel.AutoSize = true;
            stLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            stLabel.Location = new System.Drawing.Point(133, 326);
            stLabel.Name = "stLabel";
            stLabel.Size = new System.Drawing.Size(32, 19);
            stLabel.TabIndex = 16;
            stLabel.Text = "Ст.";
            // 
            // langLabel
            // 
            langLabel.AutoSize = true;
            langLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            langLabel.Location = new System.Drawing.Point(12, 326);
            langLabel.Name = "langLabel";
            langLabel.Size = new System.Drawing.Size(45, 19);
            langLabel.TabIndex = 18;
            langLabel.Text = "Язык";
            // 
            // annotLabel
            // 
            annotLabel.AutoSize = true;
            annotLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            annotLabel.Location = new System.Drawing.Point(12, 388);
            annotLabel.Name = "annotLabel";
            annotLabel.Size = new System.Drawing.Size(89, 19);
            annotLabel.TabIndex = 20;
            annotLabel.Text = "Аннотация";
            // 
            // dopLabel
            // 
            dopLabel.AutoSize = true;
            dopLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            dopLabel.Location = new System.Drawing.Point(12, 505);
            dopLabel.Name = "dopLabel";
            dopLabel.Size = new System.Drawing.Size(125, 19);
            dopLabel.TabIndex = 22;
            dopLabel.Text = "Дополнительно";
            // 
            // kautorLabel
            // 
            kautorLabel.AutoSize = true;
            kautorLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            kautorLabel.Location = new System.Drawing.Point(12, 148);
            kautorLabel.Name = "kautorLabel";
            kautorLabel.Size = new System.Drawing.Size(54, 19);
            kautorLabel.TabIndex = 23;
            kautorLabel.Text = "Автор";
            // 
            // kizdLabel
            // 
            kizdLabel.AutoSize = true;
            kizdLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            kizdLabel.Location = new System.Drawing.Point(9, 206);
            kizdLabel.Name = "kizdLabel";
            kizdLabel.Size = new System.Drawing.Size(109, 19);
            kizdLabel.TabIndex = 24;
            kizdLabel.Text = "Издательство";
            // 
            // kgenreLabel
            // 
            kgenreLabel.AutoSize = true;
            kgenreLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            kgenreLabel.Location = new System.Drawing.Point(12, 267);
            kgenreLabel.Name = "kgenreLabel";
            kgenreLabel.Size = new System.Drawing.Size(49, 19);
            kgenreLabel.TabIndex = 25;
            kgenreLabel.Text = "Жанр";
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            dateLabel.Location = new System.Drawing.Point(453, 94);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new System.Drawing.Size(125, 19);
            dateLabel.TabIndex = 28;
            dateLabel.Text = "дата получения";
            // 
            // mestLabel
            // 
            mestLabel.AutoSize = true;
            mestLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            mestLabel.Location = new System.Drawing.Point(453, 148);
            mestLabel.Name = "mestLabel";
            mestLabel.Size = new System.Drawing.Size(115, 19);
            mestLabel.TabIndex = 29;
            mestLabel.Text = "расположение";
            // 
            // coastLabel
            // 
            coastLabel.AutoSize = true;
            coastLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            coastLabel.Location = new System.Drawing.Point(598, 147);
            coastLabel.Name = "coastLabel";
            coastLabel.Size = new System.Drawing.Size(43, 19);
            coastLabel.TabIndex = 30;
            coastLabel.Text = "цена";
            // 
            // colvoLabel
            // 
            colvoLabel.AutoSize = true;
            colvoLabel.Font = new System.Drawing.Font("Tahoma", 12F);
            colvoLabel.Location = new System.Drawing.Point(739, 148);
            colvoLabel.Name = "colvoLabel";
            colvoLabel.Size = new System.Drawing.Size(93, 19);
            colvoLabel.TabIndex = 32;
            colvoLabel.Text = "количество";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label1.Location = new System.Drawing.Point(549, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(223, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Информация об экземплярах";
            // 
            // savebutton
            // 
            this.savebutton.BackColor = System.Drawing.Color.OldLace;
            this.savebutton.Font = new System.Drawing.Font("Tahoma", 12F);
            this.savebutton.Location = new System.Drawing.Point(748, 591);
            this.savebutton.Name = "savebutton";
            this.savebutton.Size = new System.Drawing.Size(95, 30);
            this.savebutton.TabIndex = 1;
            this.savebutton.Text = "Сохранить";
            this.savebutton.UseVisualStyleBackColor = false;
            this.savebutton.Click += new System.EventHandler(this.button1_Click);
            // 
            // exitbutton
            // 
            this.exitbutton.BackColor = System.Drawing.Color.OldLace;
            this.exitbutton.Font = new System.Drawing.Font("Tahoma", 12F);
            this.exitbutton.Location = new System.Drawing.Point(12, 591);
            this.exitbutton.Name = "exitbutton";
            this.exitbutton.Size = new System.Drawing.Size(95, 30);
            this.exitbutton.TabIndex = 2;
            this.exitbutton.Text = "Выйти";
            this.exitbutton.UseVisualStyleBackColor = false;
            this.exitbutton.Click += new System.EventHandler(this.button2_Click);
            // 
            // bibliotekaDataSet1
            // 
            this.bibliotekaDataSet1.DataSetName = "BibliotekaDataSet1";
            this.bibliotekaDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bookBindingSource
            // 
            this.bookBindingSource.DataMember = "book";
            this.bookBindingSource.DataSource = this.bibliotekaDataSet1;
            // 
            // bookTableAdapter
            // 
            this.bookTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.adminTableAdapter = null;
            this.tableAdapterManager.autorTableAdapter = this.autorTableAdapter;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.bookTableAdapter = this.bookTableAdapter;
            this.tableAdapterManager.exTableAdapter = null;
            this.tableAdapterManager.genreTableAdapter = null;
            this.tableAdapterManager.izdTableAdapter = null;
            this.tableAdapterManager.UpdateOrder = WindowsFormsApp1.BibliotekaDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // autorTableAdapter
            // 
            this.autorTableAdapter.ClearBeforeFill = true;
            // 
            // iSBNTextBox
            // 
            this.iSBNTextBox.BackColor = System.Drawing.Color.OldLace;
            this.iSBNTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bookBindingSource, "ISBN", true));
            this.iSBNTextBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.iSBNTextBox.Location = new System.Drawing.Point(13, 62);
            this.iSBNTextBox.Name = "iSBNTextBox";
            this.iSBNTextBox.Size = new System.Drawing.Size(412, 27);
            this.iSBNTextBox.TabIndex = 5;
            // 
            // nameTextBox
            // 
            this.nameTextBox.BackColor = System.Drawing.Color.OldLace;
            this.nameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bookBindingSource, "name", true));
            this.nameTextBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.nameTextBox.Location = new System.Drawing.Point(12, 116);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new System.Drawing.Size(414, 27);
            this.nameTextBox.TabIndex = 7;
            // 
            // yearTextBox
            // 
            this.yearTextBox.BackColor = System.Drawing.Color.OldLace;
            this.yearTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bookBindingSource, "year", true));
            this.yearTextBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.yearTextBox.Location = new System.Drawing.Point(257, 351);
            this.yearTextBox.Name = "yearTextBox";
            this.yearTextBox.Size = new System.Drawing.Size(121, 27);
            this.yearTextBox.TabIndex = 11;
            // 
            // stTextBox
            // 
            this.stTextBox.BackColor = System.Drawing.Color.OldLace;
            this.stTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bookBindingSource, "st", true));
            this.stTextBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.stTextBox.Location = new System.Drawing.Point(136, 351);
            this.stTextBox.Name = "stTextBox";
            this.stTextBox.Size = new System.Drawing.Size(92, 27);
            this.stTextBox.TabIndex = 17;
            // 
            // langTextBox
            // 
            this.langTextBox.BackColor = System.Drawing.Color.OldLace;
            this.langTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bookBindingSource, "lang", true));
            this.langTextBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.langTextBox.Location = new System.Drawing.Point(15, 351);
            this.langTextBox.Name = "langTextBox";
            this.langTextBox.Size = new System.Drawing.Size(79, 27);
            this.langTextBox.TabIndex = 19;
            // 
            // annotTextBox
            // 
            this.annotTextBox.BackColor = System.Drawing.Color.OldLace;
            this.annotTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bookBindingSource, "annot", true));
            this.annotTextBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.annotTextBox.Location = new System.Drawing.Point(15, 409);
            this.annotTextBox.Multiline = true;
            this.annotTextBox.Name = "annotTextBox";
            this.annotTextBox.Size = new System.Drawing.Size(411, 84);
            this.annotTextBox.TabIndex = 21;
            // 
            // dopTextBox
            // 
            this.dopTextBox.BackColor = System.Drawing.Color.OldLace;
            this.dopTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bookBindingSource, "dop", true));
            this.dopTextBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.dopTextBox.Location = new System.Drawing.Point(15, 526);
            this.dopTextBox.Multiline = true;
            this.dopTextBox.Name = "dopTextBox";
            this.dopTextBox.Size = new System.Drawing.Size(411, 56);
            this.dopTextBox.TabIndex = 23;
            // 
            // kautorComboBox
            // 
            this.kautorComboBox.BackColor = System.Drawing.Color.OldLace;
            this.kautorComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bookBindingSource, "kautor", true));
            this.kautorComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.kautorComboBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.kautorComboBox.FormattingEnabled = true;
            this.kautorComboBox.Location = new System.Drawing.Point(12, 169);
            this.kautorComboBox.MaxDropDownItems = 100;
            this.kautorComboBox.Name = "kautorComboBox";
            this.kautorComboBox.Size = new System.Drawing.Size(413, 27);
            this.kautorComboBox.TabIndex = 24;
            // 
            // autorBindingSource
            // 
            this.autorBindingSource.DataMember = "autor";
            this.autorBindingSource.DataSource = this.bibliotekaDataSet1;
            // 
            // kizdComboBox
            // 
            this.kizdComboBox.BackColor = System.Drawing.Color.OldLace;
            this.kizdComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bookBindingSource, "kizd", true));
            this.kizdComboBox.DataSource = this.izdBindingSource;
            this.kizdComboBox.DisplayMember = "nameizd";
            this.kizdComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.kizdComboBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.kizdComboBox.FormattingEnabled = true;
            this.kizdComboBox.Location = new System.Drawing.Point(13, 227);
            this.kizdComboBox.MaxDropDownItems = 100;
            this.kizdComboBox.Name = "kizdComboBox";
            this.kizdComboBox.Size = new System.Drawing.Size(414, 27);
            this.kizdComboBox.TabIndex = 25;
            this.kizdComboBox.ValueMember = "kizd";
            // 
            // izdBindingSource
            // 
            this.izdBindingSource.DataMember = "izd";
            this.izdBindingSource.DataSource = this.bibliotekaDataSet1;
            // 
            // kgenreComboBox
            // 
            this.kgenreComboBox.BackColor = System.Drawing.Color.OldLace;
            this.kgenreComboBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.bookBindingSource, "kgenre", true));
            this.kgenreComboBox.DataSource = this.genreBindingSource;
            this.kgenreComboBox.DisplayMember = "namegenre";
            this.kgenreComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.kgenreComboBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.kgenreComboBox.FormattingEnabled = true;
            this.kgenreComboBox.Location = new System.Drawing.Point(13, 288);
            this.kgenreComboBox.MaxDropDownItems = 100;
            this.kgenreComboBox.Name = "kgenreComboBox";
            this.kgenreComboBox.Size = new System.Drawing.Size(414, 27);
            this.kgenreComboBox.TabIndex = 26;
            this.kgenreComboBox.ValueMember = "kgenre";
            // 
            // genreBindingSource
            // 
            this.genreBindingSource.DataMember = "genre";
            this.genreBindingSource.DataSource = this.bibliotekaDataSet1;
            // 
            // exBindingSource
            // 
            this.exBindingSource.DataMember = "ex";
            this.exBindingSource.DataSource = this.bibliotekaDataSet1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label2.Location = new System.Drawing.Point(324, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 19);
            this.label2.TabIndex = 28;
            this.label2.Text = "Добавление книги";
            // 
            // izdTableAdapter
            // 
            this.izdTableAdapter.ClearBeforeFill = true;
            // 
            // genreTableAdapter
            // 
            this.genreTableAdapter.ClearBeforeFill = true;
            // 
            // exTableAdapter
            // 
            this.exTableAdapter.ClearBeforeFill = true;
            // 
            // dateDateTimePicker
            // 
            this.dateDateTimePicker.CalendarMonthBackground = System.Drawing.Color.OldLace;
            this.dateDateTimePicker.CalendarTitleBackColor = System.Drawing.Color.OldLace;
            this.dateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.exBindingSource, "date", true));
            this.dateDateTimePicker.Font = new System.Drawing.Font("Tahoma", 12F);
            this.dateDateTimePicker.Location = new System.Drawing.Point(457, 116);
            this.dateDateTimePicker.Name = "dateDateTimePicker";
            this.dateDateTimePicker.Size = new System.Drawing.Size(386, 27);
            this.dateDateTimePicker.TabIndex = 29;
            // 
            // mestTextBox
            // 
            this.mestTextBox.BackColor = System.Drawing.Color.OldLace;
            this.mestTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.exBindingSource, "mest", true));
            this.mestTextBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.mestTextBox.Location = new System.Drawing.Point(457, 169);
            this.mestTextBox.Name = "mestTextBox";
            this.mestTextBox.Size = new System.Drawing.Size(100, 27);
            this.mestTextBox.TabIndex = 30;
            // 
            // coastTextBox
            // 
            this.coastTextBox.BackColor = System.Drawing.Color.OldLace;
            this.coastTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.exBindingSource, "coast", true));
            this.coastTextBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.coastTextBox.Location = new System.Drawing.Point(602, 169);
            this.coastTextBox.Name = "coastTextBox";
            this.coastTextBox.Size = new System.Drawing.Size(100, 27);
            this.coastTextBox.TabIndex = 31;
            // 
            // colvoTextBox
            // 
            this.colvoTextBox.BackColor = System.Drawing.Color.OldLace;
            this.colvoTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.exBindingSource, "colvo", true));
            this.colvoTextBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colvoTextBox.Location = new System.Drawing.Point(743, 169);
            this.colvoTextBox.Name = "colvoTextBox";
            this.colvoTextBox.Size = new System.Drawing.Size(100, 27);
            this.colvoTextBox.TabIndex = 33;
            // 
            // BookDobav
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(855, 632);
            this.Controls.Add(colvoLabel);
            this.Controls.Add(this.colvoTextBox);
            this.Controls.Add(coastLabel);
            this.Controls.Add(this.coastTextBox);
            this.Controls.Add(mestLabel);
            this.Controls.Add(this.mestTextBox);
            this.Controls.Add(dateLabel);
            this.Controls.Add(this.dateDateTimePicker);
            this.Controls.Add(this.label2);
            this.Controls.Add(kgenreLabel);
            this.Controls.Add(this.kgenreComboBox);
            this.Controls.Add(kizdLabel);
            this.Controls.Add(this.kizdComboBox);
            this.Controls.Add(kautorLabel);
            this.Controls.Add(this.kautorComboBox);
            this.Controls.Add(dopLabel);
            this.Controls.Add(this.dopTextBox);
            this.Controls.Add(annotLabel);
            this.Controls.Add(this.annotTextBox);
            this.Controls.Add(langLabel);
            this.Controls.Add(this.langTextBox);
            this.Controls.Add(stLabel);
            this.Controls.Add(this.stTextBox);
            this.Controls.Add(yearLabel);
            this.Controls.Add(this.yearTextBox);
            this.Controls.Add(nameLabel);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(iSBNLabel);
            this.Controls.Add(this.iSBNTextBox);
            this.Controls.Add(this.exitbutton);
            this.Controls.Add(this.savebutton);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "BookDobav";
            this.Text = "Книги";
            this.Load += new System.EventHandler(this.BookDobav_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bibliotekaDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bookBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.autorBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.izdBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.genreBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.exBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button savebutton;
        private System.Windows.Forms.Button exitbutton;
        private BibliotekaDataSet1 bibliotekaDataSet1;
        private System.Windows.Forms.BindingSource bookBindingSource;
        private BibliotekaDataSet1TableAdapters.bookTableAdapter bookTableAdapter;
        private BibliotekaDataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox iSBNTextBox;
        private System.Windows.Forms.TextBox nameTextBox;
        private System.Windows.Forms.TextBox yearTextBox;
        private System.Windows.Forms.TextBox stTextBox;
        private System.Windows.Forms.TextBox langTextBox;
        private System.Windows.Forms.TextBox annotTextBox;
        private System.Windows.Forms.TextBox dopTextBox;
        private System.Windows.Forms.ComboBox kautorComboBox;
        private System.Windows.Forms.ComboBox kizdComboBox;
        private System.Windows.Forms.ComboBox kgenreComboBox;
        private System.Windows.Forms.Label label2;
        private BibliotekaDataSet1TableAdapters.autorTableAdapter autorTableAdapter;
        private System.Windows.Forms.BindingSource autorBindingSource;
        private System.Windows.Forms.BindingSource izdBindingSource;
        private BibliotekaDataSet1TableAdapters.izdTableAdapter izdTableAdapter;
        private System.Windows.Forms.BindingSource genreBindingSource;
        private BibliotekaDataSet1TableAdapters.genreTableAdapter genreTableAdapter;
        private System.Windows.Forms.BindingSource exBindingSource;
        private BibliotekaDataSet1TableAdapters.exTableAdapter exTableAdapter;
        private System.Windows.Forms.DateTimePicker dateDateTimePicker;
        private System.Windows.Forms.TextBox mestTextBox;
        private System.Windows.Forms.TextBox coastTextBox;
        private System.Windows.Forms.TextBox colvoTextBox;
    }
}