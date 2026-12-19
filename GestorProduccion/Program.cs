using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using GestorProduccion;

namespace SplashApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // El splash se muestra modal y se cierra solo a los 10 segundos.
            using (var splash = new SplashForm())
            {
                splash.ShowDialog();   // devuelve cuando el formulario se cierra
            }

            // Aquí abres tu formulario principal
            Application.Run(new VPpal());
        }
    }

    public class SplashForm : Form
    {
        // ---------- Configuración ----------
        private const int DuracionTotalMs = 10000;   // 10 segundos
        private const int IntervaloMensajeMs = 2500; // 2.5 segundos
        private const int TickMs = 100;              // resolución de la barra

        private readonly string[] mensajes =
        {
            "Iniciando aplicación...",
            "Cargando configuración...",
            "Conectando con la base de datos...",
            "Preparando la interfaz..."
        };

        // ---------- Controles ----------
        private readonly TableLayoutPanel layout = new TableLayoutPanel();
        private readonly PictureBox picImagen = new PictureBox();
        private readonly ProgressBar barra = new ProgressBar();
        private readonly Label lblMensaje = new Label();

        // ---------- Timers y reloj ----------
        private readonly Timer timerBarra = new Timer();
        private readonly Timer timerMensajes = new Timer();
        private readonly Stopwatch crono = new Stopwatch();
        private int indiceMensaje = 0;

        public SplashForm()
        {
            // ===== Ventana sin título =====
            Text = string.Empty;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ControlBox = false;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Color.White;
            ClientSize = new Size(800, 600);
            Padding = new Padding(20);

            // ===== Contenedor en 3 filas: imagen / barra / texto =====
            layout.Dock = DockStyle.Fill;
            layout.ColumnCount = 1;
            layout.RowCount = 3;
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 70F)); // imagen
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));             // barra
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));             // label
            layout.Padding = new Padding(0);


            // ===== Imagen =====
            picImagen.Dock = DockStyle.Fill;
            picImagen.SizeMode = PictureBoxSizeMode.Zoom;

            // Cargar imagen desde el directorio de ejecución
            string imagePath = System.IO.Path.Combine(
                System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location),
                "SplashImagen.jpg"
            );

            if (System.IO.File.Exists(imagePath))
            {
                picImagen.Image = Image.FromFile(imagePath);
            }
            else
            {
                // Fallback: color de fondo si no se encuentra la imagen
                picImagen.BackColor = System.Drawing.Color.White;
            }
            // ===== Barra de progreso =====
            barra.Dock = DockStyle.Fill;
            barra.Style = ProgressBarStyle.Continuous;
            barra.Minimum = 0;
            barra.Maximum = 100;
            barra.Value = 0;
            barra.Height = 18;

            // ===== Label =====
            lblMensaje.Dock = DockStyle.Fill;
            lblMensaje.TextAlign = ContentAlignment.MiddleCenter;
            lblMensaje.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblMensaje.ForeColor = Color.DimGray;
            lblMensaje.Text = mensajes[0];

            layout.Controls.Add(picImagen, 0, 0);
            layout.Controls.Add(barra, 0, 1);
            layout.Controls.Add(lblMensaje, 0, 2);
            Controls.Add(layout);

            // ===== Timers =====
            timerBarra.Interval = TickMs;
            timerBarra.Tick += TimerBarra_Tick;

            timerMensajes.Interval = IntervaloMensajeMs;
            timerMensajes.Tick += TimerMensajes_Tick;

            Load += SplashForm_Load;
        }

        private void SplashForm_Load(object sender, EventArgs e)
        {
            crono.Restart();          // arranca el cronómetro real
            timerBarra.Start();
            timerMensajes.Start();
        }

        // Llena la barra de 0 a 100 en exactamente 10 segundos
        private void TimerBarra_Tick(object sender, EventArgs e)
        {
            int transcurrido = (int)crono.ElapsedMilliseconds;
            barra.Value = Math.Min(barra.Maximum, transcurrido * 100 / DuracionTotalMs);

            if (transcurrido >= DuracionTotalMs)
            {
                timerBarra.Stop();
                timerMensajes.Stop();
                crono.Stop();
                Close();   // cierra el splash al terminar los 10 s
            }
        }

        // Cambia el texto del label cada 2,5 segundos
        private void TimerMensajes_Tick(object sender, EventArgs e)
        {
            indiceMensaje++;
            if (indiceMensaje < mensajes.Length)
                lblMensaje.Text = mensajes[indiceMensaje];

            // Si solo quieres 4 mensajes y que se quede el último:
            // else { indiceMensaje = mensajes.Length - 1; timerMensajes.Stop(); }
        }
    }
}
