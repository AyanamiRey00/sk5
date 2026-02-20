using sk5.FolderforModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace sk5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public static Model1 DB = new Model1();
        List<Motorbike> Motorbike = DB.Motorbike.ToList();
        int AccNumber = 0;

        private void Loading()
        {
            userControlName1.Fill(Motorbike[AccNumber]);
            userControlName2.Fill(Motorbike[AccNumber + 1]);
        }

        private void Loading(bool Incr)
        {
            if (Incr == true && Motorbike.Count > AccNumber + 2)
                AccNumber++;
            else if (Incr == false && 0 <= AccNumber - 1)
                AccNumber--;
            else
                return;
            Loading();
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            Loading();
        }

        private void left_Click(object sender, EventArgs e)
        {
            Loading(false);
        }

        private void Right_Click(object sender, EventArgs e)
        {
            Loading(true);
        }
        private void userControlName1_Load (object sender, EventArgs e)
        {
           
        }
        private void userControlName2_Load(object sender, EventArgs e)
        {

        }
    }
}
