using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sinema_BiletSistemi
{
    internal class SiparisManager
    {
        public static string FilmAdi { get; set; }
        public static string Seans { get; set; }
        public static string BiletTuru { get; set; }
        
        public static decimal BiletFiyati { get; set; }
        public static string MusteriAdSoyad { get; set; }

        
        public static List<string> SecilenKoltuklar { get; set; } = new List<string>();

        public static decimal GenelToplam { get; set; }
    }
}
