using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BadBadBingo
{
    internal class BadThing
    {
        string engVer;
        string rusVer;
        int chapter;
        public BadThing(string eng, string rus, string chapt)
        {
            engVer = eng;
            rusVer = rus;
            chapter = Convert.ToInt16(chapt);
        }

        public string GetEng() { return engVer; }
        public string GetRus() { return rusVer; }
        public int GetChapter() { return chapter; }
        public void ChangeChapter(int chapter)
        {
            this.chapter = chapter;
        }
    }
}
