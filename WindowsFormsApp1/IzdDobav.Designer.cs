namespace WindowsFormsApp1
{
    partial class IzdDobav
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IzdDobav));
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.bibliotekaDataSet1 = new WindowsFormsApp1.BibliotekaDataSet1();
            this.izdBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.izdTableAdapter = new WindowsFormsApp1.BibliotekaDataSet1TableAdapters.izdTableAdapter();
            this.tableAdapterManager = new WindowsFormsApp1.BibliotekaDataSet1TableAdapters.TableAdapterManager();
            this.kizdTextBox = new System.Windows.Forms.TextBox();
            this.nameizdTextBox = new System.Windows.Forms.TextBox();
            this.adresTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.bibliotekaDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.izdBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label1.Location = new System.Drawing.Point(131, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(182, 19);
            this.label1.TabIndex = 0;
            this.label1.Text = "Добавить издательство";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.OldLace;
            this.button1.Font = new System.Drawing.Font("Tahoma", 12F);
            this.button1.Location = new System.Drawing.Point(350, 284);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(95, 30);
            this.button1.TabIndex = 1;
            this.button1.Text = "Сохранить";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.OldLace;
            this.button2.Font = new System.Drawing.Font("Tahoma", 12F);
            this.button2.Location = new System.Drawing.Point(12, 284);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(95, 30);
            this.button2.TabIndex = 2;
            this.button2.Text = "Выйти";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label2.Location = new System.Drawing.Point(7, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(185, 19);
            this.label2.TabIndex = 3;
            this.label2.Text = "Название издательства:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label3.Location = new System.Drawing.Point(9, 185);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(155, 19);
            this.label3.TabIndex = 4;
            this.label3.Text = "Адрес издательства";
            // 
            // bibliotekaDataSet1
            // 
            this.bibliotekaDataSet1.DataSetName = "BibliotekaDataSet1";
            this.bibliotekaDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // izdBindingSource
            // 
            this.izdBindingSource.DataMember = "izd";
            this.izdBindingSource.DataSource = this.bibliotekaDataSet1;
            // 
            // izdTableAdapter
            // 
            this.izdTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.adminTableAdapter = null;
            this.tableAdapterManager.autorTableAdapter = null;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.bookTableAdapter = null;
            this.tableAdapterManager.exTableAdapter = null;
            this.tableAdapterManager.genreTableAdapter = null;
            this.tableAdapterManager.izdTableAdapter = this.izdTableAdapter;
            this.tableAdapterManager.UpdateOrder = WindowsFormsApp1.BibliotekaDataSet1TableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // kizdTextBox
            // 
            this.kizdTextBox.BackColor = System.Drawing.Color.OldLace;
            this.kizdTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.izdBindingSource, "kizd", true));
            this.kizdTextBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.kizdTextBox.Location = new System.Drawing.Point(10, 67);
            this.kizdTextBox.Name = "kizdTextBox";
            this.kizdTextBox.Size = new System.Drawing.Size(435, 27);
            this.kizdTextBox.TabIndex = 7;
            // 
            // nameizdTextBox
            // 
            this.nameizdTextBox.BackColor = System.Drawing.Color.OldLace;
            this.nameizdTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.izdBindingSource, "nameizd", true));
            this.nameizdTextBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.nameizdTextBox.Location = new System.Drawing.Point(12, 125);
            this.nameizdTextBox.Name = "nameizdTextBox";
            this.nameizdTextBox.Size = new System.Drawing.Size(433, 27);
            this.nameizdTextBox.TabIndex = 9;
            // 
            // adresTextBox
            // 
            this.adresTextBox.BackColor = System.Drawing.Color.OldLace;
            this.adresTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.izdBindingSource, "adres", true));
            this.adresTextBox.Font = new System.Drawing.Font("Tahoma", 12F);
            this.adresTextBox.Location = new System.Drawing.Point(12, 206);
            this.adresTextBox.Name = "adresTextBox";
            this.adresTextBox.Size = new System.Drawing.Size(433, 27);
            this.adresTextBox.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label4.Location = new System.Drawing.Point(13, 48);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(139, 19);
            this.label4.TabIndex = 11;
            this.label4.Text = "Код издательства";
            // 
            // IzdDobav
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(457, 325);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.adresTextBox);
            this.Controls.Add(this.nameizdTextBox);
            this.Controls.Add(this.kizdTextBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "IzdDobav";
            this.Text = "Издательства";
            this.Load += new System.EventHandler(this.IzdDobav_Load);
            ((System.ComponentModel.ISupportInitialize)(this.bibliotekaDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.izdBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private BibliotekaDataSet1 bibliotekaDataSet1;
        private System.Windows.Forms.BindingSource izdBindingSource;
        private BibliotekaDataSet1TableAdapters.izdTableAdapter izdTableAdapter;
        private BibliotekaDataSet1TableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.TextBox kizdTextBox;
        private System.Windows.Forms.TextBox nameizdTextBox;
        private System.Windows.Forms.TextBox adresTextBox;
        private System.Windows.Forms.Label label4;
    }
}