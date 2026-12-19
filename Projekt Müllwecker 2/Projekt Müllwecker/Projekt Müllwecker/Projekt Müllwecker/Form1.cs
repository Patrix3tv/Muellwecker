using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;

namespace Projekt_Müllwecker
{
    public partial class Form1 : Form
    {
        Müllabfuhr Müllwecker = new Müllabfuhr();
        SoundPlayer Player = new SoundPlayer(@"F:\Projekt Müllwecker\Projekt Müllwecker\positive-notification.wav");

        public Form1()
        {
            InitializeComponent();
        }

        private void btnBeednden_Click(object sender, EventArgs e)
        {
            Müllwecker.speichern();
            this.Close();
        }

        private void btnBestätigen_Click(object sender, EventArgs e)
        {
            string klickdatum = monthCalendar1.SelectionRange.Start.ToString("dd.MM.yyyy");
            Müllwecker.bestätigen(klickdatum, txtMüll.Text);
            Müllwecker.speichern();
        }

        private void txtMüll_TextChanged(object sender, EventArgs e)
        {

        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            
        }

        private void btnanzeige_Click(object sender, EventArgs e)
        {
            Müllwecker.löschen();
            Müllwecker.laden();

            //lblAbfuhrtermin.Text = Müllwecker.anzeigen(lblAbfuhrtermin);
            //lblTonne2.Text = Müllwecker.anzeigentonnen(lblTonne2);


            String muellsorte1;
            muellsorte1 = Müllwecker.anzeigen(lblAbfuhrtermin);
            Müllwecker.anzeigentonnen(lblTonne2, muellsorte1);

            //Player.Play();
        }

        private void btnaltpapier_Click(object sender, EventArgs e)
        {
            txtMüll.Text = "Altpapier";
        }

        private void btnbiomuell_Click(object sender, EventArgs e)
        {
            txtMüll.Text = "Biomüll";
        }

        private void btngelbetonne_Click(object sender, EventArgs e)
        {
            txtMüll.Text = "Gelbe Tonne";
        }

        private void btnrestmuell_Click(object sender, EventArgs e)
        {
            txtMüll.Text = "Restmüll";
        }

        private void btnsondermuell_Click(object sender, EventArgs e)
        {
            txtMüll.Text = "Sondermüll";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Müllwecker.laden();
        }
    }
}
