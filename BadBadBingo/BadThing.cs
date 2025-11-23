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
        string status;
        int chapter;
        public BadThing(string eng, string rus, string stat, string chapt)
        {
            engVer = eng;
            rusVer = rus;
            status = stat;
            chapter = Convert.ToInt16(chapt);
        }

        public string GetEng() { return engVer; }
        public string GetRus() { return rusVer; }
        public string GetStatus() { return status; }
        public int GetChapter() { return chapter; }
        public void ChangeChapter(int chapter)
        {
            this.chapter = chapter;
        }
        public void ChangeStatus()
        {
            status = "used";
        }
    }
}