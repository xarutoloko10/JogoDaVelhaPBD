using System.Reflection;
using System.Security.Cryptography;
using static System.Windows.Forms.LinkLabel;

namespace JogoDaVelhaNoForms
{
    public partial class Form1 : Form
    {
        bool vez = true;
        int jogadas = 0;

        //Nao entendi muito bem como criar 9 bools com nome proprio, entao vai ser com array mesmo.
        bool[] botaoJaUsado = new bool[9];
        //Vai seguir esta logica:
        //[0] [1] [2]
        //[3] [4] [5]
        //[6] [7] [8]

        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            btnStart.Enabled = false;
            labelInfo.Text = "Jogo Iniciado";
            LimpaBlocos();
            HabilitaBotoes();
            jogadas = 0;
            vez = true;
        }

        private void a1_Click(object sender, EventArgs e)
        {
            if (botaoJaUsado[0] == false)
            {
                if (vez == true)
                {
                    a1.Text = "X";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[0] = true;
                }
                else
                {
                    a1.Text = "O";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[0] = true;
                }
            }
            else
            {
                MessageBox.Show("Este botão ja foi usado, por favor selecione outro");
            }
            verificarVencedor(vez, jogadas);
        }

        private void a2_Click(object sender, EventArgs e)
        {
            if (botaoJaUsado[1] == false)
            {
                if (vez == true)
                {
                    a2.Text = "X";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[1] = true;
                }
                else
                {
                    a2.Text = "O";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[1] = true;
                }
            }
            else
            {
                MessageBox.Show("Este botão ja foi usado, por favor selecione outro");
            }
            verificarVencedor(vez, jogadas);
        }

        private void a3_Click(object sender, EventArgs e)
        {
            if (botaoJaUsado[2] == false)
            {
                if (vez == true)
                {
                    a3.Text = "X";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[2] = true;
                }
                else
                {
                    a3.Text = "O";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[2] = true;
                }
            }
            else
            {
                MessageBox.Show("Este botão ja foi usado, por favor selecione outro");
            }
            verificarVencedor(vez, jogadas);
        }

        private void b1_Click(object sender, EventArgs e)
        {
            if (botaoJaUsado[3] == false)
            {
                if (vez == true)
                {
                    b1.Text = "X";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[3] = true;
                }
                else
                {
                    b1.Text = "O";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[3] = true;
                }
            }
            else
            {
                MessageBox.Show("Este botão ja foi usado, por favor selecione outro");
            }
            verificarVencedor(vez, jogadas);
        }

        private void b2_Click(object sender, EventArgs e)
        {
            if (botaoJaUsado[4] == false)
            {
                if (vez == true)
                {
                    b2.Text = "X";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[4] = true;
                }
                else
                {
                    b2.Text = "O";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[4] = true;
                }
            }
            else
            {
                MessageBox.Show("Este botão ja foi usado, por favor selecione outro");
            }
            verificarVencedor(vez, jogadas);
        }

        private void b3_Click(object sender, EventArgs e)
        {
            if (botaoJaUsado[5] == false)
            {
                if (vez == true)
                {
                    b3.Text = "X";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[5] = true;
                }
                else
                {
                    b3.Text = "O";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[5] = true;
                }
            }
            else
            {
                MessageBox.Show("Este botão ja foi usado, por favor selecione outro");
            }
            verificarVencedor(vez, jogadas);
        }

        private void c1_Click(object sender, EventArgs e)
        {
            if (botaoJaUsado[6] == false)
            {
                if (vez == true)
                {
                    c1.Text = "X";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[6] = true;
                }
                else
                {
                    c1.Text = "O";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[6] = true;
                }
            }
            else
            {
                MessageBox.Show("Este botão ja foi usado, por favor selecione outro");
            }
            verificarVencedor(vez, jogadas);
        }

        private void c2_Click(object sender, EventArgs e)
        {
            if (botaoJaUsado[7] == false)
            {
                if (vez == true)
                {
                    c2.Text = "X";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[7] = true;
                }
                else
                {
                    c2.Text = "O";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[7] = true;
                }
            }
            else
            {
                MessageBox.Show("Este botão ja foi usado, por favor selecione outro");
            }
            verificarVencedor(vez, jogadas);
        }

        private void c3_Click(object sender, EventArgs e)
        {
            if (botaoJaUsado[8] == false)
            {
                if (vez == true)
                {
                    c3.Text = "X";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[8] = true;
                }
                else
                {
                    c3.Text = "O";
                    vez = !vez;
                    jogadas++;
                    botaoJaUsado[8] = true;
                }
            }
            else
            {
                MessageBox.Show("Este botão ja foi usado, por favor selecione outro");
            }
            verificarVencedor(vez, jogadas);
        }

        private void verificarVencedor(bool vez, int jogadas)
        {
            if (jogadas >= 9)
            {
                MessageBox.Show("Deu Velha");
                DesabilitaBotoes();
                labelInfo.Text = "Deu velha! \nclique em Iniciar para iniciar uma nova partida";
                btnStart.Enabled = true;
            }
            else
            {
                //Validando Linha A
                if (a1.Text == "X" && a2.Text == "X" && a3.Text == "X")
                {
                    VitoriaX();
                }
                if (a1.Text == "O" && a2.Text == "O" && a3.Text == "O")
                {
                    VitoriaO();
                }
                //Validando Linha B
                if (b1.Text == "X" && b2.Text == "X" && b3.Text == "X")
                {
                    VitoriaX();
                }
                if (b1.Text == "O" && b2.Text == "O" && b3.Text == "O")
                {
                    VitoriaO();
                }
                //Validando Linha C
                if (c1.Text == "X" && c2.Text == "X" && c3.Text == "X")
                {
                    VitoriaX();
                }
                if (c1.Text == "O" && c2.Text == "O" && c3.Text == "O")
                {
                    VitoriaO();
                }
                //Validando Coluna 1
                if (a1.Text == "X" && b1.Text == "X" && c1.Text == "X")
                {
                    VitoriaX();
                }
                if (a1.Text == "O" && b1.Text == "O" && c1.Text == "O")
                {
                    VitoriaO();
                }
                //Validando Coluna 2
                if (a2.Text == "X" && b2.Text == "X" && c2.Text == "X")
                {
                    VitoriaX();
                }
                if (a2.Text == "O" && b2.Text == "O" && c2.Text == "O")
                {
                    VitoriaO();
                }
                //Validando Coluna 3
                if (a3.Text == "X" && b3.Text == "X" && c3.Text == "X")
                {
                    VitoriaX();
                }
                if (a3.Text == "O" && b3.Text == "O" && c3.Text == "O")
                {
                    VitoriaO();
                }
                //Validando Diagonal Principal
                if (a1.Text == "X" && b2.Text == "X" && c3.Text == "X")
                {
                    VitoriaX();
                }
                if (a1.Text == "O" && b2.Text == "O" && c3.Text == "O")
                {
                    VitoriaO();
                }
                //Validando Diagonal Secundaria
                if (a3.Text == "X" && b2.Text == "X" && c1.Text == "X")
                {
                    VitoriaX();
                }
                if (a3.Text == "O" && b2.Text == "O" && c1.Text == "O")
                {
                    VitoriaO();
                }
            }
        }
        private void DesabilitaBotoes()
        {
            a1.Enabled = false;
            a2.Enabled = false;
            a3.Enabled = false;
            b1.Enabled = false;
            b2.Enabled = false;
            b3.Enabled = false;
            c1.Enabled = false;
            c2.Enabled = false;
            c3.Enabled = false;
        }

        private void HabilitaBotoes()
        {
            a1.Enabled = true;
            a2.Enabled = true;
            a3.Enabled = true;
            b1.Enabled = true;
            b2.Enabled = true;
            b3.Enabled = true;
            c1.Enabled = true;
            c2.Enabled = true;
            c3.Enabled = true;
        }

        private void LimpaBlocos()
        {
            a1.Text = "";
            a2.Text = "";
            a3.Text = "";
            b1.Text = "";
            b2.Text = "";
            b3.Text = "";
            c1.Text = "";
            c2.Text = "";
            c3.Text = "";
            for (int i = 0; i < 9; i++)
            {
                botaoJaUsado[i] = false;
            }
        }

        private void VitoriaX()
        {
            labelInfo.Text = "X ganhou! \nclique em Iniciar para iniciar uma nova partida";
            DesabilitaBotoes();
            MessageBox.Show("X ganhou!");
            btnStart.Enabled = true;
        }

        private void VitoriaO()
        {
            labelInfo.Text = "O ganhou! \nclique em Iniciar para iniciar uma nova partida";
            DesabilitaBotoes();
            MessageBox.Show("O ganhou!");
            btnStart.Enabled = true;
        }

    }
}