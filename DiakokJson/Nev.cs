using System;
using System.Collections.Generic;
using System.Text;

namespace DiakokJson
{
    public class Nev
    {

        public string keresztnév { get; set; }
        public string vezeteknév { get; set; }

        public Nev(string keresztnév, string vezeteknév)
        {
            this.keresztnév = keresztnév;
            this.vezeteknév = vezeteknév;
        }

        public override string? ToString()
        {
            return vezeteknév+" "+keresztnév;
        }
    }
}
