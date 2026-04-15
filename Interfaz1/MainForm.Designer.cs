namespace Interfaz1
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            dATOSToolStripMenuItem = new ToolStripMenuItem();
            introducirToolStripMenuItem = new ToolStripMenuItem();
            introducirConfiguraciónToolStripMenuItem = new ToolStripMenuItem();
            iniciarSimulaciónToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { dATOSToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1439, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // dATOSToolStripMenuItem
            // 
            dATOSToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { introducirToolStripMenuItem, introducirConfiguraciónToolStripMenuItem, iniciarSimulaciónToolStripMenuItem });
            dATOSToolStripMenuItem.Name = "dATOSToolStripMenuItem";
            dATOSToolStripMenuItem.Size = new Size(69, 24);
            dATOSToolStripMenuItem.Text = "DATOS";
            // 
            // introducirToolStripMenuItem
            // 
            introducirToolStripMenuItem.Name = "introducirToolStripMenuItem";
            introducirToolStripMenuItem.Size = new Size(264, 26);
            introducirToolStripMenuItem.Text = "Introducir planes de vuelo";
            introducirToolStripMenuItem.Click += introducirToolStripMenuItem_Click;
            // 
            // introducirConfiguraciónToolStripMenuItem
            // 
            introducirConfiguraciónToolStripMenuItem.Name = "introducirConfiguraciónToolStripMenuItem";
            introducirConfiguraciónToolStripMenuItem.Size = new Size(264, 26);
            introducirConfiguraciónToolStripMenuItem.Text = "Introducir configuración";
            introducirConfiguraciónToolStripMenuItem.Click += introducirConfiguraciónToolStripMenuItem_Click_1;
            // 
            // iniciarSimulaciónToolStripMenuItem
            // 
            iniciarSimulaciónToolStripMenuItem.Name = "iniciarSimulaciónToolStripMenuItem";
            iniciarSimulaciónToolStripMenuItem.Size = new Size(264, 26);
            iniciarSimulaciónToolStripMenuItem.Text = "Iniciar Simulación";
            iniciarSimulaciónToolStripMenuItem.Click += iniciarSimulaciónToolStripMenuItem_Click_1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1439, 650);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "Form1";
            Load += MainForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem dATOSToolStripMenuItem;
        private ToolStripMenuItem introducirToolStripMenuItem;
        private ToolStripMenuItem introducirConfiguraciónToolStripMenuItem;
        private ToolStripMenuItem iniciarSimulaciónToolStripMenuItem;
    }
}
