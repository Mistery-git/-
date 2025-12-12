namespace WindowsFormsApp1
{
    partial class Sprav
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Sprav));
            this.autors = new System.Windows.Forms.Button();
            this.genres = new System.Windows.Forms.Button();
            this.izds = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // autors
            // 
            this.autors.BackColor = System.Drawing.Color.OldLace;
            this.autors.Font = new System.Drawing.Font("Tahoma", 12F);
            this.autors.Location = new System.Drawing.Point(58, 26);
            this.autors.Name = "autors";
            this.autors.Size = new System.Drawing.Size(120, 30);
            this.autors.TabIndex = 0;
            this.autors.Text = "Авторы";
            this.autors.UseVisualStyleBackColor = false;
            this.autors.Click += new System.EventHandler(this.autors_Click);
            // 
            // genres
            // 
            this.genres.BackColor = System.Drawing.Color.OldLace;
            this.genres.Font = new System.Drawing.Font("Tahoma", 12F);
            this.genres.Location = new System.Drawing.Point(58, 73);
            this.genres.Name = "genres";
            this.genres.Size = new System.Drawing.Size(120, 30);
            this.genres.TabIndex = 1;
            this.genres.Text = "Жанры";
            this.genres.UseVisualStyleBackColor = false;
            this.genres.Click += new System.EventHandler(this.genres_Click);
            // 
            // izds
            // 
            this.izds.BackColor = System.Drawing.Color.OldLace;
            this.izds.Font = new System.Drawing.Font("Tahoma", 12F);
            this.izds.Location = new System.Drawing.Point(58, 122);
            this.izds.Name = "izds";
            this.izds.Size = new System.Drawing.Size(120, 30);
            this.izds.TabIndex = 2;
            this.izds.Text = "Издательства";
            this.izds.UseVisualStyleBackColor = false;
            this.izds.Click += new System.EventHandler(this.izds_Click);
            // 
            // Sprav
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(237, 180);
            this.Controls.Add(this.izds);
            this.Controls.Add(this.genres);
            this.Controls.Add(this.autors);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Sprav";
            this.Text = "Справочники";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button autors;
        private System.Windows.Forms.Button genres;
        private System.Windows.Forms.Button izds;
    }
}