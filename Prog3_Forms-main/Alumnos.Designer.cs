namespace formulario
{
    partial class Alumnos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Alumnos));
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btn_limpiar = new Button();
            btn_cerrar = new Button();
            tb_nombre = new TextBox();
            tb_apellido = new TextBox();
            dtp_fechaNac = new DateTimePicker();
            cb_pais = new ComboBox();
            tb_edad = new TextBox();
            btn_calcular = new Button();
            panel1 = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel2 = new Panel();
            panel3 = new Panel();
            panel4 = new Panel();
            panel5 = new Panel();
            panel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(244, 204, 233);
            label1.Font = new Font("Rockwell", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(86, 2, 31);
            label1.Location = new Point(286, 37);
            label1.Name = "label1";
            label1.Size = new Size(102, 21);
            label1.TabIndex = 0;
            label1.Text = "ALUMNOS";
            // 
            // label2
            // 
            label2.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(86, 2, 31);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(72, 34);
            label2.TabIndex = 1;
            label2.Text = "Nombre:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            label3.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(86, 2, 31);
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(72, 34);
            label3.TabIndex = 1;
            label3.Text = "Apellido:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            label4.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(86, 2, 31);
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(144, 37);
            label4.TabIndex = 1;
            label4.Text = "Fecha de nacimiento:";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            label5.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(86, 2, 31);
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(44, 34);
            label5.TabIndex = 1;
            label5.Text = "Pais:";
            label5.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            label6.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(86, 2, 31);
            label6.Location = new Point(0, 0);
            label6.Name = "label6";
            label6.Size = new Size(51, 34);
            label6.TabIndex = 1;
            label6.Text = "Edad:";
            label6.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btn_limpiar
            // 
            btn_limpiar.Font = new Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_limpiar.ForeColor = Color.FromArgb(86, 2, 31);
            btn_limpiar.Location = new Point(189, 300);
            btn_limpiar.Name = "btn_limpiar";
            btn_limpiar.Size = new Size(82, 25);
            btn_limpiar.TabIndex = 2;
            btn_limpiar.Text = "LIMPIAR";
            btn_limpiar.UseVisualStyleBackColor = true;
            btn_limpiar.Click += btn_limpiar_Click;
            // 
            // btn_cerrar
            // 
            btn_cerrar.Font = new Font("Rockwell", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_cerrar.ForeColor = Color.FromArgb(86, 2, 31);
            btn_cerrar.Location = new Point(408, 300);
            btn_cerrar.Name = "btn_cerrar";
            btn_cerrar.Size = new Size(82, 25);
            btn_cerrar.TabIndex = 3;
            btn_cerrar.Text = "CERRAR";
            btn_cerrar.UseVisualStyleBackColor = true;
            btn_cerrar.Click += btn_cerrar_Click;
            // 
            // tb_nombre
            // 
            tb_nombre.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tb_nombre.Location = new Point(145, 6);
            tb_nombre.Name = "tb_nombre";
            tb_nombre.Size = new Size(258, 25);
            tb_nombre.TabIndex = 4;
            // 
            // tb_apellido
            // 
            tb_apellido.Location = new Point(145, 6);
            tb_apellido.Name = "tb_apellido";
            tb_apellido.Size = new Size(258, 25);
            tb_apellido.TabIndex = 5;
            // 
            // dtp_fechaNac
            // 
            dtp_fechaNac.Font = new Font("Arial", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtp_fechaNac.Location = new Point(147, 4);
            dtp_fechaNac.Name = "dtp_fechaNac";
            dtp_fechaNac.Size = new Size(256, 22);
            dtp_fechaNac.TabIndex = 6;
            // 
            // cb_pais
            // 
            cb_pais.FormattingEnabled = true;
            cb_pais.Location = new Point(144, 6);
            cb_pais.Name = "cb_pais";
            cb_pais.Size = new Size(256, 25);
            cb_pais.TabIndex = 7;
            // 
            // tb_edad
            // 
            tb_edad.Location = new Point(147, 6);
            tb_edad.Name = "tb_edad";
            tb_edad.Size = new Size(107, 25);
            tb_edad.TabIndex = 8;
            // 
            // btn_calcular
            // 
            btn_calcular.Font = new Font("Rockwell", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_calcular.ForeColor = Color.FromArgb(86, 2, 31);
            btn_calcular.Location = new Point(320, 5);
            btn_calcular.Name = "btn_calcular";
            btn_calcular.Size = new Size(82, 25);
            btn_calcular.TabIndex = 9;
            btn_calcular.Text = "Calcular";
            btn_calcular.UseVisualStyleBackColor = true;
            btn_calcular.Click += btn_calcular_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Controls.Add(tb_nombre);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(402, 34);
            panel1.TabIndex = 10;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(244, 204, 233);
            flowLayoutPanel1.Controls.Add(panel1);
            flowLayoutPanel1.Controls.Add(panel2);
            flowLayoutPanel1.Controls.Add(panel3);
            flowLayoutPanel1.Controls.Add(panel4);
            flowLayoutPanel1.Controls.Add(panel5);
            flowLayoutPanel1.Location = new Point(137, 80);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(411, 202);
            flowLayoutPanel1.TabIndex = 11;
            // 
            // panel2
            // 
            panel2.Controls.Add(label3);
            panel2.Controls.Add(tb_apellido);
            panel2.Location = new Point(3, 43);
            panel2.Name = "panel2";
            panel2.Size = new Size(402, 34);
            panel2.TabIndex = 12;
            // 
            // panel3
            // 
            panel3.Controls.Add(label4);
            panel3.Controls.Add(dtp_fechaNac);
            panel3.Location = new Point(3, 83);
            panel3.Name = "panel3";
            panel3.Size = new Size(402, 34);
            panel3.TabIndex = 12;
            // 
            // panel4
            // 
            panel4.Controls.Add(label5);
            panel4.Controls.Add(cb_pais);
            panel4.Location = new Point(3, 123);
            panel4.Name = "panel4";
            panel4.Size = new Size(402, 34);
            panel4.TabIndex = 12;
            // 
            // panel5
            // 
            panel5.Controls.Add(label6);
            panel5.Controls.Add(tb_edad);
            panel5.Controls.Add(btn_calcular);
            panel5.Location = new Point(3, 163);
            panel5.Name = "panel5";
            panel5.Size = new Size(402, 34);
            panel5.TabIndex = 12;
            // 
            // Alumnos
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(93, 104, 138);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(700, 382);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(btn_cerrar);
            Controls.Add(btn_limpiar);
            Controls.Add(label1);
            Name = "Alumnos";
            Text = "Alumnos";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btn_limpiar;
        private Button btn_cerrar;
        private TextBox tb_nombre;
        private TextBox tb_apellido;
        private DateTimePicker dtp_fechaNac;
        private ComboBox cb_pais;
        private TextBox tb_edad;
        private Button btn_calcular;
        private Panel panel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
    }
}