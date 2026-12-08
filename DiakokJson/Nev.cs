using System;
using System.Collections.Generic;
using System.Text;

namespace DiakokJson
{
    public class Nev
    {

        public string keresztnév { get; set; }
        public string vezetéknév { get; set; }

        public Nev(string keresztnév, string vezetéknév)
        {
            this.keresztnév = keresztnév;
            this.vezetéknév = vezetéknév;
        }

        public override string? ToString()
        {
            return vezetéknév+" "+keresztnév;
        }
    }
}
