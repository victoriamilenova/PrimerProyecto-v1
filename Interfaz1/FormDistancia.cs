using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Interfaz1
{
    public partial class FormDistancia : Form
    {
        public FormDistancia(double distancia)
        {
            InitializeComponent();

            Label lbl = new Label();
            lbl.Text = "Distancia entre vuelos: " + distancia.ToString("F2");
            lbl.AutoSize = true;
            lbl.Location = new System.Drawing.Point(20, 20);

            this.Controls.Add(lbl);
        }
    }
}