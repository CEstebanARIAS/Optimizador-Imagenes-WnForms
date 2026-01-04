using System.Drawing;
using System.Drawing.Imaging;


namespace conversorArchivos
{
    public partial class Form1 : Form
    {

        private readonly string[] extensionesImagenes =
        {
            ".jpg", ".jpeg", ".png", ".bmp", ".webp"
        };

        private List<string> archivosImagenes = new();
        private int totalImagenes = 0;
        private List<string> logProceso = new();
        private string carpetaDestinoActual = string.Empty;
        private ManualResetEventSlim pausaEvent = new(true);
        private bool estaPausado = false;
        private bool procesoEnEjecucion = false;


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {


            comboBox1.Items.Clear();
            comboBox1.Items.Add("JPG");
            comboBox1.Items.Add("PNG");
            comboBox1.Items.Add("WEBP");
            comboBox1.Items.Add("BMP");

            comboBox1.SelectedIndex = 0; // JPG por defecto

            // Estado inicial
            panel6.Enabled = false;
            btnIniciar.Enabled = false;

            // TrackBar
            trackBar1.Minimum = 1;
            trackBar1.Maximum = 100;
            trackBar1.Value = 80;
            lblPorcentaje.Text = "80%";

            // ProgressBar
            prBrEstadoProcesado.Minimum = 0;
            prBrEstadoProcesado.Value = 0;

            // Estado visual
            lblEstadoProceso.Text = "Procesando: 0 / 0 imágenes";
        }

        private void trackBar1_Scroll_1(object sender, EventArgs e)
        {
            lblPorcentaje.Text = $"{trackBar1.Value}%";
        }


        private void prBrEstadoProcesado_Click(object sender, EventArgs e)
        {

        }

        private void btnSeleccionarCarpeta_Click_1(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtRutaFolder.Text = dialog.SelectedPath;

                    archivosImagenes = Directory
                        .GetFiles(dialog.SelectedPath)
                        .Where(f => extensionesImagenes.Contains(Path.GetExtension(f).ToLower()))
                        .ToList();

                    totalImagenes = archivosImagenes.Count;

                    if (totalImagenes == 0)
                    {
                        MessageBox.Show(
                            "La carpeta no contiene imágenes válidas.",
                            "Aviso",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        btnIniciar.Enabled = false;
                        panel6.Enabled = false;
                        return;
                    }
                    limpiarInterfaz();

                    // Preparar ProgressBar
                    prBrEstadoProcesado.Value = 0;
                    prBrEstadoProcesado.Maximum = totalImagenes;

                    // Estado visual
                    lblEstadoProceso.Text = $"Listo para procesar {totalImagenes} imágenes";

                    // Habilitar controles
                    panel6.Enabled = true;
                    btnIniciar.Enabled = true;
                }
            }

        }

        private void CambiarEstadoConfiguracion(bool habilitado)
        {
            panel6.Enabled = habilitado;
            btnIniciar.Enabled = habilitado;
            btnSeleccionarCarpeta.Enabled = habilitado;
        }

        private ConfiguracionProcesado ObtenerConfiguracion()
        {
            return new ConfiguracionProcesado
            {
                FormatoSalida = comboBox1.SelectedItem.ToString(),
                Calidad = trackBar1.Value,
                MantenerProporcion = checkBox1.Checked
            };
        }

        private async void btnIniciar_ClickAsync(object sender, EventArgs e)
        {
            CambiarEstadoConfiguracion(false);
            var config = ObtenerConfiguracion();

            if (config == null)
            {
                MessageBox.Show("No se pudo obtener la configuracion");
                CambiarEstadoConfiguracion(true);
                return;
            }

            carpetaDestinoActual = Path.Combine(
                txtRutaFolder.Text,
                "procesadas"
                );

            Directory.CreateDirectory(carpetaDestinoActual);

            prBrEstadoProcesado.Value = 0;
            prBrEstadoProcesado.Maximum = totalImagenes;

            int procesadas = 0;
            int errores = 0;
            btnPausar.Enabled = true;
            btnPausar.Visible = true;
            procesoEnEjecucion = true;

            foreach (var archivo in archivosImagenes)
            {
                await Task.Run(() => pausaEvent.Wait());
                try
                {
                    await Task.Run(() =>
                    {
                        ProcesarImagen(
                            archivo,
                            carpetaDestinoActual,
                            config
                        );
                    });

                    procesadas++;
                }
                catch (Exception ex)
                {
                    errores++;
                    logProceso.Add($"{Path.GetFileName(archivo)} - Error: {ex.Message}");
                    panel10.Visible = true;
                    string resumen = string.Join(Environment.NewLine, logProceso);
                    txtRegistroErrores.Text = resumen;
                }
                prBrEstadoProcesado.Value = procesadas;
                lblEstadoProceso.Text = $"Procesando: {procesadas} / {totalImagenes}";
                Application.DoEvents();
                await Task.Delay(3000);
            }
            CambiarEstadoConfiguracion(true);
            lblEstadoProceso.Text = $"Finalizado: {procesadas} / {totalImagenes} imágenes";
            prBrEstadoProcesado.Value = prBrEstadoProcesado.Maximum;

            btnAbrirCarpeta.Visible = true;
            btnPausar.Visible = false;
            procesoEnEjecucion = false;

            MessageBox.Show(
               $"Proceso finalizado\n\n" +
               $"Procesadas: {procesadas}\n" +
               $"Errores: {errores}\n",
               "Resultado",
               MessageBoxButtons.OK,
               MessageBoxIcon.Information
            );

        }

        private void ProcesarImagen(string rutaOrigen, string carpetaDestino, ConfiguracionProcesado config)
        {
            using (var imagen = Image.FromFile(rutaOrigen))
            {
                string nombreArchivo = Path.GetFileNameWithoutExtension(rutaOrigen);
                string extensionSalida = config.FormatoSalida.ToLower();
                string rutaSalida = Path.Combine(
                    carpetaDestino,
                    $"{nombreArchivo}.{extensionSalida}"
                );

                if (config.FormatoSalida == "JPG")
                {
                    var encoder = ImageCodecInfo.GetImageEncoders()
                        .First(c => c.FormatID == ImageFormat.Jpeg.Guid);

                    var parametros = new EncoderParameters(1);
                    parametros.Param[0] = new EncoderParameter(
                        System.Drawing.Imaging.Encoder.Quality,
                        config.Calidad
                    );

                    imagen.Save(rutaSalida, encoder, parametros);
                }
                else
                {
                    ImageFormat formato = config.FormatoSalida switch
                    {
                        "PNG" => ImageFormat.Png,
                        "BMP" => ImageFormat.Bmp,
                        "WEBP" => ImageFormat.Png, // placeholder (GDI+ no soporta WebP nativo)
                        _ => ImageFormat.Jpeg
                    };

                    imagen.Save(rutaSalida, formato);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string formato = comboBox1.SelectedItem?.ToString();
            bool permitirCalidad = formato == "JPG";

            trackBar1.Enabled = permitirCalidad;

            lblPorcentaje.ForeColor = permitirCalidad
                ? Color.Black
                : Color.Gray;

            label6.Text = permitirCalidad
                ? "Defina la calidad de la imagen"
                : "Solo puede modificar la calidad en formatos JPG";
        }

        private void btnAbrirCarpeta_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(carpetaDestinoActual) && Directory.Exists(carpetaDestinoActual))
            {
                System.Diagnostics.Process.Start("explorer.exe", carpetaDestinoActual);
            }
            else
            {
                MessageBox.Show(
                    "La carpeta no existe.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
        private void limpiarInterfaz()
        {
            // Progreso
            prBrEstadoProcesado.Value = 0;
            prBrEstadoProcesado.Maximum = 0;

            lblEstadoProceso.Text = "Procesando: 0 / 0 imágenes";

            // Registro de errores
            logProceso.Clear();
            panel10.Visible = false;

            // Botón abrir carpeta (solo se muestra al final)
            btnAbrirCarpeta.Visible = false;

            // Estado de botones
            btnIniciar.Enabled = false;
            panel6.Enabled = false;

            // (Opcional) Restaurar configuración por defecto
            comboBox1.SelectedIndex = 0;   // JPG
            trackBar1.Value = 80;
            lblPorcentaje.Text = "80%";
            checkBox1.Checked = false;
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            if (!estaPausado)
            {
                pausaEvent.Reset();
                estaPausado = true;
                btnPausar.Text = "Reanudar Proceso";
                lblEstadoProceso.Text = "Proceso en pausa";
            }
            else
            {
                pausaEvent.Set();
                estaPausado = false;
                btnPausar.Text = "Pausar Proceso";
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (procesoEnEjecucion)
            {
                var resultado = MessageBox.Show(
                    "Hay un proceso en ejecucion. \n\nDesea detenerlo y cerrar la aplicacion?",
                    "Proceso en Curso",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                    );

                if (resultado == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }
    }
}
