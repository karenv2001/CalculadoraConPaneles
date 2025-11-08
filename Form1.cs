using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculadoraConPaneles
{
    public partial class Form1 : Form
    {
        private TextBox pantalla;
        private Panel panelBotones;
        private double valorActual = 0;
        private string operacion = "";
        private bool nuevaEntrada = true;

        public Form1()
        {
            InitializeComponent();
            ConfigurarInterfaz();
        }

        private void ConfigurarInterfaz()
        {
            this.Text = "Calculadora con Paneles";
            this.Size = new Size(350, 550);
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Pantalla de resultados
            pantalla = new TextBox();
            pantalla.Font = new Font("Segoe UI", 32, FontStyle.Bold);
            pantalla.Size = new Size(310, 70);
            pantalla.Location = new Point(10, 20);
            pantalla.Text = "0";
            pantalla.TextAlign = HorizontalAlignment.Right;
            pantalla.ReadOnly = true;
            pantalla.BackColor = Color.Black;
            pantalla.ForeColor = Color.White;
            pantalla.BorderStyle = BorderStyle.None;
            this.Controls.Add(pantalla);

            // Panel de botones
            panelBotones = new Panel();
            panelBotones.Size = new Size(310, 400);
            panelBotones.Location = new Point(10, 120); // bajamos el panel
            panelBotones.BackColor = Color.Black;
            this.Controls.Add(panelBotones);

            CrearBotones();
        }

        private void CrearBotones()
        {
            string[][] botones = new string[][]
            {
                new string[] { "AC", "%", "/" },
                new string[] { "7", "8", "9", "*" },
                new string[] { "4", "5", "6", "-" },
                new string[] { "1", "2", "3", "+" },
                new string[] { "0", ".", "=" }
            };

            int ancho = 60;
            int alto = 60;
            int margen = 10;
            int inicioY = 10;

            for (int fila = 0; fila < botones.Length; fila++)
            {
                int y = inicioY + fila * (alto + margen);
                int x = 10;

                for (int col = 0; col < botones[fila].Length; col++)
                {
                    string texto = botones[fila][col];
                    Button btn = new Button();
                    btn.Text = texto;
                    btn.Font = new Font("Segoe UI", 14, FontStyle.Bold);
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.ForeColor = Color.White;
                    btn.Size = new Size(ancho, alto);
                    btn.Location = new Point(x, y);
                    btn.Click += Btn_Click;

                    // Colores y tamaños especiales
                    if (texto == "AC")
                    {
                        btn.BackColor = Color.FromArgb(90, 90, 90);
                        btn.Size = new Size(ancho * 2 + margen, alto);
                        panelBotones.Controls.Add(btn);
                        x += btn.Width + margen;
                        continue;
                    }
                    else if (texto == "0")
                    {
                        btn.BackColor = Color.FromArgb(40, 40, 40);
                        btn.Size = new Size(ancho * 2 + margen, alto);
                        panelBotones.Controls.Add(btn);
                        x += btn.Width + margen;
                        continue;
                    }
                    else if (texto == "%")
                    {
                        btn.BackColor = Color.FromArgb(100, 100, 100);
                    }
                    else if (texto == "/" || texto == "*" || texto == "-" || texto == "+" || texto == "=")
                    {
                        btn.BackColor = ColorTranslator.FromHtml("#ff7eb9"); // rosado
                    }
                    else
                    {
                        btn.BackColor = Color.FromArgb(30, 30, 30);
                    }

                    panelBotones.Controls.Add(btn);
                    x += ancho + margen;
                }
            }
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string texto = btn.Text;

            if (double.TryParse(texto, out _) || texto == ".")
            {
                if (pantalla.Text == "0" || nuevaEntrada)
                {
                    pantalla.Text = "";
                    nuevaEntrada = false;
                }

                if (texto == "." && pantalla.Text.Contains(".")) return;
                pantalla.Text += texto;
            }
            else if (texto == "AC")
            {
                pantalla.Text = "0";
                valorActual = 0;
                operacion = "";
                nuevaEntrada = true;
            }
            else if (texto == "%")
            {
                double valor = double.Parse(pantalla.Text);
                pantalla.Text = (valor / 100).ToString();
            }
            else if (texto == "=")
            {
                Calcular();
                operacion = "";
            }
            else // operadores
            {
                valorActual = double.Parse(pantalla.Text);
                operacion = texto;
                nuevaEntrada = true;
            }
        }

        private void Calcular()
        {
            double valorPantalla = double.Parse(pantalla.Text);
            double resultado = valorActual;

            switch (operacion)
            {
                case "+": resultado += valorPantalla; break;
                case "-": resultado -= valorPantalla; break;
                case "*": resultado *= valorPantalla; break;
                case "/":
                    if (valorPantalla != 0)
                        resultado /= valorPantalla;
                    else
                        MessageBox.Show("No se puede dividir entre 0");
                    break;
            }

            pantalla.Text = resultado.ToString();
            nuevaEntrada = true;
        }
    }
}
