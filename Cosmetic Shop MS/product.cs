using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cosmetic_Shop_MS
{
    public partial class product : Form
    {
        public product()
        {
            InitializeComponent();

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.ReadOnly = true;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.Rows.Add("PRD-001", "lipstick", "Maybelline", "Lips", 299, 20);
            dataGridView1.Rows.Add("PRD-002", "Foundation", "L'Oreal", "Face", 550, 15);
            dataGridView1.Rows.Add("PRd-003", "Powder", "MAC", "Face", 480, 12);
            dataGridView1.Rows.Add("PRD-004", "Mascara", "Maybelline", "Eyes", 320, 25);
            dataGridView1.Rows.Add("PRD-005", "Blush", "NARS", "Cheeks", 450, 18);
            dataGridView1.Rows.Add("PRD-006", "Concealer", "Fenty", "Face", 500, 10);

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {

        }
                
    }
}
