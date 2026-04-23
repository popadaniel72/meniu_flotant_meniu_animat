using Microsoft.VisualBasic.Devices;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace meniu_flotant
{
    public partial class Form1 : Form
    {
        // 1. Importam functia AnimateWindow din biblioteca sistemului (user32.dll)
        [DllImport("user32.dll")]
        static extern bool AnimateWindow(IntPtr hWnd, int time, int flags);

        // 2. Definim constantele care spun Windows-ului CE FEL de animatie vrem
        const int AW_SLIDE = 0x40000;        // Activeaza efectul de glisare (slide)
        const int AW_VER_POSITIVE = 0x00004;  // Directia: vertical, de sus în jos
        const int AW_HOR_POSITIVE = 0x00001; // Directia: orizontal, de la stanga la dreapta
        public Form1()
        {
            InitializeComponent();
            pentruObiectul2.Opening += animatie;
        }
        private void animatie(object sender, CancelEventArgs e)
        {
            // 3. Aplicam animatia asupra meniului contextual
            // Parametri:
            // - Handle: "Adresa" meniului în sistem
            // - 200: Durata animatiei in milisecunde (200ms este optim pentru fluiditate)
            // - AW_SLIDE | AW_VER_POSITIVE: Combinam cele doua reguli definite mai sus
            pentruObiectul2.Left = Cursor.Position.X;
            pentruObiectul2.Top = Cursor.Position.Y;
            AnimateWindow(pentruObiectul2.Handle, 200, AW_SLIDE | AW_HOR_POSITIVE);
        }
        private void info1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Apasat info1");
        }

        private void ceva1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ceva 1");
        }

        private void optiunea1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Optiunea 1");
        }

        private void obiectul2_MouseEnter(object sender, EventArgs e)
        {
               
            pentruObiectul2.Visible = true;
            pentruObiectul2.Left = Cursor.Position.X;
            pentruObiectul2.Top = Cursor.Position.Y;
        }
    }
}
