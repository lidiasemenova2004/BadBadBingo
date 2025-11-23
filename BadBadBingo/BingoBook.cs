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
        BadThing[] bingo;

        public BingoBook(string[] ways)
        {
            things = new List<BadThing>();
            FormedList(ways);
            bingo = new BadThing[16];
        }
        private void FormedList(string[] ways)
        { 
            string[] engs = File.ReadAllLines(ways[0]);
            string[] russ = File.ReadAllLines(ways[1]);
            string[] stats = File.ReadAllLines(ways[2]);
            string[] chapts = File.ReadAllLines(ways[3]);
            for(int i = 0; i<engs.Length;i++)
            {
                things.Add(new BadThing(engs[i], russ[i], stats[i], chapts[i]));
            }
        }
        public void GetBingoCount()
        {
            Array.Clear(bingo, 0, 16);
            Random random = new Random();
            int i = 0;
            int num;
            while (i < FreeCount())
            {
                num = random.Next(things.Count);
                if ((things[num].GetChapter() == 0) & (!bingo.Contains(things[num])))
                {
                    bingo[i] = things[num];
                    i++;
                }
            }

        }
        private int FreeCount() 
        {
            int maxZero = GetFreeThings();
            return Math.Min(16, maxZero);
        }
        private int GetFreeThings()
        {
            int count = 0;
            foreach (BadThing thing in things) 
            {
                if (thing.GetChapter() == 0)
                    count++;
            }
            return count;
        }

        public List<string> GetEngBingo()
        {
            List<string> eng = new List<string>();
            for (int i = 0; i < FreeCount(); i++)
                eng.Add(bingo[i].GetEng());
            return eng;
        }
        public List<string> GetEngBingo(int chapt)
        {
            List<string> eng = new List<string>();
            foreach (BadThing thing in things)
            {
                if (thing.GetChapter() == chapt)
                    eng.Add(thing.GetEng());
            }
            return eng;
        }
        public List<string> GetRusBingo()
        {
            List<string> rus = new List<string>();
            for (int i = 0; i < FreeCount(); i++)
                rus.Add(bingo[i].GetRus());
            return rus;
        }
        public List<string> GetRusBingo(int chapt)
        {
            List<string> rus = new List<string>();
            foreach (BadThing thing in things)
            {
                if (thing.GetChapter() == chapt)
                    rus.Add(thing.GetRus());
            }
            return rus;
        }
        public void SaveBingo(int chapter)
        {
            int num = FreeCount();
            for (int i = 0; i < num; i++)
            {
                for (int j = 0; j < things.Count; j++)
                {
                    if ((things[j].GetEng() == bingo[i].GetEng()) & (things[j].GetChapter() == 0))
                    {
                        things[j].ChangeChapter(chapter);
                        break;
                    }
                }
            }
        }
        public string[] GetChaperList()
        {
            List<string> chapt = new List<string>();
            for(int i = 0; i<things.Count;i++)
            {
                if (things[i].GetChapter()!=0)
                    chapt.Add("Chapter "+things[i].GetChapter());
            }
            HashSet<string> list = new HashSet<string>(chapt);
            chapt = list.ToList();
            chapt.Sort();
            return chapt.ToArray();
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
        public void UsePromt(string promt)
        {
            foreach(BadThing thing in things)
            {
                if (((thing.GetRus() == promt) || (thing.GetEng() == promt)) 
                    & (thing.GetStatus() == "wait"))
                {
                    thing.ChangeStatus();
                    break;
                }
            }
        }
        public void RecordFile()
        {

        }
    }
}
