using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sokoban
{
    public partial class FormGame : Form
    {
        public FormGame()
        {
            InitializeComponent();
            for (int i = 0; i < 10; i++)
                dataGridViewField.Rows.Add();
        }
    }
}
