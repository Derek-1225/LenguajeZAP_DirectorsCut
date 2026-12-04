using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace AnalizadorLexico_LenguajeZAP
{
    public partial  class FormConsolaEjecucion : Form
    {
        private readonly GeneradorCodigoFinal _generador;
        private readonly string _nombreCortoDos;
        private readonly string _rutaExe;
        private readonly string _rutaSalidaTxt;

        private RichTextBox rtbConsola;
        private Button btnEjecutarDosBox;
        private Button btnRefrescarSalida;
        private Button btnCerrar;
        private Label lblEstadoExe;

        public FormConsolaEjecucion(
            GeneradorCodigoFinal generador,
            string nombreCortoDos,
            string rutaExe,
            string rutaSalidaTxt,
            string logCompilacion)
        {
            _generador = generador;
            _nombreCortoDos = nombreCortoDos;
            _rutaExe = rutaExe;
            _rutaSalidaTxt = rutaSalidaTxt;

            InicializarComponentes();
            CargarInformacionInicial(logCompilacion);
        }

        private void InicializarComponentes()
        {
            this.Text = "ZAP Studio — Consola de Ejecución (.EXE / DOSBox)";
            this.Size = new Size(760, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(24, 27, 34);
            this.ForeColor = Color.Gainsboro;

            var panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = Color.FromArgb(32, 36, 46),
                Padding = new Padding(10, 8, 10, 8)
            };

            lblEstadoExe = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Consolas", 9.5F, FontStyle.Regular),
                ForeColor = Color.LightSkyBlue
            };

            btnEjecutarDosBox = new Button
            {
                Text = "Ejecutar en DOSBox",
                Dock = DockStyle.Right,
                Width = 155,
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnEjecutarDosBox.Click += BtnEjecutarDosBox_Click;

            btnRefrescarSalida = new Button
            {
                Text = "Leer Salida",
                Dock = DockStyle.Right,
                Width = 105,
                BackColor = Color.FromArgb(55, 62, 77),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnRefrescarSalida.Click += BtnRefrescarSalida_Click;

            panelTop.Controls.Add(lblEstadoExe);
            panelTop.Controls.Add(btnRefrescarSalida);
            panelTop.Controls.Add(btnEjecutarDosBox);

            rtbConsola = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                WordWrap = true,
                BackColor = Color.FromArgb(15, 17, 22),
                ForeColor = Color.FromArgb(144, 238, 144),
                Font = new Font("Consolas", 10.5F, FontStyle.Regular),
                BorderStyle = BorderStyle.None
            };

            var panelBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 42,
                BackColor = Color.FromArgb(32, 36, 46),
                Padding = new Padding(10, 6, 10, 6)
            };

            btnCerrar = new Button
            {
                Text = "Cerrar",
                Dock = DockStyle.Right,
                Width = 90,
                BackColor = Color.FromArgb(70, 75, 85),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCerrar.Click += (s, e) => this.Close();

            panelBottom.Controls.Add(btnCerrar);

            this.Controls.Add(rtbConsola);
            this.Controls.Add(panelTop);
            this.Controls.Add(panelBottom);
        }

        private void CargarInformacionInicial(string logCompilacion)
        {
            bool existeExe = File.Exists(_rutaExe);
            lblEstadoExe.Text = existeExe
                ? $"EXE listo: {_rutaExe}"
                : "EXE no disponible (revisa errores de TASM/TLINK)";

            btnEjecutarDosBox.Enabled = existeExe;

            var sb = new StringBuilder();
            sb.AppendLine("=== ESTADO DE COMPILACIÓN Y ENLACE ===");
            sb.AppendLine(logCompilacion);

            if (File.Exists(_rutaSalidaTxt))
            {
                sb.AppendLine("=== ÚLTIMA SALIDA CAPTURADA ===");
                sb.AppendLine(File.ReadAllText(_rutaSalidaTxt, Encoding.GetEncoding(437)));
            }
            else if (existeExe)
            {
                sb.AppendLine("Pulsa \"Ejecutar en DOSBox\" para correr el .EXE.");
            }

            rtbConsola.Text = sb.ToString();
        }

        private void BtnEjecutarDosBox_Click(object sender, EventArgs e)
        {
            try
            {
                string salida = _generador.EjecutarExeEnDosBox(
                    _nombreCortoDos,
                    interactivo: true,
                    rutaSalidaCapturada: null);

                rtbConsola.AppendText(Environment.NewLine + $"[{DateTime.Now:HH:mm:ss}] {salida}" + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al ejecutar en DOSBox", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefrescarSalida_Click(object sender, EventArgs e)
        {
            try
            {
                string salida = _generador.EjecutarExeEnDosBox(
                    _nombreCortoDos,
                    interactivo: false,
                    rutaSalidaCapturada: _rutaSalidaTxt);

                rtbConsola.AppendText(Environment.NewLine + $"=== SALIDA CAPTURADA ({DateTime.Now:HH:mm:ss}) ===" + Environment.NewLine);
                rtbConsola.AppendText(salida + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error al capturar salida", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}