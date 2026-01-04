namespace conversorArchivos
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label2 = new Label();
            label1 = new Label();
            panel2 = new Panel();
            label5 = new Label();
            panel4 = new Panel();
            panel5 = new Panel();
            panel10 = new Panel();
            txtRegistroErrores = new TextBox();
            label7 = new Label();
            panel9 = new Panel();
            lblEstadoProceso = new Label();
            prBrEstadoProcesado = new ProgressBar();
            panel8 = new Panel();
            btnPausar = new Button();
            btnAbrirCarpeta = new Button();
            btnIniciar = new Button();
            panel6 = new Panel();
            panel7 = new Panel();
            label6 = new Label();
            lblPorcentaje = new Label();
            trackBar1 = new TrackBar();
            checkBox1 = new CheckBox();
            comboBox1 = new ComboBox();
            panel3 = new Panel();
            btnSeleccionarCarpeta = new Button();
            txtRutaFolder = new TextBox();
            label4 = new Label();
            label3 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel5.SuspendLayout();
            panel10.SuspendLayout();
            panel9.SuspendLayout();
            panel8.SuspendLayout();
            panel6.SuspendLayout();
            panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(943, 60);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(4, 34);
            label2.Name = "label2";
            label2.Size = new Size(388, 20);
            label2.TabIndex = 1;
            label2.Text = "Reduce y convierte imágenes por lotes sin perder calidad";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ControlDark;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(3, 3);
            label1.Name = "label1";
            label1.Padding = new Padding(10, 0, 0, 0);
            label1.Size = new Size(299, 31);
            label1.TabIndex = 0;
            label1.Text = "Optimizador de Imagenes";
            // 
            // panel2
            // 
            panel2.Controls.Add(label5);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 60);
            panel2.Name = "panel2";
            panel2.Size = new Size(220, 491);
            panel2.TabIndex = 1;
            // 
            // label5
            // 
            label5.BackColor = SystemColors.Control;
            label5.Dock = DockStyle.Top;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.DarkGray;
            label5.Location = new Point(0, 0);
            label5.Name = "label5";
            label5.Size = new Size(220, 30);
            label5.TabIndex = 0;
            label5.Text = "Opciones";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel4
            // 
            panel4.Dock = DockStyle.Bottom;
            panel4.Location = new Point(220, 511);
            panel4.Name = "panel4";
            panel4.Size = new Size(723, 40);
            panel4.TabIndex = 3;
            // 
            // panel5
            // 
            panel5.Controls.Add(panel10);
            panel5.Controls.Add(panel9);
            panel5.Controls.Add(panel8);
            panel5.Controls.Add(panel6);
            panel5.Controls.Add(panel3);
            panel5.Controls.Add(label4);
            panel5.Controls.Add(label3);
            panel5.Dock = DockStyle.Fill;
            panel5.Location = new Point(220, 60);
            panel5.Name = "panel5";
            panel5.Size = new Size(723, 451);
            panel5.TabIndex = 4;
            // 
            // panel10
            // 
            panel10.Controls.Add(txtRegistroErrores);
            panel10.Controls.Add(label7);
            panel10.Dock = DockStyle.Top;
            panel10.Location = new Point(0, 261);
            panel10.Name = "panel10";
            panel10.Size = new Size(473, 125);
            panel10.TabIndex = 11;
            panel10.Visible = false;
            // 
            // txtRegistroErrores
            // 
            txtRegistroErrores.Dock = DockStyle.Top;
            txtRegistroErrores.Location = new Point(0, 40);
            txtRegistroErrores.Multiline = true;
            txtRegistroErrores.Name = "txtRegistroErrores";
            txtRegistroErrores.ReadOnly = true;
            txtRegistroErrores.ScrollBars = ScrollBars.Vertical;
            txtRegistroErrores.Size = new Size(473, 85);
            txtRegistroErrores.TabIndex = 3;
            txtRegistroErrores.WordWrap = false;
            // 
            // label7
            // 
            label7.BackColor = SystemColors.Control;
            label7.Dock = DockStyle.Top;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DarkGray;
            label7.Location = new Point(0, 0);
            label7.Name = "label7";
            label7.Size = new Size(473, 40);
            label7.TabIndex = 1;
            label7.Text = "Registro de Errores";
            label7.TextAlign = ContentAlignment.TopCenter;
            // 
            // panel9
            // 
            panel9.Controls.Add(lblEstadoProceso);
            panel9.Controls.Add(prBrEstadoProcesado);
            panel9.Dock = DockStyle.Bottom;
            panel9.Location = new Point(0, 386);
            panel9.Name = "panel9";
            panel9.Size = new Size(473, 65);
            panel9.TabIndex = 10;
            // 
            // lblEstadoProceso
            // 
            lblEstadoProceso.AutoSize = true;
            lblEstadoProceso.Location = new Point(3, 6);
            lblEstadoProceso.Name = "lblEstadoProceso";
            lblEstadoProceso.Padding = new Padding(5, 0, 0, 0);
            lblEstadoProceso.Size = new Size(196, 20);
            lblEstadoProceso.TabIndex = 0;
            lblEstadoProceso.Text = "Procesando: 0 / 0 imagenes";
            // 
            // prBrEstadoProcesado
            // 
            prBrEstadoProcesado.Location = new Point(0, 27);
            prBrEstadoProcesado.Name = "prBrEstadoProcesado";
            prBrEstadoProcesado.Size = new Size(473, 38);
            prBrEstadoProcesado.TabIndex = 1;
            // 
            // panel8
            // 
            panel8.Controls.Add(btnPausar);
            panel8.Controls.Add(btnAbrirCarpeta);
            panel8.Controls.Add(btnIniciar);
            panel8.Dock = DockStyle.Right;
            panel8.Location = new Point(473, 261);
            panel8.Name = "panel8";
            panel8.Padding = new Padding(5, 0, 15, 0);
            panel8.Size = new Size(250, 190);
            panel8.TabIndex = 9;
            // 
            // btnPausar
            // 
            btnPausar.BackColor = Color.FromArgb(255, 192, 128);
            btnPausar.Dock = DockStyle.Top;
            btnPausar.ForeColor = SystemColors.Desktop;
            btnPausar.Location = new Point(5, 40);
            btnPausar.Name = "btnPausar";
            btnPausar.Size = new Size(230, 40);
            btnPausar.TabIndex = 2;
            btnPausar.Text = "Pausar Proceso";
            btnPausar.UseVisualStyleBackColor = false;
            btnPausar.Visible = false;
            btnPausar.Click += btnPausar_Click;
            // 
            // btnAbrirCarpeta
            // 
            btnAbrirCarpeta.BackColor = Color.DodgerBlue;
            btnAbrirCarpeta.Dock = DockStyle.Bottom;
            btnAbrirCarpeta.ForeColor = SystemColors.Desktop;
            btnAbrirCarpeta.Location = new Point(5, 152);
            btnAbrirCarpeta.Name = "btnAbrirCarpeta";
            btnAbrirCarpeta.Size = new Size(230, 38);
            btnAbrirCarpeta.TabIndex = 1;
            btnAbrirCarpeta.Text = "Abrir Carpeta";
            btnAbrirCarpeta.UseVisualStyleBackColor = false;
            btnAbrirCarpeta.Visible = false;
            btnAbrirCarpeta.Click += btnAbrirCarpeta_Click;
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.LimeGreen;
            btnIniciar.Dock = DockStyle.Top;
            btnIniciar.Enabled = false;
            btnIniciar.ForeColor = SystemColors.Desktop;
            btnIniciar.Location = new Point(5, 0);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(230, 40);
            btnIniciar.TabIndex = 0;
            btnIniciar.Text = "Iniciar Proceso";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_ClickAsync;
            // 
            // panel6
            // 
            panel6.Controls.Add(panel7);
            panel6.Controls.Add(checkBox1);
            panel6.Controls.Add(comboBox1);
            panel6.Dock = DockStyle.Top;
            panel6.Location = new Point(0, 183);
            panel6.Name = "panel6";
            panel6.Size = new Size(723, 78);
            panel6.TabIndex = 8;
            // 
            // panel7
            // 
            panel7.Controls.Add(label6);
            panel7.Controls.Add(lblPorcentaje);
            panel7.Controls.Add(trackBar1);
            panel7.Location = new Point(208, 5);
            panel7.Name = "panel7";
            panel7.Size = new Size(494, 66);
            panel7.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.Desktop;
            label6.Location = new Point(19, 8);
            label6.Name = "label6";
            label6.Size = new Size(197, 20);
            label6.TabIndex = 6;
            label6.Text = "Defina la calidad de imagen";
            // 
            // lblPorcentaje
            // 
            lblPorcentaje.AutoSize = true;
            lblPorcentaje.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPorcentaje.Location = new Point(425, 27);
            lblPorcentaje.Name = "lblPorcentaje";
            lblPorcentaje.Size = new Size(50, 28);
            lblPorcentaje.TabIndex = 5;
            lblPorcentaje.Text = "80%";
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(6, 27);
            trackBar1.Maximum = 100;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(413, 56);
            trackBar1.TabIndex = 4;
            trackBar1.TabStop = false;
            trackBar1.Value = 80;
            trackBar1.Scroll += trackBar1_Scroll_1;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(9, 40);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(172, 24);
            checkBox1.TabIndex = 2;
            checkBox1.Text = "Mantener proporcion";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(9, 6);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(183, 28);
            comboBox1.TabIndex = 0;
            comboBox1.Tag = "";
            comboBox1.Text = "Seleccione formato";
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnSeleccionarCarpeta);
            panel3.Controls.Add(txtRutaFolder);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 139);
            panel3.Name = "panel3";
            panel3.Size = new Size(723, 44);
            panel3.TabIndex = 7;
            // 
            // btnSeleccionarCarpeta
            // 
            btnSeleccionarCarpeta.Location = new Point(7, 3);
            btnSeleccionarCarpeta.Name = "btnSeleccionarCarpeta";
            btnSeleccionarCarpeta.Size = new Size(150, 29);
            btnSeleccionarCarpeta.TabIndex = 4;
            btnSeleccionarCarpeta.Text = "Seleccionar Carpeta";
            btnSeleccionarCarpeta.UseVisualStyleBackColor = true;
            btnSeleccionarCarpeta.Click += btnSeleccionarCarpeta_Click_1;
            // 
            // txtRutaFolder
            // 
            txtRutaFolder.AutoCompleteMode = AutoCompleteMode.Append;
            txtRutaFolder.Location = new Point(170, 5);
            txtRutaFolder.Margin = new Padding(10, 0, 10, 0);
            txtRutaFolder.Name = "txtRutaFolder";
            txtRutaFolder.Size = new Size(534, 27);
            txtRutaFolder.TabIndex = 5;
            // 
            // label4
            // 
            label4.Dock = DockStyle.Top;
            label4.ForeColor = SystemColors.ControlDarkDark;
            label4.Location = new Point(0, 50);
            label4.Name = "label4";
            label4.Padding = new Padding(10, 5, 0, 0);
            label4.Size = new Size(723, 89);
            label4.TabIndex = 3;
            label4.Text = "Pasos para comenzar:\r\n1. Selecciona una carpeta\r\n2. Configura formato y calidad\r\n3. Inicia el proceso";
            // 
            // label3
            // 
            label3.Dock = DockStyle.Top;
            label3.ForeColor = SystemColors.ControlDarkDark;
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Padding = new Padding(10, 10, 0, 0);
            label3.Size = new Size(723, 50);
            label3.TabIndex = 2;
            label3.Text = "Selecciona una carpeta con imágenes, elige el formato y la calidad deseada. La aplicación procesará los archivos de forma segura, mostrando el progreso y evitando perder el proceso ante errores.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(943, 551);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel10.ResumeLayout(false);
            panel10.PerformLayout();
            panel9.ResumeLayout(false);
            panel9.PerformLayout();
            panel8.ResumeLayout(false);
            panel6.ResumeLayout(false);
            panel6.PerformLayout();
            panel7.ResumeLayout(false);
            panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel4;
        private Panel panel5;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label2;
        private Label label5;
        private Panel panel6;
        private CheckBox checkBox1;
        private ComboBox comboBox1;
        private Panel panel3;
        private Button btnSeleccionarCarpeta;
        private TextBox txtRutaFolder;
        private Panel panel7;
        private Label label6;
        private Label lblPorcentaje;
        private TrackBar trackBar1;
        private Panel panel8;
        private Button btnIniciar;
        private Panel panel10;
        private Label label7;
        private Panel panel9;
        private Label lblEstadoProceso;
        private ProgressBar prBrEstadoProcesado;
        private Button btnAbrirCarpeta;
        private TextBox txtRegistroErrores;
        private Button btnPausar;
    }
}
