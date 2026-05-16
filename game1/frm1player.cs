using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace game1
{
    public partial class frm1player : Form
    {
        public frm1player()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel6_Paint(object sender, PaintEventArgs e)
        {
            

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 myfrm = new Form1();
            myfrm.Show();
        }
        List<Guna.UI2.WinForms.Guna2Button> buttons;
        Random rnd = new Random();
        int player1 = 0;
        int computer = 0;

        void loadbutton()
        {
            buttons = new List<Guna.UI2.WinForms.Guna2Button> { btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };
        }

        void wineffect(Guna.UI2.WinForms.Guna2Button b1, Guna.UI2.WinForms.Guna2Button b2, Guna.UI2.WinForms.Guna2Button b3)
        {
            b1.ForeColor = Color.FromArgb(115, 196, 232);
            b2.ForeColor = Color.FromArgb(115, 196, 232);
            b3.ForeColor = Color.FromArgb(115, 196, 232);

            if (b1.Text == "X")
            {
                player1++;
                lbl1.Text = player1.ToString();
                if (lbl1.Text == "3")
                {
                    MessageBox.Show("player 1 you won :)");
                  
                }
            }
            else
            {
                computer++;
                lbl2.Text = computer.ToString();
                if (lbl2.Text == "3")
                {
                    MessageBox.Show("you loss :(");
                    
                }
            }
        }

        bool win = false;
        void getwinner()
        {
            if (btn1.Text != "" && btn1.Text == btn2.Text && btn1.Text == btn3.Text)
            {
                wineffect(btn1, btn2, btn3);
                win = true;
            }
            else if (btn4.Text != "" && btn4.Text == btn5.Text && btn4.Text == btn6.Text)
            {
                wineffect(btn4, btn5, btn6);
                win = true;
            }
            else if (btn7.Text != "" && btn7.Text == btn8.Text && btn7.Text == btn9.Text)
            {
                wineffect(btn7, btn8, btn9);
                win = true;
            }
            else if (btn1.Text != "" && btn1.Text == btn4.Text && btn1.Text == btn7.Text)
            {
                wineffect(btn1, btn4, btn7);
                win = true;
            }
            else if (btn2.Text != "" && btn2.Text == btn5.Text && btn2.Text == btn8.Text)
            {
                wineffect(btn2, btn5, btn8);
                win = true;
            }
            else if (btn3.Text != "" && btn3.Text == btn6.Text && btn3.Text == btn9.Text)
            {
                wineffect(btn3, btn6, btn9);
                win = true;
            }
            else if (btn3.Text != "" && btn3.Text == btn5.Text && btn3.Text == btn7.Text)
            {
                wineffect(btn3, btn5, btn7);
                win = true;
            }
            else if (btn1.Text != "" && btn1.Text == btn5.Text && btn1.Text == btn9.Text)
            {
                wineffect(btn1, btn5, btn9);
                win = true;
            }
        }
        private void frm1player_Load(object sender, EventArgs e)
        {
            
            foreach (Control c in guna2Panel6.Controls)
            {
                if (c is Guna.UI2.WinForms.Guna2Button)
                {
                    c.Click += new System.EventHandler(btn_click);
                }
            }
            loadbutton();
        }

        public void btn_click(object sender, EventArgs e)
        {
            Guna.UI2.WinForms.Guna2Button btn = (Guna.UI2.WinForms.Guna2Button)sender;

            if (btn.Text.Equals("") && win == false)
            {
                btn.Text = "X";
                btn.ForeColor = Color.Yellow;
                buttons.Remove(btn);
                getwinner();
                move.Start();
            }
        }

        private void move_Tick(object sender, EventArgs e)
        {
            if (buttons.Count > 0 && win == false)
            {
                foreach (var (b1, b2, b3) in new[] {
                    (btn3, btn2, btn1), (btn6, btn5, btn4), (btn9, btn8, btn7),
                    (btn3, btn6, btn9), (btn2, btn5, btn8), (btn1, btn4, btn7),
                    (btn3, btn5, btn7), (btn1, btn5, btn9)})
                {
                    if (b1.Text == "X" && b1.Text == b2.Text && b3.Text == "")
                    {
                        b3.Text = "O";
                        b3.ForeColor = Color.Lime;
                        buttons.Remove(b3);
                        getwinner();
                        move.Stop();
                        return;
                    }
                    else if (b1.Text == "X" && b1.Text == b3.Text && b2.Text == "")
                    {
                        b2.Text = "O";
                        b2.ForeColor = Color.Lime;
                        buttons.Remove(b2);
                        getwinner();
                        move.Stop();
                        return;
                    }
                    else if (b2.Text == "X" && b2.Text == b3.Text && b1.Text == "")
                    {
                        b1.Text = "O";
                        b1.ForeColor = Color.Lime;
                        buttons.Remove(b1);
                        getwinner();
                        move.Stop();
                        return;
                    }
                }

                int index = rnd.Next(buttons.Count);
                buttons[index].Text = "O";
                buttons[index].ForeColor = Color.Lime;
                buttons.RemoveAt(index);
                getwinner();
                move.Stop();
            }
        }

        private void btnplayagain_Click(object sender, EventArgs e)
        {
            loadbutton();
            win = false;
            foreach (Control c in guna2Panel6.Controls)
            {
                if (c is Guna.UI2.WinForms.Guna2Button)
                {
                    c.Text = "";
                }
            }
        }

        private void btn1_Click(object sender, EventArgs e)
        {

        }
    }
}