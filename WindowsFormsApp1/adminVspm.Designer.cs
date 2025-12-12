namespace WindowsFormsApp1
{
    partial class adminVspm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(adminVspm));
            this.Add = new System.Windows.Forms.Button();
            this.Delete = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Add
            // 
            this.Add.BackColor = System.Drawing.Color.OldLace;
            this.Add.Font = new System.Drawing.Font("Tahoma", 12F);
            this.Add.Location = new System.Drawing.Point(38, 33);
            this.Add.Name = "Add";
            this.Add.Size = new System.Drawing.Size(230, 30);
            this.Add.TabIndex = 0;
            this.Add.Text = "Добавить админиcтратора";
            this.Add.UseVisualStyleBackColor = false;
            this.Add.Click += new System.EventHandler(this.Add_Click);
            // 
            // Delete
            // 
            this.Delete.BackColor = System.Drawing.Color.OldLace;
            this.Delete.Font = new System.Drawing.Font("Tahoma", 12F);
            this.Delete.Location = new System.Drawing.Point(38, 84);
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(230, 30);
            this.Delete.TabIndex = 1;
            this.Delete.Text = "Удалить администратора";
            this.Delete.UseVisualStyleBackColor = false;
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // adminVspm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(297, 145);
            this.Controls.Add(this.Delete);
            this.Controls.Add(this.Add);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "adminVspm";
            this.Text = "Работа с администраторами";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Add;
        private System.Windows.Forms.Button Delete;
    }
}