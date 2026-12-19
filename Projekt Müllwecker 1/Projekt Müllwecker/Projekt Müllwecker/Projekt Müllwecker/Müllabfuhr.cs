using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Media;
using System;
using System.Collections.Generic;
using System.IO;

namespace Projekt_Müllwecker
{
    class Müllabfuhr
    {
        private FileStream strom;       
        private StreamReader lesen;
        private StreamWriter schreiben;

        private string[] müllsorte = new string[100];
        private string[] abfuhrdatum = new string[100];
        

        private int i;
        int letzteZeile;

        public void laden()
        {
            string zeile;
            //int pos;

            //Textdatei einlesen:
            strom = new FileStream("Müllabfuhr.txt", FileMode.Open, FileAccess.Read);
            lesen = new StreamReader(strom);

            i = -1;
            while (lesen.Peek() != -1)
            {

                i += 1;
                zeile = lesen.ReadLine();
                String[] stücke = zeile.Split(',');
                müllsorte[i] = stücke[0];
                abfuhrdatum[i] = stücke[1];

                String[] stücke = zeile.Split(',') + ";" +String[] stücke = zeile.Split(','); ;

            }
            letzteZeile = i;
            lesen.Close();
            strom.Close();
        }

        public string anzeigen(Label lbl)
        {
            DateTime morgen;
            DateTime stichtag;
            morgen = DateTime.Now.AddDays(1).Date;
            stichtag = Convert.ToDateTime(abfuhrdatum[i]);
            TimeSpan differenz;
            int tagesZahl;

            differenz = morgen - stichtag;

            tagesZahl = differenz.Days;

            for (int j = 0; j <= 2; j++)
            { 
                if (tagesZahl == 0)
                {
                    if (müllsorte[i] == "Altpapier")
                    {
                        lbl.ForeColor = Color.Blue;
                    }

                    if (müllsorte[i] == "Biomüll")
                    {
                        lbl.ForeColor = Color.Brown;
                    }

                    if (müllsorte[i] == "Gelbe Tonne")
                    {
                        lbl.ForeColor = Color.Yellow;
                        lbl.BackColor = Color.Gray;
                    }

                    if (müllsorte[i] == "Restmüll")
                    {
                        lbl.ForeColor = Color.Gray;
                    }

                    if (müllsorte[i] == "Sondermüll")
                    {
                        lbl.ForeColor = Color.Red;
                    }

                    //return "" + müllsorte[i] + " am " + abfuhrdatum[i];
                    lbl.Text = "" + müllsorte[i] + " am " + abfuhrdatum[i];

                    //müllsorte1 = müllsorte[i];
                    return müllsorte[i];
                }
            }
            return "";
        }

        public string anzeigentonnen(Label lbl, String muelltonne1)
        {
            if (muelltonne1 is null) 
            {
                muelltonne1 = "";
            }

            DateTime morgen;
            DateTime stichtag;
            morgen = DateTime.Now.AddDays(1).Date;
            stichtag = Convert.ToDateTime(abfuhrdatum[i]);
            TimeSpan differenz;
            int tagesZahl;

            differenz = morgen - stichtag;

            tagesZahl = differenz.Days;

            for (int j = 0; j <= 2; j++)
            {
                if (tagesZahl == 0)
                {
                    if (müllsorte[i] != muelltonne1 && müllsorte[i] == "Altpapier")
                    {
                        lbl.ForeColor = Color.Blue;
                    }

                    if (müllsorte[i] == "Biomüll")
                    {
                        lbl.ForeColor = Color.Brown;
                    }

                    if (müllsorte[i] != muelltonne1 && müllsorte[i] == "Gelbe Tonne")
                    {
                        lbl.ForeColor = Color.Yellow;
                        lbl.BackColor = Color.Gray;

                    }

                    if (müllsorte[i] == "Restmüll")
                    {
                        lbl.ForeColor = Color.Gray;
                    }

                    if (müllsorte[i] == "Sondermüll")
                    {
                        lbl.ForeColor = Color.Red;
                    }

                    //return "" + müllsorte[i] + " am " + abfuhrdatum[i];
                    lbl.Text = "" + müllsorte[i] + " am " + abfuhrdatum[i];
                }
            }
            return "";
        }

        public string löschen()
        {
            DateTime heute;
            DateTime morgen;
            heute = DateTime.Today;
            morgen = DateTime.Now.AddDays(1).Date;
            TimeSpan differenz;
            int tagesZahl;

            differenz = morgen - heute;

            tagesZahl = differenz.Days;

            if (tagesZahl < 0)
            {
                string zeile;

                strom = new FileStream("Müllabfuhr.txt", FileMode.Create, FileAccess.Write);
                schreiben = new StreamWriter(strom);

                for (i = 0; i <= letzteZeile; i++)
                {
                    zeile = "" + "," + "";
                    schreiben.WriteLine(zeile);
                }
                schreiben.Close();
            }
            return "";
        }

        public void bestätigen(string mülls, string abfuhrdat)
        {
            //Hier werden stets alle Daten komplett zurück gespeichert (von den Arrays in die Textdateien):
            letzteZeile += 1;
            müllsorte[letzteZeile] = mülls;
            abfuhrdatum[letzteZeile] = abfuhrdat;
        }

        public void speichern()
        {
            string zeile;

            strom = new FileStream("Müllabfuhr.txt", FileMode.Create, FileAccess.Write);
            schreiben = new StreamWriter(strom);

            for (i = 0; i <= letzteZeile; i++)
            {
                zeile = müllsorte[i] + "," + abfuhrdatum[i];
                schreiben.WriteLine(zeile);
            }
            schreiben.Close();
        }
    }
}
