namespace Interfaz1
{
    partial class FlightDataForm : Form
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
            Id1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            Cpx1 = new TextBox();
            label3 = new Label();
            Cpy1 = new TextBox();
            label4 = new Label();
            Fpx1 = new TextBox();
            Fpy1 = new TextBox();
            label5 = new Label();
            label6 = new Label();
            Velocity1 = new TextBox();
            Velocity2 = new TextBox();
            label7 = new Label();
            label8 = new Label();
            Fpy2 = new TextBox();
            Fpx2 = new TextBox();
            label9 = new Label();
            Cpy2 = new TextBox();
            label10 = new Label();
            Cpx2 = new TextBox();
            label11 = new Label();
            label12 = new Label();
            Id2 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // Id1
            // 
            Id1.Location = new Point(12, 32);
            Id1.Name = "Id1";
            Id1.Size = new Size(125, 27);
            Id1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 1;
            label1.Text = "Id Vuelo 1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(170, 9);
            label2.Name = "label2";
            label2.Size = new Size(89, 20);
            label2.TabIndex = 2;
            label2.Text = "CPX Vuelo 1";
            // 
            // Cpx1
            // 
            Cpx1.Location = new Point(170, 32);
            Cpx1.Name = "Cpx1";
            Cpx1.Size = new Size(125, 27);
            Cpx1.TabIndex = 3;
            Cpx1.TextChanged += Cpx1_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(170, 72);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 4;
            label3.Text = "CPY Vuelo 1";
            // 
            // Cpy1
            // 
            Cpy1.Location = new Point(170, 95);
            Cpy1.Name = "Cpy1";
            Cpy1.Size = new Size(125, 27);
            Cpy1.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(332, 9);
            label4.Name = "label4";
            label4.Size = new Size(87, 20);
            label4.TabIndex = 6;
            label4.Text = "FPX Vuelo 1";
            // 
            // Fpx1
            // 
            Fpx1.Location = new Point(332, 32);
            Fpx1.Name = "Fpx1";
            Fpx1.Size = new Size(125, 27);
            Fpx1.TabIndex = 7;
            // 
            // Fpy1
            // 
            Fpy1.Location = new Point(332, 95);
            Fpy1.Name = "Fpy1";
            Fpy1.Size = new Size(125, 27);
            Fpy1.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(332, 72);
            label5.Name = "label5";
            label5.Size = new Size(86, 20);
            label5.TabIndex = 9;
            label5.Text = "FPY Vuelo 1";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(490, 9);
            label6.Name = "label6";
            label6.Size = new Size(129, 20);
            label6.TabIndex = 10;
            label6.Text = "Velocidad Vuelo 1";
            // 
            // Velocity1
            // 
            Velocity1.Location = new Point(490, 32);
            Velocity1.Name = "Velocity1";
            Velocity1.Size = new Size(125, 27);
            Velocity1.TabIndex = 11;
            // 
            // Velocity2
            // 
            Velocity2.Location = new Point(490, 187);
            Velocity2.Name = "Velocity2";
            Velocity2.Size = new Size(125, 27);
            Velocity2.TabIndex = 23;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(490, 164);
            label7.Name = "label7";
            label7.Size = new Size(129, 20);
            label7.TabIndex = 22;
            label7.Text = "Velocidad Vuelo 2";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(332, 227);
            label8.Name = "label8";
            label8.Size = new Size(86, 20);
            label8.TabIndex = 21;
            label8.Text = "FPY Vuelo 2";
            // 
            // Fpy2
            // 
            Fpy2.Location = new Point(332, 250);
            Fpy2.Name = "Fpy2";
            Fpy2.Size = new Size(125, 27);
            Fpy2.TabIndex = 20;
            // 
            // Fpx2
            // 
            Fpx2.Location = new Point(332, 187);
            Fpx2.Name = "Fpx2";
            Fpx2.Size = new Size(125, 27);
            Fpx2.TabIndex = 19;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(332, 164);
            label9.Name = "label9";
            label9.Size = new Size(87, 20);
            label9.TabIndex = 18;
            label9.Text = "FPX Vuelo 2";
            // 
            // Cpy2
            // 
            Cpy2.Location = new Point(170, 250);
            Cpy2.Name = "Cpy2";
            Cpy2.Size = new Size(125, 27);
            Cpy2.TabIndex = 17;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(170, 227);
            label10.Name = "label10";
            label10.Size = new Size(88, 20);
            label10.TabIndex = 16;
            label10.Text = "CPY Vuelo 2";
            // 
            // Cpx2
            // 
            Cpx2.Location = new Point(170, 187);
            Cpx2.Name = "Cpx2";
            Cpx2.Size = new Size(125, 27);
            Cpx2.TabIndex = 15;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(170, 164);
            label11.Name = "label11";
            label11.Size = new Size(89, 20);
            label11.TabIndex = 14;
            label11.Text = "CPX Vuelo 2";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(12, 164);
            label12.Name = "label12";
            label12.Size = new Size(76, 20);
            label12.TabIndex = 13;
            label12.Text = "Id Vuelo 2";
            // 
            // Id2
            // 
            Id2.Location = new Point(12, 187);
            Id2.Name = "Id2";
            Id2.Size = new Size(125, 27);
            Id2.TabIndex = 12;
            // 
            // button1
            // 
            button1.Location = new Point(729, 33);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 24;
            button1.Text = "Aceptar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(729, 68);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 25;
            button2.Text = "Cancelar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // FlightDataForm
            // 
            AccessibleName = "Aceptar";
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1397, 489);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(Velocity2);
            Controls.Add(label7);
            Controls.Add(label8);
            Controls.Add(Fpy2);
            Controls.Add(Fpx2);
            Controls.Add(label9);
            Controls.Add(Cpy2);
            Controls.Add(label10);
            Controls.Add(Cpx2);
            Controls.Add(label11);
            Controls.Add(label12);
            Controls.Add(Id2);
            Controls.Add(Velocity1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(Fpy1);
            Controls.Add(Fpx1);
            Controls.Add(label4);
            Controls.Add(Cpy1);
            Controls.Add(label3);
            Controls.Add(Cpx1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Id1);
            Name = "FlightDataForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Id1;
        private Label label1;
        private Label label2;
        private TextBox Cpx1;
        private Label label3;
        private TextBox Cpy1;
        private Label label4;
        private TextBox Fpx1;
        private TextBox Fpy1;
        private Label label5;
        private Label label6;
        private TextBox Velocity1;
        private TextBox Velocity2;
        private Label label7;
        private Label label8;
        private TextBox Fpy2;
        private TextBox Fpx2;
        private Label label9;
        private TextBox Cpy2;
        private Label label10;
        private TextBox Cpx2;
        private Label label11;
        private Label label12;
        private TextBox Id2;
        private Button button1;
        private Button button2;
    }
}