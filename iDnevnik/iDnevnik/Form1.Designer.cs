
namespace iDnevnik
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.bProfesor = new System.Windows.Forms.Button();
            this.bUcenik = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Ubuntu Light", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(53)))), ((int)(((byte)(87)))));
            this.label1.Location = new System.Drawing.Point(173, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(220, 59);
            this.label1.TabIndex = 0;
            this.label1.Text = "iDnevnik";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // bProfesor
            // 
            this.bProfesor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(218)))), ((int)(((byte)(220)))));
            this.bProfesor.FlatAppearance.BorderSize = 0;
            this.bProfesor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bProfesor.Font = new System.Drawing.Font("Ubuntu Light", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bProfesor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(53)))), ((int)(((byte)(87)))));
            this.bProfesor.Location = new System.Drawing.Point(-9, 271);
            this.bProfesor.Name = "bProfesor";
            this.bProfesor.Size = new System.Drawing.Size(288, 197);
            this.bProfesor.TabIndex = 1;
            this.bProfesor.Text = "Ucitelj";
            this.bProfesor.UseVisualStyleBackColor = false;
            this.bProfesor.Click += new System.EventHandler(this.bProfesor_Click);
            // 
            // bUcenik
            // 
            this.bUcenik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(168)))), ((int)(((byte)(218)))), ((int)(((byte)(220)))));
            this.bUcenik.FlatAppearance.BorderSize = 0;
            this.bUcenik.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bUcenik.Font = new System.Drawing.Font("Ubuntu Light", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bUcenik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(53)))), ((int)(((byte)(87)))));
            this.bUcenik.Location = new System.Drawing.Point(285, 271);
            this.bUcenik.Name = "bUcenik";
            this.bUcenik.Size = new System.Drawing.Size(306, 197);
            this.bUcenik.TabIndex = 2;
            this.bUcenik.Text = "Ucenik";
            this.bUcenik.UseVisualStyleBackColor = false;
            this.bUcenik.Click += new System.EventHandler(this.bUcenik_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Ubuntu Light", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(53)))), ((int)(((byte)(87)))));
            this.label2.Location = new System.Drawing.Point(133, 190);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(300, 45);
            this.label2.TabIndex = 3;
            this.label2.Text = "Prijavite se kao :";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(250)))), ((int)(((byte)(238)))));
            this.ClientSize = new System.Drawing.Size(584, 461);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.bUcenik);
            this.Controls.Add(this.bProfesor);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button bProfesor;
        private System.Windows.Forms.Button bUcenik;
        private System.Windows.Forms.Label label2;
    }
}

