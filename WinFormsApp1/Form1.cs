using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        int score = 0;
        int speed = 10;
        Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void yeni_Click(object sender, EventArgs e)
        {
            score = 0;
            label2.Text = score.ToString();
            dog.Location = new Point(200, 200);
            ResetBone();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left) dog.Left -= speed;
            else if (e.KeyCode == Keys.Right) dog.Left += speed;
            else if (e.KeyCode == Keys.Up) dog.Top -= speed;
            else if (e.KeyCode == Keys.Down) dog.Top += speed;

            if (dog.Bounds.IntersectsWith(bone.Bounds))
            {
                score += 5;
                label2.Text = score.ToString();
                ResetBone();
            }

            if (dog.Bounds.IntersectsWith(panelTop.Bounds) ||
                dog.Bounds.IntersectsWith(panelBottom.Bounds) ||
                dog.Bounds.IntersectsWith(panelLeft.Bounds) ||
                dog.Bounds.IntersectsWith(panelRight.Bounds))
            {
                GameOver();
            }
        }

        void ResetBone()
        {
            int x = random.Next(panelLeft.Right, panelRight.Left - bone.Width);
            int y = random.Next(panelTop.Bottom, panelBottom.Top - bone.Height);
            bone.Location = new Point(x, y);
        }

        void GameOver()
        {
            MessageBox.Show($"Siz uduzdunuz! Score: {score}", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            score = 0;
            label2.Text = score.ToString();
            dog.Location = new Point(200, 200);
            ResetBone();
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Left || keyData == Keys.Right ||
                keyData == Keys.Up || keyData == Keys.Down)
            {
                Form1_KeyDown(this, new KeyEventArgs(keyData));
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}