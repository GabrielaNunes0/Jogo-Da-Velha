namespace MauiAppJogoDaVelha
{
    public partial class MainPage : ContentPage
    {
        string vez = "X";

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            btn.IsEnabled = false;

            if (vez == "X")
            {
                btn.Text = "X";
                vez = "O";
            }
            else
            {
                btn.Text = "O";
                vez = "X";
            }

            VerificarVencedor();

        }// fecha private void

        void VerificarVencedor()
        {
            // VERIFICAÇÕES PARA O X

            // Verificar linhas horizontais para X
            if (btn10.Text == "X" && btn11.Text == "X" && btn12.Text == "X")
            {
                DisplayAlert("Parabéns!", "O X ganhou", "OK");
                Zerar();
                return;
            }
            if (btn20.Text == "X" && btn21.Text == "X" && btn22.Text == "X")
            {
                DisplayAlert("Parabéns!", "O X ganhou", "OK");
                Zerar();
                return;
            }
            if (btn30.Text == "X" && btn31.Text == "X" && btn32.Text == "X")
            {
                DisplayAlert("Parabéns!", "O X ganhou", "OK");
                Zerar();
                return;
            }

            // Verificar colunas verticais para X
            if (btn10.Text == "X" && btn20.Text == "X" && btn30.Text == "X")
            {
                DisplayAlert("Parabéns!", "O X ganhou", "OK");
                Zerar();
                return;
            }
            if (btn11.Text == "X" && btn21.Text == "X" && btn31.Text == "X")
            {
                DisplayAlert("Parabéns!", "O X ganhou", "OK");
                Zerar();
                return;
            }
            if (btn12.Text == "X" && btn22.Text == "X" && btn32.Text == "X")
            {
                DisplayAlert("Parabéns!", "O X ganhou", "OK");
                Zerar();
                return;
            }

            // Verificar diagonais para X
            if (btn10.Text == "X" && btn21.Text == "X" && btn32.Text == "X")
            {
                DisplayAlert("Parabéns!", "O X ganhou", "OK");
                Zerar();
                return;
            }
            if (btn12.Text == "X" && btn21.Text == "X" && btn30.Text == "X")
            {
                DisplayAlert("Parabéns!", "O X ganhou", "OK");
                Zerar();
                return;
            }

            // VERIFICAÇÕES PARA O O

            // Verificar linhas horizontais para O
            if (btn10.Text == "O" && btn11.Text == "O" && btn12.Text == "O")
            {
                DisplayAlert("Parabéns!", "O O ganhou", "OK");
                Zerar();
                return;
            }
            if (btn20.Text == "O" && btn21.Text == "O" && btn22.Text == "O")
            {
                DisplayAlert("Parabéns!", "O O ganhou", "OK");
                Zerar();
                return;
            }
            if (btn30.Text == "O" && btn31.Text == "O" && btn32.Text == "O")
            {
                DisplayAlert("Parabéns!", "O O ganhou", "OK");
                Zerar();
                return;
            }

            // Verificar colunas verticais para O
            if (btn10.Text == "O" && btn20.Text == "O" && btn30.Text == "O")
            {
                DisplayAlert("Parabéns!", "O O ganhou", "OK");
                Zerar();
                return;
            }
            if (btn11.Text == "O" && btn21.Text == "O" && btn31.Text == "O")
            {
                DisplayAlert("Parabéns!", "O O ganhou", "OK");
                Zerar();
                return;
            }
            if (btn12.Text == "O" && btn22.Text == "O" && btn32.Text == "O")
            {
                DisplayAlert("Parabéns!", "O O ganhou", "OK");
                Zerar();
                return;
            }

            // Verificar diagonais para O
            if (btn10.Text == "O" && btn21.Text == "O" && btn32.Text == "O")
            {
                DisplayAlert("Parabéns!", "O O ganhou", "OK");
                Zerar();
                return;
            }
            if (btn12.Text == "O" && btn21.Text == "O" && btn30.Text == "O")
            {
                DisplayAlert("Parabéns!", "O O ganhou", "OK");
                Zerar();
                return;
            }

            // VERIFICAR VELHA (EMPATE)
            VerificarVelha();
        }

        void VerificarVelha()
        {
            if (!string.IsNullOrEmpty(btn10.Text) &&
                !string.IsNullOrEmpty(btn11.Text) &&
                !string.IsNullOrEmpty(btn12.Text) &&

                !string.IsNullOrEmpty(btn20.Text) &&
                !string.IsNullOrEmpty(btn21.Text) &&
                !string.IsNullOrEmpty(btn22.Text) &&

                !string.IsNullOrEmpty(btn30.Text) &&
                !string.IsNullOrEmpty(btn31.Text) &&
                !string.IsNullOrEmpty(btn32.Text))
            {
                DisplayAlert("Empate!", "Deu velha!", "OK");
                Zerar();
            }
        }

        void Zerar()
        {
            //zerar primeira linha
            btn10.Text = "";
            btn11.Text = "";
            btn12.Text = "";
            btn10.IsEnabled = true;
            btn11.IsEnabled = true;
            btn12.IsEnabled = true;

            //zerar segunda linha
            btn20.Text = "";
            btn21.Text = "";
            btn22.Text = "";
            btn20.IsEnabled = true;
            btn21.IsEnabled = true;
            btn22.IsEnabled = true;

            //zerar terceira linha
            btn30.Text = "";
            btn31.Text = "";
            btn32.Text = "";
            btn30.IsEnabled = true;
            btn31.IsEnabled = true;
            btn32.IsEnabled = true;

            vez = "X"; // Resetar para o X começar
        }

    } //fecha classe

}//fecha namespace