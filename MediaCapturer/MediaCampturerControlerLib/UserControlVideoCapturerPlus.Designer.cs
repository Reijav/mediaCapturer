namespace MediaCampturerControlerLib
{
    partial class UserControlVideoCapturerPlus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserControlVideoCapturerPlus));
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.comboBoxDispositivos = new System.Windows.Forms.ComboBox();
            this.labelCalidad = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.comboBoxInputs = new System.Windows.Forms.ComboBox();
            this.labelInput = new System.Windows.Forms.Label();
            this.comboBoxCapabilitis = new System.Windows.Forms.ComboBox();
            this.buttonMaximizar = new System.Windows.Forms.Button();
            this.buttonMinimizar = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.buttonObtenerVideo = new System.Windows.Forms.Button();
            this.imageListIconos = new System.Windows.Forms.ImageList(this.components);
            this.labelTiempoGrabacion = new System.Windows.Forms.Label();
            this.buttonGrabar = new System.Windows.Forms.Button();
            this.imageListIcons = new System.Windows.Forms.ImageList(this.components);
            this.buttonAgregarDesdeArchivo = new System.Windows.Forms.Button();
            this.buttonCapturarImg = new System.Windows.Forms.Button();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.videoSourcePlayerCamera = new Accord.Controls.VideoSourcePlayer();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.listViewImages = new System.Windows.Forms.ListView();
            this.contextMenuStripEliminar = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.eliminarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.obtenerFotoDeVideoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.obtenerFotoDeVideoExternoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.imageListCaptured = new System.Windows.Forms.ImageList(this.components);
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.listViewIamgenesVideos = new System.Windows.Forms.ListView();
            this.imageListVideos = new System.Windows.Forms.ImageList(this.components);
            this.timerRecording = new System.Windows.Forms.Timer(this.components);
            this.openFileDialogImagen = new System.Windows.Forms.OpenFileDialog();
            this.timerPlaying = new System.Windows.Forms.Timer(this.components);
            this.labelCntImgVideos = new System.Windows.Forms.Label();
            this.LabelCantidadImagenes = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.contextMenuStripEliminar.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 6;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31.32076F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68.67924F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 72F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 391F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 491F));
            this.tableLayoutPanel1.Controls.Add(this.comboBoxDispositivos, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelCalidad, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.comboBoxInputs, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.labelInput, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.comboBoxCapabilitis, 5, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(5, 22);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1741, 44);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // comboBoxDispositivos
            // 
            this.comboBoxDispositivos.FormattingEnabled = true;
            this.comboBoxDispositivos.Location = new System.Drawing.Point(221, 4);
            this.comboBoxDispositivos.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxDispositivos.Name = "comboBoxDispositivos";
            this.comboBoxDispositivos.Size = new System.Drawing.Size(233, 24);
            this.comboBoxDispositivos.TabIndex = 20;
            this.comboBoxDispositivos.SelectedIndexChanged += new System.EventHandler(this.comboBoxDispositivos_SelectedIndexChanged);
            // 
            // labelCalidad
            // 
            this.labelCalidad.AutoSize = true;
            this.labelCalidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCalidad.Location = new System.Drawing.Point(1161, 0);
            this.labelCalidad.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelCalidad.Name = "labelCalidad";
            this.labelCalidad.Size = new System.Drawing.Size(67, 17);
            this.labelCalidad.TabIndex = 25;
            this.labelCalidad.Text = "Formato";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(4, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 17);
            this.label1.TabIndex = 21;
            this.label1.Text = "Dispositivos";
            // 
            // comboBoxInputs
            // 
            this.comboBoxInputs.FormattingEnabled = true;
            this.comboBoxInputs.Location = new System.Drawing.Point(770, 4);
            this.comboBoxInputs.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxInputs.Name = "comboBoxInputs";
            this.comboBoxInputs.Size = new System.Drawing.Size(200, 24);
            this.comboBoxInputs.TabIndex = 23;
            // 
            // labelInput
            // 
            this.labelInput.AutoSize = true;
            this.labelInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelInput.Location = new System.Drawing.Point(698, 0);
            this.labelInput.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelInput.Name = "labelInput";
            this.labelInput.Size = new System.Drawing.Size(52, 17);
            this.labelInput.TabIndex = 24;
            this.labelInput.Text = "Inputs";
            // 
            // comboBoxCapabilitis
            // 
            this.comboBoxCapabilitis.FormattingEnabled = true;
            this.comboBoxCapabilitis.Location = new System.Drawing.Point(1253, 4);
            this.comboBoxCapabilitis.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxCapabilitis.Name = "comboBoxCapabilitis";
            this.comboBoxCapabilitis.Size = new System.Drawing.Size(360, 24);
            this.comboBoxCapabilitis.TabIndex = 22;
            // 
            // buttonMaximizar
            // 
            this.buttonMaximizar.Image = global::MediaCampturerControlerLib.Properties.Resources.iconfinder_fullscreen_expand_maximize_full_screen_3994367;
            this.buttonMaximizar.Location = new System.Drawing.Point(1333, 4);
            this.buttonMaximizar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonMaximizar.Name = "buttonMaximizar";
            this.buttonMaximizar.Size = new System.Drawing.Size(41, 33);
            this.buttonMaximizar.TabIndex = 28;
            this.buttonMaximizar.UseVisualStyleBackColor = true;
            this.buttonMaximizar.Click += new System.EventHandler(this.buttonMaximizar_Click);
            // 
            // buttonMinimizar
            // 
            this.buttonMinimizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonMinimizar.Image = global::MediaCampturerControlerLib.Properties.Resources.iconfinder_fullscreen_exit_326649;
            this.buttonMinimizar.Location = new System.Drawing.Point(1392, 890);
            this.buttonMinimizar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonMinimizar.Name = "buttonMinimizar";
            this.buttonMinimizar.Size = new System.Drawing.Size(41, 33);
            this.buttonMinimizar.TabIndex = 27;
            this.buttonMinimizar.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 5;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 675F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 251F));
            this.tableLayoutPanel2.Controls.Add(this.buttonObtenerVideo, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.labelTiempoGrabacion, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.buttonGrabar, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.buttonAgregarDesdeArchivo, 4, 0);
            this.tableLayoutPanel2.Controls.Add(this.buttonCapturarImg, 3, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(5, 74);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1741, 108);
            this.tableLayoutPanel2.TabIndex = 29;
            // 
            // buttonObtenerVideo
            // 
            this.buttonObtenerVideo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonObtenerVideo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonObtenerVideo.ImageIndex = 3;
            this.buttonObtenerVideo.ImageList = this.imageListIconos;
            this.buttonObtenerVideo.Location = new System.Drawing.Point(4, 4);
            this.buttonObtenerVideo.Margin = new System.Windows.Forms.Padding(4);
            this.buttonObtenerVideo.Name = "buttonObtenerVideo";
            this.buttonObtenerVideo.Padding = new System.Windows.Forms.Padding(27, 0, 27, 0);
            this.buttonObtenerVideo.Size = new System.Drawing.Size(325, 97);
            this.buttonObtenerVideo.TabIndex = 12;
            this.buttonObtenerVideo.Text = "Conectar Con Dispositivo";
            this.buttonObtenerVideo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonObtenerVideo.UseVisualStyleBackColor = true;
            this.buttonObtenerVideo.Click += new System.EventHandler(this.buttonConectarDispositivo_Click);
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
            // labelTiempoGrabacion
            // 
            this.labelTiempoGrabacion.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.labelTiempoGrabacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTiempoGrabacion.Location = new System.Drawing.Point(367, 35);
            this.labelTiempoGrabacion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTiempoGrabacion.Name = "labelTiempoGrabacion";
            this.labelTiempoGrabacion.Size = new System.Drawing.Size(131, 38);
            this.labelTiempoGrabacion.TabIndex = 22;
            this.labelTiempoGrabacion.Text = "00:00:00";
            // 
            // buttonGrabar
            // 
            this.buttonGrabar.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonGrabar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonGrabar.ImageIndex = 1;
            this.buttonGrabar.ImageList = this.imageListIcons;
            this.buttonGrabar.Location = new System.Drawing.Point(537, 4);
            this.buttonGrabar.Margin = new System.Windows.Forms.Padding(4);
            this.buttonGrabar.Name = "buttonGrabar";
            this.buttonGrabar.Padding = new System.Windows.Forms.Padding(27, 0, 27, 0);
            this.buttonGrabar.Size = new System.Drawing.Size(264, 97);
            this.buttonGrabar.TabIndex = 23;
            this.buttonGrabar.Text = "Grabar Video";
            this.buttonGrabar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonGrabar.UseVisualStyleBackColor = true;
            this.buttonGrabar.Click += new System.EventHandler(this.buttonGrabarVideo_Click);
            // 
            // imageListIcons
            // 
            this.imageListIcons.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListIcons.ImageStream")));
            this.imageListIcons.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListIcons.Images.SetKeyName(0, "icons8-stop-24.png");
            this.imageListIcons.Images.SetKeyName(1, "icons8-record-48.png");
            this.imageListIcons.Images.SetKeyName(2, "icons8-screenshot-50 (1).png");
            this.imageListIcons.Images.SetKeyName(3, "desconectar.png");
            this.imageListIcons.Images.SetKeyName(4, "connect.png");
            this.imageListIcons.Images.SetKeyName(5, "icons8-stop-48 (1).png");
            this.imageListIcons.Images.SetKeyName(6, "icons8-stop-64.png");
            // 
            // buttonAgregarDesdeArchivo
            // 
            this.buttonAgregarDesdeArchivo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonAgregarDesdeArchivo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAgregarDesdeArchivo.Image = ((System.Drawing.Image)(resources.GetObject("buttonAgregarDesdeArchivo.Image")));
            this.buttonAgregarDesdeArchivo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonAgregarDesdeArchivo.Location = new System.Drawing.Point(1498, 4);
            this.buttonAgregarDesdeArchivo.Margin = new System.Windows.Forms.Padding(4);
            this.buttonAgregarDesdeArchivo.Name = "buttonAgregarDesdeArchivo";
            this.buttonAgregarDesdeArchivo.Padding = new System.Windows.Forms.Padding(27, 0, 27, 0);
            this.buttonAgregarDesdeArchivo.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.buttonAgregarDesdeArchivo.Size = new System.Drawing.Size(240, 97);
            this.buttonAgregarDesdeArchivo.TabIndex = 25;
            this.buttonAgregarDesdeArchivo.Text = "Agregar Foto";
            this.buttonAgregarDesdeArchivo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonAgregarDesdeArchivo.UseVisualStyleBackColor = true;
            // 
            // buttonCapturarImg
            // 
            this.buttonCapturarImg.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCapturarImg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonCapturarImg.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buttonCapturarImg.ImageIndex = 2;
            this.buttonCapturarImg.ImageList = this.imageListIconos;
            this.buttonCapturarImg.Location = new System.Drawing.Point(1212, 4);
            this.buttonCapturarImg.Margin = new System.Windows.Forms.Padding(4);
            this.buttonCapturarImg.Name = "buttonCapturarImg";
            this.buttonCapturarImg.Padding = new System.Windows.Forms.Padding(27, 0, 27, 0);
            this.buttonCapturarImg.Size = new System.Drawing.Size(275, 97);
            this.buttonCapturarImg.TabIndex = 24;
            this.buttonCapturarImg.Text = "Capturar Imagen";
            this.buttonCapturarImg.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.buttonCapturarImg.UseVisualStyleBackColor = true;
            this.buttonCapturarImg.Click += new System.EventHandler(this.buttonCapturarImg_Click_1);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 159F));
            this.tableLayoutPanel3.Controls.Add(this.videoSourcePlayerCamera, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.buttonMaximizar, 1, 0);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(4, 190);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(1488, 455);
            this.tableLayoutPanel3.TabIndex = 30;
            // 
            // videoSourcePlayerCamera
            // 
            this.videoSourcePlayerCamera.AutoSizeControl = true;
            this.videoSourcePlayerCamera.CausesValidation = false;
            this.videoSourcePlayerCamera.Location = new System.Drawing.Point(4, 4);
            this.videoSourcePlayerCamera.Margin = new System.Windows.Forms.Padding(4);
            this.videoSourcePlayerCamera.Name = "videoSourcePlayerCamera";
            this.videoSourcePlayerCamera.Size = new System.Drawing.Size(322, 242);
            this.videoSourcePlayerCamera.TabIndex = 0;
            this.videoSourcePlayerCamera.Text = "videoSourcePlayer1";
            this.videoSourcePlayerCamera.VideoSource = null;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel4.ColumnCount = 1;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Controls.Add(this.listViewImages, 0, 0);
            this.tableLayoutPanel4.Location = new System.Drawing.Point(1496, 190);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(253, 644);
            this.tableLayoutPanel4.TabIndex = 31;
            // 
            // listViewImages
            // 
            this.listViewImages.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewImages.ContextMenuStrip = this.contextMenuStripEliminar;
            this.listViewImages.HideSelection = false;
            this.listViewImages.LargeImageList = this.imageListCaptured;
            this.listViewImages.Location = new System.Drawing.Point(5, 4);
            this.listViewImages.Margin = new System.Windows.Forms.Padding(4);
            this.listViewImages.MinimumSize = new System.Drawing.Size(132, 442);
            this.listViewImages.Name = "listViewImages";
            this.listViewImages.Size = new System.Drawing.Size(244, 636);
            this.listViewImages.Sorting = System.Windows.Forms.SortOrder.Descending;
            this.listViewImages.TabIndex = 18;
            this.listViewImages.UseCompatibleStateImageBehavior = false;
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
            // 
            // obtenerFotoDeVideoToolStripMenuItem
            // 
            this.obtenerFotoDeVideoToolStripMenuItem.Name = "obtenerFotoDeVideoToolStripMenuItem";
            this.obtenerFotoDeVideoToolStripMenuItem.Size = new System.Drawing.Size(284, 24);
            this.obtenerFotoDeVideoToolStripMenuItem.Text = "Obtener Foto de Video";
            // 
            // obtenerFotoDeVideoExternoToolStripMenuItem
            // 
            this.obtenerFotoDeVideoExternoToolStripMenuItem.Name = "obtenerFotoDeVideoExternoToolStripMenuItem";
            this.obtenerFotoDeVideoExternoToolStripMenuItem.Size = new System.Drawing.Size(284, 24);
            this.obtenerFotoDeVideoExternoToolStripMenuItem.Text = "Obtener Foto de Video Externo";
            // 
            // imageListCaptured
            // 
            this.imageListCaptured.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageListCaptured.ImageSize = new System.Drawing.Size(140, 110);
            this.imageListCaptured.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel5.ColumnCount = 1;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Controls.Add(this.listViewIamgenesVideos, 0, 0);
            this.tableLayoutPanel5.Location = new System.Drawing.Point(4, 652);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(4);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 1;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(1488, 181);
            this.tableLayoutPanel5.TabIndex = 31;
            // 
            // listViewIamgenesVideos
            // 
            this.listViewIamgenesVideos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listViewIamgenesVideos.ContextMenuStrip = this.contextMenuStripEliminar;
            this.listViewIamgenesVideos.HideSelection = false;
            this.listViewIamgenesVideos.LargeImageList = this.imageListVideos;
            this.listViewIamgenesVideos.Location = new System.Drawing.Point(4, 29);
            this.listViewIamgenesVideos.Margin = new System.Windows.Forms.Padding(4);
            this.listViewIamgenesVideos.MinimumSize = new System.Drawing.Size(425, 148);
            this.listViewIamgenesVideos.Name = "listViewIamgenesVideos";
            this.listViewIamgenesVideos.Size = new System.Drawing.Size(1480, 148);
            this.listViewIamgenesVideos.Sorting = System.Windows.Forms.SortOrder.Descending;
            this.listViewIamgenesVideos.TabIndex = 19;
            this.listViewIamgenesVideos.UseCompatibleStateImageBehavior = false;
            // 
            // imageListVideos
            // 
            this.imageListVideos.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageListVideos.ImageSize = new System.Drawing.Size(80, 60);
            this.imageListVideos.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // timerRecording
            // 
            this.timerRecording.Interval = 200;
            this.timerRecording.Tick += new System.EventHandler(this.timerRecording_Tick);
            // 
            // openFileDialogImagen
            // 
            this.openFileDialogImagen.FileName = "openFileDialog1";
            // 
            // timerPlaying
            // 
            this.timerPlaying.Interval = 30;
            // 
            // labelCntImgVideos
            // 
            this.labelCntImgVideos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelCntImgVideos.AutoSize = true;
            this.labelCntImgVideos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCntImgVideos.Location = new System.Drawing.Point(1469, 837);
            this.labelCntImgVideos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelCntImgVideos.Name = "labelCntImgVideos";
            this.labelCntImgVideos.Size = new System.Drawing.Size(17, 17);
            this.labelCntImgVideos.TabIndex = 33;
            this.labelCntImgVideos.Text = "0";
            // 
            // LabelCantidadImagenes
            // 
            this.LabelCantidadImagenes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.LabelCantidadImagenes.AutoSize = true;
            this.LabelCantidadImagenes.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LabelCantidadImagenes.Location = new System.Drawing.Point(1732, 837);
            this.LabelCantidadImagenes.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LabelCantidadImagenes.Name = "LabelCantidadImagenes";
            this.LabelCantidadImagenes.Size = new System.Drawing.Size(17, 17);
            this.LabelCantidadImagenes.TabIndex = 34;
            this.LabelCantidadImagenes.Text = "0";
            // 
            // UserControlVideoCapturerPlus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.LabelCantidadImagenes);
            this.Controls.Add(this.labelCntImgVideos);
            this.Controls.Add(this.tableLayoutPanel5);
            this.Controls.Add(this.tableLayoutPanel4);
            this.Controls.Add(this.tableLayoutPanel3);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.buttonMinimizar);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UserControlVideoCapturerPlus";
            this.Size = new System.Drawing.Size(1751, 946);
            this.Load += new System.EventHandler(this.UserControlVideoCapturerPlus_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.contextMenuStripEliminar.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label labelCalidad;
        private System.Windows.Forms.Label labelInput;
        private System.Windows.Forms.ComboBox comboBoxInputs;
        private System.Windows.Forms.ComboBox comboBoxCapabilitis;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboBoxDispositivos;
        private System.Windows.Forms.Button buttonMaximizar;
        private System.Windows.Forms.Button buttonMinimizar;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        public System.Windows.Forms.Button buttonObtenerVideo;
        private System.Windows.Forms.Label labelTiempoGrabacion;
        private System.Windows.Forms.Button buttonGrabar;
        private System.Windows.Forms.Button buttonCapturarImg;
        private System.Windows.Forms.Button buttonAgregarDesdeArchivo;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.ListView listViewImages;
        private System.Windows.Forms.ListView listViewIamgenesVideos;
        private Accord.Controls.VideoSourcePlayer videoSourcePlayerCamera;
        private System.Windows.Forms.ImageList imageListCaptured;
        private System.Windows.Forms.ImageList imageListIconos;
        private System.Windows.Forms.Timer timerRecording;
        private System.Windows.Forms.ImageList imageListVideos;
        private System.Windows.Forms.ContextMenuStrip contextMenuStripEliminar;
        private System.Windows.Forms.ToolStripMenuItem eliminarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem obtenerFotoDeVideoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem obtenerFotoDeVideoExternoToolStripMenuItem;
        private System.Windows.Forms.OpenFileDialog openFileDialogImagen;
        public System.Windows.Forms.Timer timerPlaying;
        private System.Windows.Forms.Label labelCntImgVideos;
        private System.Windows.Forms.Label LabelCantidadImagenes;
        private System.Windows.Forms.ImageList imageListIcons;
    }
}
