namespace formulario
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            button1 = new Button();
            tb_num2 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            rb_suma = new RadioButton();
            rb_resta = new RadioButton();
            rb_multi = new RadioButton();
            rb_division = new RadioButton();
            label4 = new Label();
            btn_calcular = new Button();
            lb_resultado = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel1 = new Panel();
            label1 = new Label();
            tb_num1 = new TextBox();
            panel2 = new Panel();
            panel3 = new Panel();
            panel5 = new Panel();
            label5 = new Label();
            flowLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(244, 204, 233);
            button1.Location = new Point(610, 354);
            button1.Name = "button1";
            button1.Size = new Size(82, 25);
            button1.TabIndex = 0;
            button1.Text = "Cerrar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // tb_num2
            // 
            tb_num2.Location = new Point(145, 6);
            tb_num2.Name = "tb_num2";
            tb_num2.Size = new Size(110, 25);
            tb_num2.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(86, 2, 31);
            label2.Location = new Point(3, 9);
            label2.Name = "label2";
            label2.Size = new Size(134, 18);
            label2.TabIndex = 2;
            label2.Text = "Segundo numero:";
            label2.Click += label1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(86, 2, 31);
            label3.Location = new Point(3, 8);
            label3.Name = "label3";
            label3.Size = new Size(86, 18);
            label3.TabIndex = 2;
            label3.Text = "Operación:";
            label3.Click += label1_Click;
            // 
            // rb_suma
            // 
            rb_suma.AutoSize = true;
            rb_suma.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rb_suma.ForeColor = Color.FromArgb(86, 2, 31);
            rb_suma.Location = new Point(145, 8);
            rb_suma.Name = "rb_suma";
            rb_suma.Size = new Size(67, 20);
            rb_suma.TabIndex = 3;
            rb_suma.TabStop = true;
            rb_suma.Text = "Sumar";
            rb_suma.UseVisualStyleBackColor = true;
            // 
            // rb_resta
            // 
            rb_resta.AutoSize = true;
            rb_resta.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rb_resta.ForeColor = Color.FromArgb(86, 2, 31);
            rb_resta.Location = new Point(145, 26);
            rb_resta.Name = "rb_resta";
            rb_resta.Size = new Size(65, 20);
            rb_resta.TabIndex = 3;
            rb_resta.TabStop = true;
            rb_resta.Text = "Restar";
            rb_resta.UseVisualStyleBackColor = true;
            // 
            // rb_multi
            // 
            rb_multi.AutoSize = true;
            rb_multi.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rb_multi.ForeColor = Color.FromArgb(86, 2, 31);
            rb_multi.Location = new Point(145, 44);
            rb_multi.Name = "rb_multi";
            rb_multi.Size = new Size(92, 20);
            rb_multi.TabIndex = 3;
            rb_multi.TabStop = true;
            rb_multi.Text = "Multiplicar";
            rb_multi.UseVisualStyleBackColor = true;
            // 
            // rb_division
            // 
            rb_division.AutoSize = true;
            rb_division.Font = new Font("Arial", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rb_division.ForeColor = Color.FromArgb(86, 2, 31);
            rb_division.Location = new Point(145, 62);
            rb_division.Name = "rb_division";
            rb_division.Size = new Size(66, 20);
            rb_division.TabIndex = 3;
            rb_division.TabStop = true;
            rb_division.Text = "Dividir";
            rb_division.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(86, 2, 31);
            label4.Location = new Point(3, 9);
            label4.Name = "label4";
            label4.Size = new Size(84, 18);
            label4.TabIndex = 2;
            label4.Text = "Resultado:";
            label4.Click += label1_Click;
            // 
            // btn_calcular
            // 
            btn_calcular.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btn_calcular.BackColor = Color.FromArgb(244, 204, 233);
            btn_calcular.Location = new Point(291, 297);
            btn_calcular.Name = "btn_calcular";
            btn_calcular.Size = new Size(82, 25);
            btn_calcular.TabIndex = 5;
            btn_calcular.Text = "Calcular";
            btn_calcular.UseVisualStyleBackColor = false;
            btn_calcular.Click += btn_calcular_Click;
            // 
            // lb_resultado
            // 
            lb_resultado.AutoSize = true;
            lb_resultado.Font = new Font("Franklin Gothic Medium", 10.2F);
            lb_resultado.ForeColor = Color.FromArgb(255, 242, 239);
            lb_resultado.Location = new Point(178, 9);
            lb_resultado.Name = "lb_resultado";
            lb_resultado.Size = new Size(0, 18);
            lb_resultado.TabIndex = 8;
            lb_resultado.Click += label5_Click_1;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.BackColor = Color.FromArgb(244, 204, 233);
            flowLayoutPanel1.Controls.Add(panel1);
            flowLayoutPanel1.Controls.Add(panel2);
            flowLayoutPanel1.Controls.Add(panel3);
            flowLayoutPanel1.Controls.Add(panel5);
            flowLayoutPanel1.Location = new Point(143, 72);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(432, 219);
            flowLayoutPanel1.TabIndex = 12;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(tb_num1);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(402, 34);
            panel1.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(86, 2, 31);
            label1.Location = new Point(3, 9);
            label1.Name = "label1";
            label1.Size = new Size(117, 18);
            label1.TabIndex = 2;
            label1.Text = "Primer numero:";
            label1.Click += label1_Click;
            // 
            // tb_num1
            // 
            tb_num1.Location = new Point(145, 7);
            tb_num1.Name = "tb_num1";
            tb_num1.Size = new Size(110, 25);
            tb_num1.TabIndex = 1;
            tb_num1.TextChanged += tb_num1_TextChanged;
            // 
            // panel2
            // 
            panel2.Controls.Add(label2);
            panel2.Controls.Add(tb_num2);
            panel2.Location = new Point(3, 43);
            panel2.Name = "panel2";
            panel2.Size = new Size(402, 34);
            panel2.TabIndex = 12;
            // 
            // panel3
            // 
            panel3.Controls.Add(label3);
            panel3.Controls.Add(rb_suma);
            panel3.Controls.Add(rb_resta);
            panel3.Controls.Add(rb_division);
            panel3.Controls.Add(rb_multi);
            panel3.Location = new Point(3, 83);
            panel3.Name = "panel3";
            panel3.Size = new Size(402, 87);
            panel3.TabIndex = 12;
            // 
            // panel5
            // 
            panel5.Controls.Add(label4);
            panel5.Controls.Add(lb_resultado);
            panel5.Location = new Point(3, 176);
            panel5.Name = "panel5";
            panel5.Size = new Size(402, 34);
            panel5.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.FromArgb(244, 204, 233);
            label5.Font = new Font("Rockwell", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(125, 28, 74);
            label5.Location = new Point(269, 25);
            label5.Name = "label5";
            label5.Size = new Size(150, 21);
            label5.TabIndex = 13;
            label5.Text = "CALCULADORA";
            label5.Click += label5_Click_2;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(86, 2, 31);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(704, 391);
            Controls.Add(label5);
            Controls.Add(btn_calcular);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(button1);
            Name = "Form2";
            Text = "Calculadora";
            Load += Form2_Load;
            flowLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox tb_num2;
        private Label label2;
        private Label label3;
        private RadioButton rb_suma;
        private RadioButton rb_resta;
        private RadioButton rb_multi;
        private RadioButton rb_division;
        private Label label4;
        private Button btn_calcular;
        private Label lb_resultado;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel2;
        private Panel panel3;
        private Panel panel5;
        private Panel panel1;
        private Label label1;
        private TextBox tb_num1;
        private Label label5;
    }
}