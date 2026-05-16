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
    public partial class frmplayer2 : Form
    {
        public frmplayer2()
        {
            InitializeComponent();
        }

        private void guna2Panel5_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 myfrm1 = new Form1();
            myfrm1.Show();

        }
        List<Guna.UI2.WinForms.Guna2Button> buttons;

        void btn_click(object sender,EventArgs e)
        {
            
            if (win==false)
            {
                Guna.UI2.WinForms.Guna2Button btn = (Guna.UI2.WinForms.Guna2Button)sender;
                if (btn.Text.Equals(""))
                {
                    if (xo % 2 == 0)
                    {
                        btn.Text = "X";
                        btn.ForeColor = Color.Yellow;
                       
                        buttons.Clear();
                        getwinner();
                    }
                    else
                    {
                        btn.Text = "O";
                        btn.ForeColor = Color.Red;
                       
                        buttons.Clear();
                        getwinner();
                    }
                    xo++;
                }
            }
            else
            {
                btn1.Text = "";

            }
        }

        void loadbutton()
        {
            buttons = new List<Guna.UI2.WinForms.Guna2Button> { btn1, btn2, btn3, btn4, btn5, btn6, btn7, btn8, btn9 };
        }

        int xo = 0;
        int player1 = 0;
        int player2 = 0;


        void wineffect(Guna.UI2.WinForms.Guna2Button b1, Guna.UI2.WinForms.Guna2Button b2, Guna.UI2.WinForms.Guna2Button b3)
        {
            b1.ForeColor = Color.FromArgb(115, 196, 232);
            b2.ForeColor = Color.FromArgb(115, 196, 232);
            b3.ForeColor = Color.FromArgb(115, 196, 232);

            if (b1.Text == "X")
            {
                player1++;
                lbl1.Text = player1.ToString();
                if(lbl1.Text == "3")
                {
                    MessageBox.Show("player 1 you won :)");

                }
            }
            else
            {
                player2++;
                lbl2.Text = player2.ToString();
                if (lbl2.Text==  "3")
                {
                    MessageBox.Show("player 2 you won :)");
                   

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
        private void frmplayer2_Load(object sender, EventArgs e)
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

        private void btnplayagain_Click(object sender, EventArgs e)
        {
            xo = 0;
            win = false;
            foreach (Control c in guna2Panel6.Controls)
            {
                if(c is Guna.UI2.WinForms.Guna2Button)
                {
                    c.Text = "";
                }
            }
        }


      
    }
}
