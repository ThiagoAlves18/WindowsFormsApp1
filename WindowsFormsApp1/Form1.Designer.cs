namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTemperatura = new System.Windows.Forms.Label();
            this.txbTemperatura = new System.Windows.Forms.TextBox();
            this.btnLer = new System.Windows.Forms.Button();
            this.lblData = new System.Windows.Forms.Label();
            this.pibClima = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pibClima)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Palatino Linotype", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(-3, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(303, 50);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "TEMPERATURA";
            // 
            // lblTemperatura
            // 
            this.lblTemperatura.AutoSize = true;
            this.lblTemperatura.Font = new System.Drawing.Font("Sitka Banner", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemperatura.Location = new System.Drawing.Point(43, 50);
            this.lblTemperatura.Name = "lblTemperatura";
            this.lblTemperatura.Size = new System.Drawing.Size(193, 28);
            this.lblTemperatura.TabIndex = 1;
            this.lblTemperatura.Text = "Quantos graus está hoje?";
            // 
            // txbTemperatura
            // 
            this.txbTemperatura.Location = new System.Drawing.Point(91, 81);
            this.txbTemperatura.Name = "txbTemperatura";
            this.txbTemperatura.Size = new System.Drawing.Size(100, 20);
            this.txbTemperatura.TabIndex = 2;
            this.txbTemperatura.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txbTemperatura_KeyDown);
            this.txbTemperatura.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txbTemperatura_KeyPress);
            // 
            // btnLer
            // 
            this.btnLer.BackColor = System.Drawing.SystemColors.GrayText;
            this.btnLer.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLer.Location = new System.Drawing.Point(48, 107);
            this.btnLer.Name = "btnLer";
            this.btnLer.Size = new System.Drawing.Size(188, 30);
            this.btnLer.TabIndex = 3;
            this.btnLer.Text = "VERIFICAR TEMPERATURA";
            this.btnLer.UseVisualStyleBackColor = false;
            this.btnLer.Click += new System.EventHandler(this.btnLer_Click);
            // 
            // lblData
            // 
            this.lblData.AutoSize = true;
            this.lblData.Font = new System.Drawing.Font("Sitka Banner", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblData.Location = new System.Drawing.Point(95, 140);
            this.lblData.Name = "lblData";
            this.lblData.Size = new System.Drawing.Size(0, 28);
            this.lblData.TabIndex = 5;
            // 
            // pibClima
            // 
            this.pibClima.Location = new System.Drawing.Point(6, 171);
            this.pibClima.Name = "pibClima";
            this.pibClima.Size = new System.Drawing.Size(288, 223);
            this.pibClima.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pibClima.TabIndex = 4;
            this.pibClima.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(313, 450);
            this.Controls.Add(this.lblData);
            this.Controls.Add(this.pibClima);
            this.Controls.Add(this.btnLer);
            this.Controls.Add(this.txbTemperatura);
            this.Controls.Add(this.lblTemperatura);
            this.Controls.Add(this.lblTitulo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Temperatura";
            ((System.ComponentModel.ISupportInitialize)(this.pibClima)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTemperatura;
        private System.Windows.Forms.TextBox txbTemperatura;
        private System.Windows.Forms.Button btnLer;
        private System.Windows.Forms.PictureBox pibClima;
        private System.Windows.Forms.Label lblData;
    }
}

