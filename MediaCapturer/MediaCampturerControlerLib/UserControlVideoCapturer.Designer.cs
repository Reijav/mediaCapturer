namespace MediaCampturerControlerLib
{
    partial class UserControlVideoCapturer
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            CerrarWebCam();

            if (reader != null)
            {
                reader.Close();
                reader.Dispose();
            }


            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserControlVideoCapturer));
            this.contextMenuStripEliminar = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.eliminarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.obtenerFotoDeVideoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.obtenerFotoDeVideoExternoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imageListCaptured = new System.Windows.Forms.ImageList(this.components);
            this.imageListIconos = new System.Windows.Forms.ImageList(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxDispositivos = new System.Windows.Forms.ComboBox();
            this.timerRecording = new System.Windows.Forms.Timer(this.components);
            this.imageListVideos = new System.Windows.Forms.ImageList(this.components);
            this.comboBoxCapabilitis = new System.Windows.Forms.ComboBox();
            this.comboBoxInputs = new System.Windows.Forms.ComboBox();
            this.labelInput = new System.Windows.Forms.Label();
            this.labelCalidad = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelCntImgVideos = new System.Windows.Forms.Label();
            this.listViewIamgenesVideos = new System.Windows.Forms.ListView();
            this.listViewImages = new System.Windows.Forms.ListView();
            this.videoSourcePlayerCamera = new Accord.Controls.VideoSourcePlayer();
            this.labelTiempoGrabacion = new System.Windows.Forms.Label();
            this.openFileDialogImagen = new System.Windows.Forms.OpenFileDialog();
            this.timerPlaying = new System.Windows.Forms.Timer(this.components);
            this.buttonMinimizar = new System.Windows.Forms.Button();
            this.buttonAgregarDesdeArchivo = new System.Windows.Forms.Button();
            this.buttonGrabar = new System.Windows.Forms.Button();
            this.buttonCapturarImg = new System.Windows.Forms.Button();
            this.buttonObtenerVideo = new System.Windows.Forms.Button();
            this.LabelCantidadImagenes = new System.Windows.Forms.Label();
            this.buttonProperties = new System.Windows.Forms.Button();
            this.buttonMaximizar = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBoxProgress = new System.Windows.Forms.PictureBox();
            this.contextMenuStripEliminar.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProgress)).BeginInit();
            this.SuspendLayout();
            // 
            // contextMenuStripEliminar
            // 
            this.contextMenuStripEliminar.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStripEliminar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.eliminarToolStripMenuItem,
            this.obtenerFotoDeVideoToolStripMenuItem,
            this.obtenerFotoDeVideoExternoToolStripMenuItem});
            this.contextMenuStripEliminar.Name = "contextMenuStripEliminar";
            this.contextMenuStripEliminar.Size = new System.Drawing.Size(285, 76);
            this.contextMenuStripEliminar.Text = "Eliminar";
            // 
            // eliminarToolStripMenuItem
            // 
            this.eliminarToolStripMenuItem.Name = "eliminarToolStripMenuItem";
            this.eliminarToolStripMenuItem.Size = new System.Drawing.Size(284, 24);
            this.eliminarToolStripMenuItem.Text = "Eliminar";
            this.eliminarToolStripMenuItem.Click += new System.EventHandler(this.eliminarToolStripMenuItem_Click);
            // 
            // obtenerFotoDeVideoToolStripMenuItem
            // 
            this.obtenerFotoDeVideoToolStripMenuItem.Name = "obtenerFotoDeVideoToolStripMenuItem";
            this.obtenerFotoDeVideoToolStripMenuItem.Size = new System.Drawing.Size(284, 24);
            this.obtenerFotoDeVideoToolStripMenuItem.Text = "Obtener Foto de Video";
            this.obtenerFotoDeVideoToolStripMenuItem.Click += new System.EventHandler(this.obtenerFotoDeVideoToolStripMenuItem_Click);
            // 
            // obtenerFotoDeVideoExternoToolStripMenuItem
            // 
            this.obtenerFotoDeVideoExternoToolStripMenuItem.Name = "obtenerFotoDeVideoExternoToolStripMenuItem";
            this.obtenerFotoDeVideoExternoToolStripMenuItem.Size = new System.Drawing.Size(284, 24);
            this.obtenerFotoDeVideoExternoToolStripMenuItem.Text = "Obtener Foto de Video Externo";
            this.obtenerFotoDeVideoExternoToolStripMenuItem.Click += new System.EventHandler(this.obtenerFotoDeVideoExternoToolStripMenuItem_Click);
            // 
            // imageListCaptured
            // 
            this.imageListCaptured.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageListCaptured.ImageSize = new System.Drawing.Size(140, 110);
            this.imageListCaptured.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // imageListIconos
            // 
            this.imageListIconos.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListIconos.ImageStream")));
            this.imageListIconos.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListIconos.Images.SetKeyName(0, "icons8-stop-24.png");
            this.imageListIconos.Images.SetKeyName(1, "icons8-record-48.png");
            this.imageListIconos.Images.SetKeyName(2, "icons8-screenshot-50 (1).png");
            this.imageListIconos.Images.SetKeyName(3, "desconectar.png");
            this.imageListIconos.Images.SetKeyName(4, "connect.png");
            this.imageListIconos.Images.SetKeyName(5, "icons8-stop-48 (1).png");
            this.imageListIconos.Images.SetKeyName(6, "icons8-stop-64.png");
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(17, 17);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 17);
            this.label1.TabIndex = 10;
            this.label1.Text = "Dispositivos Video";
            // 
            // comboBoxDispositivos
            // 
            this.comboBoxDispositivos.FormattingEnabled = true;
            this.comboBoxDispositivos.Location = new System.Drawing.Point(173, 16);
            this.comboBoxDispositivos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxDispositivos.Name = "comboBoxDispositivos";
            this.comboBoxDispositivos.Size = new System.Drawing.Size(324, 24);
            this.comboBoxDispositivos.TabIndex = 9;
            this.comboBoxDispositivos.SelectedIndexChanged += new System.EventHandler(this.comboBoxDispositivos_SelectedIndexChanged);
            // 
            // timerRecording
            // 
            this.timerRecording.Interval = 200;
            this.timerRecording.Tick += new System.EventHandler(this.timerRecording_Tick);
            // 
            // imageListVideos
            // 
            this.imageListVideos.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageListVideos.ImageSize = new System.Drawing.Size(80, 60);
            this.imageListVideos.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // comboBoxCapabilitis
            // 
            this.comboBoxCapabilitis.FormattingEnabled = true;
            this.comboBoxCapabilitis.Location = new System.Drawing.Point(875, 15);
            this.comboBoxCapabilitis.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxCapabilitis.Name = "comboBoxCapabilitis";
            this.comboBoxCapabilitis.Size = new System.Drawing.Size(360, 24);
            this.comboBoxCapabilitis.TabIndex = 16;
            // 
            // comboBoxInputs
            // 
            this.comboBoxInputs.FormattingEnabled = true;
            this.comboBoxInputs.Location = new System.Drawing.Point(579, 14);
            this.comboBoxInputs.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBoxInputs.Name = "comboBoxInputs";
            this.comboBoxInputs.Size = new System.Drawing.Size(200, 24);
            this.comboBoxInputs.TabIndex = 17;
            // 
            // labelInput
            // 
            this.labelInput.AutoSize = true;
            this.labelInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelInput.Location = new System.Drawing.Point(512, 18);
            this.labelInput.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelInput.Name = "labelInput";
            this.labelInput.Size = new System.Drawing.Size(52, 17);
            this.labelInput.TabIndex = 18;
            this.labelInput.Text = "Inputs";
            // 
            // labelCalidad
            // 
            this.labelCalidad.AutoSize = true;
            this.labelCalidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCalidad.Location = new System.Drawing.Point(797, 18);
            this.labelCalidad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelCalidad.Name = "labelCalidad";
            this.labelCalidad.Size = new System.Drawing.Size(67, 17);
            this.labelCalidad.TabIndex = 19;
            this.labelCalidad.Text = "Formato";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.AutoScroll = true;
            this.panel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.panel1.Controls.Add(this.labelCntImgVideos);
            this.panel1.Controls.Add(this.listViewIamgenesVideos);
            this.panel1.Controls.Add(this.listViewImages);
            this.panel1.Controls.Add(this.videoSourcePlayerCamera);
            this.panel1.Location = new System.Drawing.Point(0, 176);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.MinimumSize = new System.Drawing.Size(800, 386);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1592, 785);
            this.panel1.TabIndex = 20;
            // 
            // labelCntImgVideos
            // 
            this.labelCntImgVideos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelCntImgVideos.AutoSize = true;
            this.labelCntImgVideos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCntImgVideos.Location = new System.Drawing.Point(1129, 598);
            this.labelCntImgVideos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelCntImgVideos.Name = "labelCntImgVideos";
            this.labelCntImgVideos.Size = new System.Drawing.Size(17, 17);
            this.labelCntImgVideos.TabIndex = 24;
            this.labelCntImgVideos.Text = "0";
            // 
            // listViewIamgenesVideos
            // 
            this.listViewIamgenesVideos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewIamgenesVideos.ContextMenuStrip = this.contextMenuStripEliminar;
            this.listViewIamgenesVideos.HideSelection = false;
            this.listViewIamgenesVideos.LargeImageList = this.imageListVideos;
            this.listViewIamgenesVideos.Location = new System.Drawing.Point(16, 617);
            this.listViewIamgenesVideos.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listViewIamgenesVideos.MinimumSize = new System.Drawing.Size(425, 148);
            this.listViewIamgenesVideos.Name = "listViewIamgenesVideos";
            this.listViewIamgenesVideos.Size = new System.Drawing.Size(1131, 148);
            this.listViewIamgenesVideos.SmallImageList = this.imageListVideos;
            this.listViewIamgenesVideos.Sorting = System.Windows.Forms.SortOrder.Descending;
            this.listViewIamgenesVideos.TabIndex = 18;
            this.listViewIamgenesVideos.UseCompatibleStateImageBehavior = false;
            this.listViewIamgenesVideos.Click += new System.EventHandler(this.listViewIamgenesVideos_SelectedIndexChanged);
            this.listViewIamgenesVideos.DoubleClick += new System.EventHandler(this.listViewIamgenesVideos_DoubleClick);
            this.listViewIamgenesVideos.MouseEnter += new System.EventHandler(this.listViewIamgenesVideos_MouseEnter);
            // 
            // listViewImages
            // 
            this.listViewImages.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewImages.ContextMenuStrip = this.contextMenuStripEliminar;
            this.listViewImages.HideSelection = false;
            this.listViewImages.LargeImageList = this.imageListCaptured;
            this.listViewImages.Location = new System.Drawing.Point(1160, 5);
            this.listViewImages.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listViewImages.MinimumSize = new System.Drawing.Size(132, 442);
            this.listViewImages.Name = "listViewImages";
            this.listViewImages.Size = new System.Drawing.Size(413, 760);
            this.listViewImages.SmallImageList = this.imageListCaptured;
            this.listViewImages.Sorting = System.Windows.Forms.SortOrder.Descending;
            this.listViewImages.TabIndex = 17;
            this.listViewImages.UseCompatibleStateImageBehavior = false;
            this.listViewImages.Click += new System.EventHandler(this.listViewImages_Click);
            this.listViewImages.DoubleClick += new System.EventHandler(this.listViewImages_DoubleClick);
            this.listViewImages.MouseEnter += new System.EventHandler(this.listViewImages_MouseEnter);
            // 
            // videoSourcePlayerCamera
            // 
            this.videoSourcePlayerCamera.KeepAspectRatio = true;
            this.videoSourcePlayerCamera.Location = new System.Drawing.Point(16, 5);
            this.videoSourcePlayerCamera.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.videoSourcePlayerCamera.Name = "videoSourcePlayerCamera";
            this.videoSourcePlayerCamera.Size = new System.Drawing.Size(1132, 590);
            this.videoSourcePlayerCamera.TabIndex = 25;
            this.videoSourcePlayerCamera.Text = "videoSourcePlayer1";
            this.videoSourcePlayerCamera.VideoSource = null;
            // 
            // labelTiempoGrabacion
            // 
            this.labelTiempoGrabacion.AutoSize = true;
            this.labelTiempoGrabacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTiempoGrabacion.Location = new System.Drawing.Point(416, 95);
            this.labelTiempoGrabacion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTiempoGrabacion.Name = "labelTiempoGrabacion";
            this.labelTiempoGrabacion.Size = new System.Drawing.Size(120, 31);
            this.labelTiempoGrabacion.TabIndex = 21;
            this.labelTiempoGrabacion.Text = "00:00:00";
            // 
            // openFileDialogImagen
            // 
            this.openFileDialogImagen.FileName = "openFileDialog1";
            // 
            // timerPlaying
            // 
            this.timerPlaying.Interval = 30;
            // 
            // buttonMinimizar
            // 
            this.buttonMinimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonMinimizar.Image = global::MediaCampturerControlerLib.Properties.Resources.iconfinder_fullscreen_exit_326649;
            this.buttonMinimizar.Location = new System.Drawing.Point(1533, 11);
            this.buttonMinimizar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonMinimizar.Name = "buttonMinimizar";
            this.buttonMinimizar.Size = new System.Drawing.Size(41, 33);
            this.buttonMinimizar.TabIndex = 20;
            this.buttonMinimizar.UseVisualStyleBackColor = true;
            this.buttonMinimizar.Click += new System.EventHandler(this.buttonMinimizar_Click);
            // 
            // buttonAgregarDesdeArchivo
            // 
            this.buttonAgregarDesdeArchivo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonAgregarDesdeArchivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAgregarDesdeArchivo.Image = ((System.Drawing.Image)(resources.GetObject("buttonAgregarDesdeArchivo.Image")));
            this.buttonAgregarDesdeArchivo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonAgregarDesdeArchivo.Location = new System.Drawing.Point(1331, 52);
            this.buttonAgregarDesdeArchivo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonAgregarDesdeArchivo.Name = "buttonAgregarDesdeArchivo";
            this.buttonAgregarDesdeArchivo.Padding = new System.Windows.Forms.Padding(27, 0, 27, 0);
            this.buttonAgregarDesdeArchivo.Size = new System.Drawing.Size(240, 97);
            this.buttonAgregarDesdeArchivo.TabIndex = 22;
            this.buttonAgregarDesdeArchivo.Text = "Agregar Foto";
            this.buttonAgregarDesdeArchivo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonAgregarDesdeArchivo.UseVisualStyleBackColor = true;
            this.buttonAgregarDesdeArchivo.Click += new System.EventHandler(this.buttonAgregarDesdeArchivo_Click);
            // 
            // buttonGrabar
            // 
            this.buttonGrabar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonGrabar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonGrabar.ImageIndex = 1;
            this.buttonGrabar.ImageList = this.imageListIconos;
            this.buttonGrabar.Location = new System.Drawing.Point(605, 49);
            this.buttonGrabar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonGrabar.Name = "buttonGrabar";
            this.buttonGrabar.Padding = new System.Windows.Forms.Padding(27, 0, 27, 0);
            this.buttonGrabar.Size = new System.Drawing.Size(264, 97);
            this.buttonGrabar.TabIndex = 13;
            this.buttonGrabar.Text = "Grabar Video";
            this.buttonGrabar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonGrabar.UseVisualStyleBackColor = true;
            this.buttonGrabar.Click += new System.EventHandler(this.buttonGrabarVideo_Click);
            // 
            // buttonCapturarImg
            // 
            this.buttonCapturarImg.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCapturarImg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCapturarImg.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonCapturarImg.ImageIndex = 2;
            this.buttonCapturarImg.ImageList = this.imageListIconos;
            this.buttonCapturarImg.Location = new System.Drawing.Point(1048, 50);
            this.buttonCapturarImg.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonCapturarImg.Name = "buttonCapturarImg";
            this.buttonCapturarImg.Padding = new System.Windows.Forms.Padding(27, 0, 27, 0);
            this.buttonCapturarImg.Size = new System.Drawing.Size(275, 97);
            this.buttonCapturarImg.TabIndex = 12;
            this.buttonCapturarImg.Text = "Capturar Imagen";
            this.buttonCapturarImg.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonCapturarImg.UseVisualStyleBackColor = true;
            this.buttonCapturarImg.Click += new System.EventHandler(this.buttonCapturarImg_Click_1);
            // 
            // buttonObtenerVideo
            // 
            this.buttonObtenerVideo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonObtenerVideo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonObtenerVideo.ImageIndex = 3;
            this.buttonObtenerVideo.ImageList = this.imageListIconos;
            this.buttonObtenerVideo.Location = new System.Drawing.Point(16, 49);
            this.buttonObtenerVideo.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonObtenerVideo.Name = "buttonObtenerVideo";
            this.buttonObtenerVideo.Padding = new System.Windows.Forms.Padding(27, 0, 27, 0);
            this.buttonObtenerVideo.Size = new System.Drawing.Size(344, 97);
            this.buttonObtenerVideo.TabIndex = 11;
            this.buttonObtenerVideo.Text = "Conectar Con Dispositivo";
            this.buttonObtenerVideo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonObtenerVideo.UseVisualStyleBackColor = true;
            this.buttonObtenerVideo.Click += new System.EventHandler(this.buttonConectarDispositivo_Click);
            // 
            // LabelCantidadImagenes
            // 
            this.LabelCantidadImagenes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LabelCantidadImagenes.AutoSize = true;
            this.LabelCantidadImagenes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelCantidadImagenes.Location = new System.Drawing.Point(1552, 156);
            this.LabelCantidadImagenes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelCantidadImagenes.Name = "LabelCantidadImagenes";
            this.LabelCantidadImagenes.Size = new System.Drawing.Size(17, 17);
            this.LabelCantidadImagenes.TabIndex = 23;
            this.LabelCantidadImagenes.Text = "0";
            // 
            // buttonProperties
            // 
            this.buttonProperties.Location = new System.Drawing.Point(397, 50);
            this.buttonProperties.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonProperties.Name = "buttonProperties";
            this.buttonProperties.Size = new System.Drawing.Size(100, 28);
            this.buttonProperties.TabIndex = 24;
            this.buttonProperties.Text = "button1";
            this.buttonProperties.UseVisualStyleBackColor = true;
            this.buttonProperties.Visible = false;
            this.buttonProperties.Click += new System.EventHandler(this.buttonProperties_Click);
            // 
            // buttonMaximizar
            // 
            this.buttonMaximizar.Image = global::MediaCampturerControlerLib.Properties.Resources.iconfinder_fullscreen_expand_maximize_full_screen_3994367;
            this.buttonMaximizar.Location = new System.Drawing.Point(1468, 11);
            this.buttonMaximizar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonMaximizar.Name = "buttonMaximizar";
            this.buttonMaximizar.Size = new System.Drawing.Size(41, 33);
            this.buttonMaximizar.TabIndex = 26;
            this.buttonMaximizar.UseVisualStyleBackColor = true;
            this.buttonMaximizar.Click += new System.EventHandler(this.buttonMaximizar_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(905, 95);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 16);
            this.label2.TabIndex = 27;
            this.label2.Text = "labelJP";
            this.label2.Visible = false;
            // 
            // pictureBoxProgress
            // 
            this.pictureBoxProgress.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pictureBoxProgress.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxProgress.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxProgress.Image")));
            this.pictureBoxProgress.Location = new System.Drawing.Point(671, 369);
            this.pictureBoxProgress.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pictureBoxProgress.Name = "pictureBoxProgress";
            this.pictureBoxProgress.Size = new System.Drawing.Size(251, 226);
            this.pictureBoxProgress.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxProgress.TabIndex = 28;
            this.pictureBoxProgress.TabStop = false;
            this.pictureBoxProgress.Visible = false;
            // 
            // UserControlVideoCapturer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pictureBoxProgress);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonMaximizar);
            this.Controls.Add(this.buttonProperties);
            this.Controls.Add(this.LabelCantidadImagenes);
            this.Controls.Add(this.buttonMinimizar);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.buttonAgregarDesdeArchivo);
            this.Controls.Add(this.labelTiempoGrabacion);
            this.Controls.Add(this.labelCalidad);
            this.Controls.Add(this.labelInput);
            this.Controls.Add(this.comboBoxInputs);
            this.Controls.Add(this.comboBoxCapabilitis);
            this.Controls.Add(this.buttonGrabar);
            this.Controls.Add(this.buttonCapturarImg);
            this.Controls.Add(this.buttonObtenerVideo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBoxDispositivos);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "UserControlVideoCapturer";
            this.Size = new System.Drawing.Size(1592, 965);
            this.Load += new System.EventHandler(this.UserControlVideoCapturer_Load);
            this.SizeChanged += new System.EventHandler(this.UserControlVideoCapturer_SizeChanged);
            this.contextMenuStripEliminar.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxProgress)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button buttonGrabar;
        private System.Windows.Forms.Button buttonCapturarImg;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBoxDispositivos;
        private System.Windows.Forms.ImageList imageListCaptured;
        private System.Windows.Forms.ImageList imageListIconos;
        private System.Windows.Forms.Timer timerRecording;
        private System.Windows.Forms.ImageList imageListVideos;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripEliminar;
        private System.Windows.Forms.ToolStripMenuItem eliminarToolStripMenuItem;
        private System.Windows.Forms.ComboBox comboBoxCapabilitis;
        private System.Windows.Forms.ComboBox comboBoxInputs;
        private System.Windows.Forms.Label labelInput;
        private System.Windows.Forms.Label labelCalidad;
        private System.Windows.Forms.ListView listViewIamgenesVideos;
        private System.Windows.Forms.ListView listViewImages;
        public System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelTiempoGrabacion;
        private System.Windows.Forms.Button buttonAgregarDesdeArchivo;
        private System.Windows.Forms.OpenFileDialog openFileDialogImagen;
        private System.Windows.Forms.Button buttonMinimizar;
        private System.Windows.Forms.ToolStripMenuItem obtenerFotoDeVideoToolStripMenuItem;
        public System.Windows.Forms.Timer timerPlaying;
        private System.Windows.Forms.Label LabelCantidadImagenes;
        private System.Windows.Forms.Label labelCntImgVideos;
        public System.Windows.Forms.Button buttonObtenerVideo;
        private System.Windows.Forms.Button buttonProperties;
        public Accord.Controls.VideoSourcePlayer videoSourcePlayerCamera;
        private System.Windows.Forms.Button buttonMaximizar;
        private System.Windows.Forms.ToolStripMenuItem obtenerFotoDeVideoExternoToolStripMenuItem;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBoxProgress;
    }
}
