using System;
using System.Collections.Generic;
using System.Text;

namespace proje.sts
{
    public class Irsaliye
    {
        public string IrsaliyeNo { get; set; }
        public string IslemTuru { get; set; }
        public string FirmaAdi { get; set; }
        public string UrunAdi { get; set; }
        public int Adet { get; set; }
        public double BirimFiyat { get; set; }
        public double ToplamTutar { get; set; }
        public DateTime Tarih { get; set; }
    }
}
