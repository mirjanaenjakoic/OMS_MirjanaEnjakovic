using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS_ERS
{
    public interface ITipoviFajl
    {
        void SacuvajTipoveUFajl(string putanja, string tip);
        void PrikaziTipove();
        void UcitajTipoveIzFajla(string putanja);
    }
}
