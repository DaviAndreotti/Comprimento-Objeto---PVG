using System.Speech.Synthesis;
using System.IO;
using System;
using System.Windows.Forms;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Drawing;

namespace Comprimento_Objeto___PVG
{
    public partial class FRM_Comprimento_Objeto : Form
    {
        #region Variáveis Globais
        SpeechSynthesizer sintetizador = new SpeechSynthesizer();
        int certo = 0, errado = 0, i, tempo, cm, ultimoIndice = -1, contador_finalizar = 0, 
            errado_Finalizar = 0, certo_Finalizar =  0;
        string mensagem;
        Random rand = new Random();
        string[] imagens = { "sprite-1cm-formiga.png", "sprite-1cm-remedio.png", "sprite-2cm-azeitona.png",
                            "sprite-2cm-joaninha.png", "sprite-3cm-minhoca.png", "sprite-3cm-semente.png",
                            "sprite-4cm-chave.png", "sprite-4cm-clipe.png", "sprite-5cm-borracha.png",
                            "sprite-5cm-prego.png", "sprite-6cm-banana.png", "sprite-6cm-giz.png",
                            "sprite-7cm-escovadedente.png", "sprite-7cm-lapis.png", "sprite-8cm-caneta.png",
                            "sprite-8cm-graveto.png", "sprite-9cm-colher.png", "sprite-9cm-garfo.png",
                            "Sprite-10cm-flauta.png", "Sprite-10cm-picole.png"};
        #endregion

        public FRM_Comprimento_Objeto()
        {
            InitializeComponent();
        }
        #region Valores de Start
        private void FRM_Comprimento_Objeto_Load(object sender, EventArgs e)
        {
            this.Width = 760;
            this.Height = 620;
            Btn_Resetar.Enabled = false;
            tempo = 15;
            Lbl_tempoJogo.Text = tempo.ToString();
            SortearImagem();
        }
        #endregion
        #region Botão do Áudio
        private void Btn_Audio_Click(object sender, EventArgs e)
        {
            sintetizador.SpeakAsync("Qual é o comprimento aproximado da imagem em centímetros?");
        }
        #endregion
        #region Botão OK do Painel de Autores
        private void Btn_Ok_Autores_Click(object sender, EventArgs e)
        {
            Pnl_Autores.Visible = false;
            Btn_Regras.Enabled = true;
            Btn_Resetar.Enabled = true;
        }
        #endregion
        #region Botão Ok do Painel de Regras
        private void Btn_Ok_Regras_Click(object sender, EventArgs e)
        {
            Pnl_Regras.Visible = false;
            Btn_Autores.Enabled = true;
            Btn_Resetar.Enabled = true;
        }
        #endregion
        #region Botão Ok do Painel Finalizar
        private void Btn_Ok_Finalizar_Click(object sender, EventArgs e)
        {
            Pnl_Finalizar.Visible = false;
            Btn_Regras.Enabled = true;
            Btn_Autores.Enabled = true;
            Btn_Resetar.Enabled = true;
        }
        #endregion
        #region Botão Autores
        private void Btn_Autores_Click(object sender, EventArgs e)
        {
            Pnl_Autores.Location = new Point(92, 93);
            Pnl_Autores.Visible = true;
            Pnl_Autores.BringToFront();
            Btn_Regras.Enabled = false;
            Btn_Resetar.Enabled = false;
        }
        #endregion        
        #region Botão Regras
        private void Btn_Regras_Click(object sender, EventArgs e)
        {
            Pnl_Regras.Location = new Point(92, 93);
            Pnl_Regras.Visible = true;
            Pnl_Regras.BringToFront();
            Btn_Autores.Enabled = false;
            Btn_Resetar.Enabled = false;
            sintetizador.SpeakAsync("1 - O jogo inicía quando apertar em algum botão de tamanho");
            sintetizador.SpeakAsync("2 - O jogador terá 15 segundos para dar uma resposta");
            sintetizador.SpeakAsync("3 - Os acertos e erros serão contabilizados");
            sintetizador.SpeakAsync(" 4 - o jogo termina após 20 respostas ou se o jogador tiver 5 erros");
        }
        #endregion
        #region Sorteio das Imagens
        private void SortearImagem()
        {
            if (certo > 0 || errado > 0)
            {
                Btn_Resetar.Enabled = true;
            }

            int novoIndice;

            do
            {
                novoIndice = rand.Next(imagens.Length);
            } while (novoIndice == ultimoIndice);

            ultimoIndice = novoIndice;
            i = novoIndice;

            switch (i)
            {
                case 0:
                case 1:
                    Pbx_Objeto.Size = new Size(70, 50);
                    break;
                case 2:
                case 3:
                    Pbx_Objeto.Size = new Size(115, 50);
                    break;
                case 4:
                case 5:
                    Pbx_Objeto.Size = new Size(170, 50);
                    break;
                case 6:
                case 7:
                    Pbx_Objeto.Size = new Size(220, 50);
                    break;
                case 8:
                case 9:
                    Pbx_Objeto.Size = new Size(272, 50);
                    break;
                case 10:
                case 11:
                    Pbx_Objeto.Size = new Size(323, 50);
                    break;
                case 12:
                case 13:
                    Pbx_Objeto.Size = new Size(375, 50);
                    break;
                case 14:
                case 15:
                    Pbx_Objeto.Size = new Size(430, 50);
                    break;
                case 16:
                case 17:
                    Pbx_Objeto.Size = new Size(480, 50);
                    break;
                case 18:
                case 19:
                    Pbx_Objeto.Size = new Size(540, 80);
                    break;
            }

            Pbx_Objeto.BackgroundImage = new Bitmap(imagens[i]);
            Pbx_Objeto.BackgroundImageLayout = ImageLayout.Stretch;
            Lbl_Certo.Text = certo.ToString();
            Lbl_Errado.Text = errado.ToString();
        }

        #endregion
        #region Verifica o Centímetro das Imagens
        private void CentimetroImagem()
        {
            if (i == 0 || i == 1) { cm = 1; }
            else if (i == 2 || i == 3) { cm = 2; }
            else if (i == 4 || i == 5) { cm = 3; }
            else if (i == 6 || i == 7) { cm = 4; }
            else if (i == 8 || i == 9) { cm = 5; }
            else if (i == 10 || i == 11) { cm = 6; }
            else if (i == 12 || i == 13) { cm = 7; }
            else if (i == 14 || i == 15) { cm = 8; }
            else if (i == 16 || i == 17) { cm = 9; }
            else if (i == 18 || i == 19) { cm = 10; }
        }
        #endregion
        #region Botões dos centímetros
        private void Btn_1cm_Click(object sender, EventArgs e)
        {
            tempo = 15;
            Tmr_tempoJogo.Start();
            mensagem = $"O tamanho certo era {cm} centímetro";

            if (i == 0 || i == 1)
            {
                certo++;
                certo_Finalizar++;
            }
            else
            {
                CentimetroImagem();
                string mensagem = $"O tamanho certo era {cm} centímetro.";
                MessageBox.Show(mensagem, "SOLUÇÃO:", MessageBoxButtons.OK);
                sintetizador.SpeakAsyncCancelAll();
                sintetizador.SpeakAsync(mensagem);
                errado++;
                errado_Finalizar++;
            }
            FinalizarJogo();
            SortearImagem();
        }

        private void Btn_2cm_Click(object sender, EventArgs e)
        {
            tempo = 15;
            Tmr_tempoJogo.Start();

            if (i == 2 || i == 3)
            {
                certo++;
                certo_Finalizar++;
            }
            else
            {
                CentimetroImagem();
                string mensagem = $"O tamanho certo era {cm} centímetros.";
                MessageBox.Show(mensagem, "SOLUÇÃO:", MessageBoxButtons.OK);
                sintetizador.SpeakAsyncCancelAll();
                sintetizador.SpeakAsync(mensagem);
                errado++;
                errado_Finalizar++;
            }
            FinalizarJogo();
            SortearImagem();
        }

        private void Btn_3cm_Click(object sender, EventArgs e)
        {
            tempo = 15;
            Tmr_tempoJogo.Start();

            if (i == 4 || i == 5)
            {
                certo++;
                certo_Finalizar++;
            }
            else
            {
                CentimetroImagem();
                string mensagem = $"O tamanho certo era {cm} centímetros.";
                MessageBox.Show(mensagem, "SOLUÇÃO:", MessageBoxButtons.OK);
                sintetizador.SpeakAsyncCancelAll();
                sintetizador.SpeakAsync(mensagem);
                errado++;
                errado_Finalizar++;
            }
            FinalizarJogo();
            SortearImagem();
        }

        private void Btn_4cm_Click(object sender, EventArgs e)
        {
            tempo = 15;
            Tmr_tempoJogo.Start();

            if (i == 6 || i == 7)
            {
                certo++;
                certo_Finalizar++;
            }
            else
            {
                CentimetroImagem();
                string mensagem = $"O tamanho certo era {cm} centímetros.";
                MessageBox.Show(mensagem, "SOLUÇÃO:", MessageBoxButtons.OK);
                sintetizador.SpeakAsyncCancelAll();
                sintetizador.SpeakAsync(mensagem);
                errado++;
                errado_Finalizar++;
            }
            FinalizarJogo();
            SortearImagem();
        }

        private void Btn_5cm_Click(object sender, EventArgs e)
        {
            tempo = 15;
            Tmr_tempoJogo.Start();

            if (i == 8 || i == 9)
            {
                certo++;
                certo_Finalizar++;
            }
            else
            {
                CentimetroImagem();
                string mensagem = $"O tamanho certo era {cm} centímetros.";
                MessageBox.Show(mensagem, "SOLUÇÃO:", MessageBoxButtons.OK);
                sintetizador.SpeakAsyncCancelAll();
                sintetizador.SpeakAsync(mensagem);
                errado++;
                errado_Finalizar++;
            }
            FinalizarJogo();
            SortearImagem();
        }

        private void Btn_6cm_Click(object sender, EventArgs e)
        {
            tempo = 15;
            Tmr_tempoJogo.Start();

            if (i == 10 || i == 11)
            {
                certo++;
                certo_Finalizar++;
            }
            else
            {
                CentimetroImagem();
                string mensagem = $"O tamanho certo era {cm} centímetros.";
                MessageBox.Show(mensagem, "SOLUÇÃO:", MessageBoxButtons.OK);
                sintetizador.SpeakAsyncCancelAll();
                sintetizador.SpeakAsync(mensagem);
                errado++;
                errado_Finalizar++;
            }
            FinalizarJogo();
            SortearImagem();
        }

        private void Btn_7cm_Click(object sender, EventArgs e)
        {
            tempo = 15;
            Tmr_tempoJogo.Start();

            if (i == 12 || i == 13)
            {
                certo++;
                certo_Finalizar++;
            }
            else
            {
                CentimetroImagem();
                string mensagem = $"O tamanho certo era {cm} centímetros.";
                MessageBox.Show(mensagem, "SOLUÇÃO:", MessageBoxButtons.OK);
                sintetizador.SpeakAsyncCancelAll();
                sintetizador.SpeakAsync(mensagem);
                errado++;
                errado_Finalizar++;
            }
            FinalizarJogo();
            SortearImagem();
        }

        private void Btn_8cm_Click(object sender, EventArgs e)
        {
            tempo = 15;
            Tmr_tempoJogo.Start();

            if (i == 14 || i == 15)
            {
                certo++;
                certo_Finalizar++;
            }
            else
            {
                CentimetroImagem();
                string mensagem = $"O tamanho certo era {cm} centímetros.";
                MessageBox.Show(mensagem, "SOLUÇÃO:", MessageBoxButtons.OK);
                sintetizador.SpeakAsyncCancelAll();
                sintetizador.SpeakAsync(mensagem);
                errado++;
                errado_Finalizar++;
            }
            FinalizarJogo();
            SortearImagem();
        }

        private void Btn_9cm_Click(object sender, EventArgs e)
        {
            tempo = 15;
            Tmr_tempoJogo.Start();

            if (i == 16 || i == 17)
            {
                certo++;
                certo_Finalizar++;
            }
            else
            {
                CentimetroImagem();
                string mensagem = $"O tamanho certo era {cm} centímetros.";
                MessageBox.Show(mensagem, "SOLUÇÃO:", MessageBoxButtons.OK);
                sintetizador.SpeakAsyncCancelAll();
                sintetizador.SpeakAsync(mensagem);
                errado++;
                errado_Finalizar++;
            }
            FinalizarJogo();
            SortearImagem();
        }

        private void Btn_10cm_Click(object sender, EventArgs e)
        {
            tempo = 15;
            Tmr_tempoJogo.Start();

            if (i == 18 || i == 19)
            {
                certo++;
                certo_Finalizar++;
            }
            else
            {
                CentimetroImagem();
                string mensagem = $"O tamanho certo era {cm} centímetros.";
                MessageBox.Show(mensagem, "SOLUÇÃO:", MessageBoxButtons.OK);
                sintetizador.SpeakAsyncCancelAll();
                sintetizador.SpeakAsync(mensagem);
                errado++;
                errado_Finalizar++;
            }
            FinalizarJogo();
            SortearImagem();
        }
        #endregion
        #region Botão Resetar
        private void Btn_Resetar_Click(object sender, EventArgs e)
        {
            certo = 0;
            errado = 0;
            certo_Finalizar = 0;
            errado_Finalizar = 0;
            contador_finalizar = 0;
            tempo = 15;
            Lbl_tempoJogo.Text = tempo.ToString();
            Tmr_tempoJogo.Stop();
            Lbl_Certo.Text = "0";
            Lbl_Errado.Text = "0";
            Btn_Resetar.Enabled = false;
        }
        #endregion
        #region Tempo do Jogo
        private void Tmr_tempoJogo_Tick(object sender, EventArgs e)
        {
            tempo--;
            Lbl_tempoJogo.Text = tempo.ToString();

            if (tempo == 0)
            {
                Tmr_tempoJogo.Stop();
                CentimetroImagem();
                string mensagem = $"O tempo acabou! O tamanho certo era {cm} centímetro.";
                MessageBox.Show(mensagem, "Tempo esgotado!");
                sintetizador.SpeakAsyncCancelAll();
                sintetizador.SpeakAsync(mensagem);
                errado++;
                SortearImagem();
                tempo = 15;
                Tmr_tempoJogo.Start();
            }
        }
        #endregion
        #region Ícone Fechar
        private void Pbx_icone_fechar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Tem certeza?", "Encerrando programa...",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                this.Close();
            }
        }
        #endregion
        #region Função que Finaliza o Jogo
        private void FinalizarJogo()
        { 
            contador_finalizar = errado_Finalizar + certo_Finalizar;
            if (contador_finalizar == 20)
            {
                Pnl_Finalizar.Location = new Point(92, 93);
                Pnl_Finalizar.Visible = true;
                Tmr_tempoJogo.Stop();
                Pnl_Finalizar.BringToFront();
                Btn_Autores.Enabled = false;
                Btn_Regras.Enabled = false;
                Btn_Resetar.Enabled = false;
                certo = 0;
                errado = 0;
                certo_Finalizar = 0;
                errado_Finalizar = 0;
                contador_finalizar = 0;
                tempo = 15;
                Lbl_tempoJogo.Text = tempo.ToString();
                Tmr_tempoJogo.Stop();
                Lbl_Certo.Text = "0";
                Lbl_Errado.Text = "0";
                Btn_Resetar.Enabled = false;
                sintetizador.SpeakAsync("O jogo terminou");
            }
            else if(errado_Finalizar == 5)
            {
                Pnl_Finalizar.Location = new Point(92, 93);
                Pnl_Finalizar.Visible = true;
                Tmr_tempoJogo.Stop();
                Pnl_Finalizar.BringToFront();
                Btn_Autores.Enabled = false;
                Btn_Regras.Enabled = false;
                Btn_Resetar.Enabled = false;
                certo = 0;
                errado = 0;
                certo_Finalizar = 0;
                errado_Finalizar = 0;
                contador_finalizar = 0;
                tempo = 15;
                Lbl_tempoJogo.Text = tempo.ToString();
                Tmr_tempoJogo.Stop();
                Lbl_Certo.Text = "0";
                Lbl_Errado.Text = "0";
                Btn_Resetar.Enabled = false;
                sintetizador.SpeakAsync("O jogo terminou");
            }
        }
        #endregion

    }
}
