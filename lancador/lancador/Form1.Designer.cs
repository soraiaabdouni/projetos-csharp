namespace lancador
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.comboBoxHorizontal = new System.Windows.Forms.ComboBox();
            this.comboBoxVertical = new System.Windows.Forms.ComboBox();
            this.buttonLancar = new System.Windows.Forms.Button();
            this.timerMovimento = new System.Windows.Forms.Timer(this.components);
            this.labelHorizontal = new System.Windows.Forms.Label();
            this.labelVertical = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(32, 289);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(71, 66);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // comboBoxHorizontal
            // 
            this.comboBoxHorizontal.FormattingEnabled = true;
            this.comboBoxHorizontal.Items.AddRange(new object[] {
            "20",
            "40",
            "60",
            "80",
            "100"});
            this.comboBoxHorizontal.Location = new System.Drawing.Point(164, 34);
            this.comboBoxHorizontal.Name = "comboBoxHorizontal";
            this.comboBoxHorizontal.Size = new System.Drawing.Size(121, 24);
            this.comboBoxHorizontal.TabIndex = 1;
            // 
            // comboBoxVertical
            // 
            this.comboBoxVertical.FormattingEnabled = true;
            this.comboBoxVertical.Items.AddRange(new object[] {
            "50",
            "100",
            "150",
            "200",
            "250"});
            this.comboBoxVertical.Location = new System.Drawing.Point(164, 97);
            this.comboBoxVertical.Name = "comboBoxVertical";
            this.comboBoxVertical.Size = new System.Drawing.Size(121, 24);
            this.comboBoxVertical.TabIndex = 2;
            // 
            // buttonLancar
            // 
            this.buttonLancar.Location = new System.Drawing.Point(328, 69);
            this.buttonLancar.Name = "buttonLancar";
            this.buttonLancar.Size = new System.Drawing.Size(75, 23);
            this.buttonLancar.TabIndex = 3;
            this.buttonLancar.Text = "Lançar";
            this.buttonLancar.UseVisualStyleBackColor = true;
            this.buttonLancar.Click += new System.EventHandler(this.buttonLancar_Click);
            // 
            // timerMovimento
            // 
            this.timerMovimento.Tick += new System.EventHandler(this.timerMovimento_Tick);
            // 
            // labelHorizontal
            // 
            this.labelHorizontal.AutoSize = true;
            this.labelHorizontal.Location = new System.Drawing.Point(49, 34);
            this.labelHorizontal.Name = "labelHorizontal";
            this.labelHorizontal.Size = new System.Drawing.Size(91, 16);
            this.labelHorizontal.TabIndex = 4;
            this.labelHorizontal.Text = "Velocidade X:";
            // 
            // labelVertical
            // 
            this.labelVertical.AutoSize = true;
            this.labelVertical.Location = new System.Drawing.Point(48, 97);
            this.labelVertical.Name = "labelVertical";
            this.labelVertical.Size = new System.Drawing.Size(92, 16);
            this.labelVertical.TabIndex = 5;
            this.labelVertical.Text = "Velocidade Y:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelVertical);
            this.Controls.Add(this.labelHorizontal);
            this.Controls.Add(this.buttonLancar);
            this.Controls.Add(this.comboBoxVertical);
            this.Controls.Add(this.comboBoxHorizontal);
            this.Controls.Add(this.pictureBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox comboBoxHorizontal;
        private System.Windows.Forms.ComboBox comboBoxVertical;
        private System.Windows.Forms.Button buttonLancar;
        private System.Windows.Forms.Timer timerMovimento;
        private System.Windows.Forms.Label labelHorizontal;
        private System.Windows.Forms.Label labelVertical;
    }
}

