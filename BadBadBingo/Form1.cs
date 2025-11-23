using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BadBadBingo
{
    public partial class Form1 : Form
    {
        string[] ways = { "../../../EngBad.txt", "../../../RusBad.txt",
                            "../../../Status.txt", "../../../Chapter.txt" };
        BingoBook book;
        List<Label> bingoLabel;
        public Form1()
        {
            InitializeComponent();
            book = new BingoBook(ways);
            listBox1.Items.AddRange(book.GetChaperList());
            bingoLabel = new List<Label>()
            {
                label1 , label2 , label3 , label4 ,
                label5 , label6 , label7 , label8 ,
                label9 , label10 , label11 , label12 ,
                label13 , label14 , label15 , label16 ,

                label17 , label18 , label19 , label20 ,
                label21 , label22 , label23 , label24 ,
                label25 , label26 , label27 , label28 ,
                label29 , label30 , label31 , label32 
            };
            
        }

        private void GenericBingo_Click(object sender, EventArgs e)
        {
            ClearBingo();
            book.GetBingoCount();
            RusBingo(book.GetRusBingo());
            EngBingo(book.GetEngBingo());
        }

        private void SaveNewBingo_Click(object sender, EventArgs e)
        {
            int[] chapts = book.GetChaperNumList();
            int mx = chapts.Max();
            book.SaveBingo(mx+1);
            listBox1.Items.Clear();
            listBox1.Items.AddRange(book.GetChaperList());
        }

        private void EndFic_Click(object sender, EventArgs e)
        {
            Label clickedLabel = (Label)sender;
            clickedLabel.BackColor = Color.LightSteelBlue;
            book.UsePromt(clickedLabel.Text);
        }

        private void SaveNotNewBingo_Click(object sender, EventArgs e)
        {
            // кнопка для сохранения изменения статуса готовности подсказок в бинго
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearBingo();
            //нужно добавить обработку отображения готовности подсказки
            //возможно сделать отдельный статус для русской версии и английской,
            //чтобы было понятно, что необходимо доделать
            RusBingo(book.GetRusBingo(listBox1.SelectedIndex+1));
            EngBingo(book.GetEngBingo(listBox1.SelectedIndex+1));
        }
        private void RusBingo(List<string> bingo)
        {
            for (int i = 0; i < bingo.Count; i++)
            {
                bingoLabel[i].Text = bingo[i];
            }
        }
        private void EngBingo(List<string> bingo)
        {
            for (int i = 0; i < bingo.Count; i++)
            {
                bingoLabel[i+16].Text = bingo[i];
            }
        }
        private void ClearBingo()
        {
            foreach (Label label in bingoLabel)
            {
                label.Text = "";
                label.BackColor = Color.LightBlue;
            }
        }
    }
}
