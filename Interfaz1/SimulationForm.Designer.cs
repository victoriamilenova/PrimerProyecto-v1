namespace Interfaz1
{
    partial class SimulationForm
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
            btnAvanzar = new Button();
            btnIniciar = new Button();
            btnDetener = new Button();
            btnDatos = new Button();
            btnConflicto = new Button();
            SuspendLayout();
            // 
            // btnAvanzar
            // 
            btnAvanzar.BackColor = SystemColors.Desktop;
            btnAvanzar.Font = new Font("Segoe UI Black", 10.875F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAvanzar.ForeColor = Color.MistyRose;
            btnAvanzar.Location = new Point(603, 42);
            btnAvanzar.Margin = new Padding(2);
            btnAvanzar.Name = "btnAvanzar";
            btnAvanzar.Size = new Size(162, 89);
            btnAvanzar.TabIndex = 0;
            btnAvanzar.Text = "avanzar ciclo";
            btnAvanzar.UseVisualStyleBackColor = false;
            btnAvanzar.Click += btnAvanzar_Click;
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(623, 163);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(130, 50);
            btnIniciar.TabIndex = 1;
            btnIniciar.Text = "INICIAR";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnDetener
            // 
            btnDetener.Location = new Point(623, 236);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(130, 52);
            btnDetener.TabIndex = 2;
            btnDetener.Text = "DETENER";
            btnDetener.UseVisualStyleBackColor = true;
            btnDetener.Click += btnDetener_Click;
            // 
            // btnDatos
            // 
            btnDatos.Location = new Point(623, 294);
            btnDatos.Name = "btnDatos";
            btnDatos.Size = new Size(130, 47);
            btnDatos.TabIndex = 3;
            btnDatos.Text = "Datos";
            btnDatos.UseVisualStyleBackColor = true;
            btnDatos.Click += button1_Click;
            // 
            // btnConflicto
            // 
            btnConflicto.Location = new Point(623, 358);
            btnConflicto.Name = "btnConflicto";
            btnConflicto.Size = new Size(130, 52);
            btnConflicto.TabIndex = 0;
            btnConflicto.Text = "¿Hay Conflicto?";
            btnConflicto.Click += btnConflicto_Click;
            // 
            // SimulationForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(963, 496);
            Controls.Add(btnConflicto);
            Controls.Add(btnDatos);
            Controls.Add(btnDetener);
            Controls.Add(btnIniciar);
            Controls.Add(btnAvanzar);
            Margin = new Padding(2);
            Name = "SimulationForm";
            Text = "Form1";
            Load += SimulationForm_Load;
            MouseClick += SimulationForm_MouseClick;
            ResumeLayout(false);
        }

        #endregion

        private Button btnAvanzar;
        private Button btnIniciar;
        private Button btnDetener;
        private Button btnDatos;
        private Button btnConflicto;
    }
}