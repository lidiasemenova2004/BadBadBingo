using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BadBadBingo
{
    internal class BingoBook
    {
        List<BadThing> things;
        int[] bingoCount;

        public BingoBook(string[] ways)
        {
            things = new List<BadThing>();
            FormedList(ways);
            bingoCount = new int[16];
        }
        private void FormedList(string[] ways)
        { 
            string[] engs = File.ReadAllLines(ways[0]);
            string[] russ = File.ReadAllLines(ways[1]);
            string[] chapts = File.ReadAllLines(ways[2]);
            for(int i = 0; i<engs.Length;i++)
            {
                things.Add(new BadThing(engs[i], russ[i], chapts[i]));
            }
        }
        public void GetBingoCount()
        {
            Random random = new Random();
            int i = 0;
            int num;
            while (i < 16)
            {
                num = random.Next(things.Count);
                if (things[num].GetChapter() == 0)
                {
                    bingoCount[i] = num;
                    i++;
                }
            }
        }
        public string[] GetEngBingo()
        {
            string[] eng = new string[16];
            int num = 0;
            foreach(int i in bingoCount)
            {
                eng[num] = things[i].GetEng();
                num++;
            }
            return eng;
        }
        public string[] GetEngBingo(int chapt)
        {
            string[] eng = new string[16];
            int num = 0;
            foreach (BadThing thing in things)
            {
                if (thing.GetChapter() == chapt)
                {
                    eng[num] = thing.GetEng();
                    num++;
                }
            }
            return eng;
        }
        public string[] GetRusBingo()
        {
            string[] rus = new string[16];
            int num = 0;
            foreach (int i in bingoCount)
            {
                rus[num] = things[i].GetRus();
                num++;
            }
            return rus;
        }
        public string[] GetRusBingo(int chapt)
        {
            string[] rus = new string[16];
            int num = 0;
            foreach (BadThing thing in things)
            {
                if (thing.GetChapter() == chapt)
                {
                    rus[num] = thing.GetRus();
                    num++;
                }
            }
            return rus;
        }
        public void SaveBingo(int chapter)
        {
            foreach (int i in bingoCount)
            {
                things[i].ChangeChapter(chapter);
            }
        }
        public void RecordFile() { }
        public string[] GetChaperList()
        {
            string[] chapt = new string[things.Count];
            for(int i = 0; i<things.Count;i++)
            {
                chapt[i] = "Chapter "+things[i].GetChapter();
            }
            HashSet<string> list = new HashSet<string>(chapt);
            List<string> term = list.ToList();
            term.Sort();
            return term.ToArray();
        }
        public int[] GetChaperNumList()
        {
            int[] chapt = new int[things.Count];
            for (int i = 0; i < things.Count; i++)
            {
                chapt[i] = things[i].GetChapter();
            }
            HashSet<int> list = new HashSet<int>(chapt);
            List<int> term = list.ToList();
            term.Sort();
            return list.ToArray();
        }
    }
}
