namespace Interfaz1
{
    partial class ConfigForm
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
            AceptarBtn = new Button();
            label1 = new Label();
            label2 = new Label();
            TCiclo = new TextBox();
            DSeguridad = new TextBox();
            CancelarBtn = new Button();
            SuspendLayout();
            // 
            // AceptarBtn
            // 
            AceptarBtn.Location = new Point(250, 30);
            AceptarBtn.Name = "AceptarBtn";
            AceptarBtn.Size = new Size(94, 29);
            AceptarBtn.TabIndex = 0;
            AceptarBtn.Text = "Aceptar";
            AceptarBtn.UseVisualStyleBackColor = true;
            AceptarBtn.Click += AceptarBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 84);
            label1.Name = "label1";
            label1.Size = new Size(116, 20);
            label1.TabIndex = 1;
            label1.Text = "Tiempo de ciclo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 9);
            label2.Name = "label2";
            label2.Size = new Size(161, 20);
            label2.TabIndex = 2;
            label2.Text = "Distancia de seguridad";
            // 
            // TCiclo
            // 
            TCiclo.Location = new Point(13, 107);
            TCiclo.Name = "TCiclo";
            TCiclo.Size = new Size(125, 27);
            TCiclo.TabIndex = 3;
            // 
            // DSeguridad
            // 
            DSeguridad.Location = new Point(12, 32);
            DSeguridad.Name = "DSeguridad";
            DSeguridad.Size = new Size(126, 27);
            DSeguridad.TabIndex = 4;
            // 
            // CancelarBtn
            // 
            CancelarBtn.Location = new Point(250, 65);
            CancelarBtn.Name = "CancelarBtn";
            CancelarBtn.Size = new Size(94, 29);
            CancelarBtn.TabIndex = 5;
            CancelarBtn.Text = "Cancelar";
            CancelarBtn.UseVisualStyleBackColor = true;
            // 
            // ConfigForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1406, 491);
            Controls.Add(CancelarBtn);
            Controls.Add(DSeguridad);
            Controls.Add(TCiclo);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(AceptarBtn);
            Name = "ConfigForm";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button AceptarBtn;
        private Label label1;
        private Label label2;
        private TextBox TCiclo;
        private TextBox DSeguridad;
        private Button CancelarBtn;
    }
}