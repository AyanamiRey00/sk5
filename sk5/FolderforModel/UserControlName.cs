using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using sk5.FolderforModel;

namespace sk5.FolderforModel
{
    public partial class UserControlName : UserControl
    {
        public UserControlName()
        {
            InitializeComponent();
        }

        public void Fill (Motorbike motorbike)
        {
            label7.Text = motorbike.ID.ToString();
            label8.Text = motorbike.Model;
            label9.Text = motorbike.Brand;
            label10.Text = motorbike.Price.ToString();
            label11.Text = motorbike.Horsepower.ToString();
            label12.Text = motorbike.Mileage.ToString();
            pictureBox1.Image = Image.FromFile($@"Pictures\{motorbike.Picture}");
        }
    }
}
