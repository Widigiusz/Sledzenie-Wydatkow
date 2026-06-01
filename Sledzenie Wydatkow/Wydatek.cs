using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui.Graphics;

namespace DomowyBudzet.Models
{
    public class Wydatek
    {
        public string Nazwa { get; set; }
        public decimal Kwota { get; set; }
        public string Kategoria { get; set; }

        public Color KolorKwoty
        {
            get
            {
                if (Kwota < 50)
                    return Colors.Green;

                if (Kwota > 200)
                    return Colors.Red;

                return Colors.Black;
            }
        }
    }
}
