
namespace iDnevnik
{
    partial class ProfPocetna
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
            this.bIzostanak = new System.Windows.Forms.Button();
            this.bOcena = new System.Windows.Forms.Button();
            this.bPrikaz = new System.Windows.Forms.Button();
            this.bPrikazIz = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // bIzostanak
            // 
            this.bIzostanak.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bIzostanak.Font = new System.Drawing.Font("Ubuntu Light", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bIzostanak.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(53)))), ((int)(((byte)(87)))));
            this.bIzostanak.Location = new System.Drawing.Point(71, 74);
            this.bIzostanak.Name = "bIzostanak";
            this.bIzostanak.Size = new System.Drawing.Size(252, 67);
            this.bIzostanak.TabIndex = 0;
            this.bIzostanak.Text = "Upisi izostanak";
            this.bIzostanak.UseVisualStyleBackColor = true;
            this.bIzostanak.Click += new System.EventHandler(this.bIzostanak_Click);
            // 
            // bOcena
            // 
            this.bOcena.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bOcena.Font = new System.Drawing.Font("Ubuntu Light", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bOcena.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(53)))), ((int)(((byte)(87)))));
            this.bOcena.Location = new System.Drawing.Point(71, 177);
            this.bOcena.Name = "bOcena";
            this.bOcena.Size = new System.Drawing.Size(252, 67);
            this.bOcena.TabIndex = 1;
            this.bOcena.Text = "Upisi ocenu";
            this.bOcena.UseVisualStyleBackColor = true;
            this.bOcena.Click += new System.EventHandler(this.bOcena_Click);
            // 
            // bPrikaz
            // 
            this.bPrikaz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bPrikaz.Font = new System.Drawing.Font("Ubuntu Light", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bPrikaz.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(53)))), ((int)(((byte)(87)))));
            this.bPrikaz.Location = new System.Drawing.Point(462, 177);
            this.bPrikaz.Name = "bPrikaz";
            this.bPrikaz.Size = new System.Drawing.Size(252, 67);
            this.bPrikaz.TabIndex = 2;
            this.bPrikaz.Text = "Prikaz ocena";
            this.bPrikaz.UseVisualStyleBackColor = true;
            this.bPrikaz.Click += new System.EventHandler(this.bPrikaz_Click);
            // 
            // bPrikazIz
            // 
            this.bPrikazIz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bPrikazIz.Font = new System.Drawing.Font("Ubuntu Light", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bPrikazIz.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(53)))), ((int)(((byte)(87)))));
            this.bPrikazIz.Location = new System.Drawing.Point(462, 74);
            this.bPrikazIz.Name = "bPrikazIz";
            this.bPrikazIz.Size = new System.Drawing.Size(252, 67);
            this.bPrikazIz.TabIndex = 3;
            this.bPrikazIz.Text = "Prikaz izostanaka";
            this.bPrikazIz.UseVisualStyleBackColor = true;
            this.bPrikazIz.Click += new System.EventHandler(this.bPrikazIz_Click);
            // 
            // ProfPocetna
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(250)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.bPrikazIz);
            this.Controls.Add(this.bPrikaz);
            this.Controls.Add(this.bOcena);
            this.Controls.Add(this.bIzostanak);
            this.Name = "ProfPocetna";
            this.Text = "ProfPocetna";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button bIzostanak;
        private System.Windows.Forms.Button bOcena;
        private System.Windows.Forms.Button bPrikaz;
        private System.Windows.Forms.Button bPrikazIz;
    }
}