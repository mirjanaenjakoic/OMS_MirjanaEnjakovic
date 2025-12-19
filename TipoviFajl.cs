using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_ERS
{
    public class TipoviFajl : ITipoviFajl
    {
        private HashSet<string> tipovi;

       public TipoviFajl()
        {
            tipovi = new HashSet<string>();
            //UcitajTipoveIzFajla("tipovi.txt");
        } 
            
        public void SacuvajTipoveUFajl(string putanja, string tip)
        {
            try
            {

                //   File.WriteAllLines(putanja, elementi.Select(e => e.Tip));
                File.AppendAllText(putanja, tip + Environment.NewLine);
                Console.WriteLine("Tipovi su sačuvani u fajl.");
                PrikaziTipove();
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Greška pri čuvanju tipova u fajl: {ex.Message}");
            }
            //  UcitajTipoveIzFajla(putanja);
        }
        public void PrikaziTipove()
        {
            Console.WriteLine("Trenutni tipovi u fajlu 'tipovi.txt':");
            foreach (var tip in tipovi)
            {
                Console.WriteLine(tip);
            }
        }

        public void UcitajTipoveIzFajla(string putanja)
        {
            try
            {
                string[] linije = File.ReadAllLines(putanja);
                foreach (string linija in linije)
                {
                    Console.WriteLine($"Učitan tip: {linija}");
                    tipovi.Add(linija);
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Fajl sa tipovima nije pronađen. ");
            }
        }


    }
}
