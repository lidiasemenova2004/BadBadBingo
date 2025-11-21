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
        string[] ways = { "../../../RusBad.txt", "../../../EngBad.txt", "../../../Chapter.txt" };
        BingoBook book;
        public Form1()
        {
            InitializeComponent();
            book = new BingoBook(ways);
            listBox1.Items.AddRange(book.GetChaperList());
        }

        private void GenericBingo_Click(object sender, EventArgs e)
        {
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

        private void SaveNotNewBingo_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            RusBingo(book.GetRusBingo(listBox1.SelectedIndex));
            EngBingo(book.GetEngBingo(listBox1.SelectedIndex));
        }
        private void RusBingo(string[] bingo)
        {
            label1.Text = bingo[0];
            label2.Text = bingo[1];
            label3.Text = bingo[2];
            label4.Text = bingo[3];
            label5.Text = bingo[4];
            label6.Text = bingo[5];
            label7.Text = bingo[6];
            label8.Text = bingo[7];
            label9.Text = bingo[8];
            label10.Text = bingo[9];
            label11.Text = bingo[10];
            label12.Text = bingo[11];
            label13.Text = bingo[12];
            label14.Text = bingo[13];
            label15.Text = bingo[14];
            label16.Text = bingo[15];
        }
        private void EngBingo(string[] bingo)
        {
            label17.Text = bingo[0];
            label18.Text = bingo[1];
            label19.Text = bingo[2];
            label20.Text = bingo[3];
            label21.Text = bingo[4];
            label22.Text = bingo[5];
            label23.Text = bingo[6];
            label24.Text = bingo[7];
            label25.Text = bingo[8];
            label26.Text = bingo[9];
            label27.Text = bingo[10];
            label28.Text = bingo[11];
            label29.Text = bingo[12];
            label30.Text = bingo[13];
            label31.Text = bingo[14];
            label32.Text = bingo[15];
        }
    }
}
