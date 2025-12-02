using Accord.Video;
using Accord.Video.DirectShow;
using Accord.Video.FFMPEG;
using Accord.Video.VFW;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaCampturerControlerLib
{
    public partial class UserControlVideoCapturerPlus : UserControl
    {
        public string path { get; set; }

        private List<string> PathImagenesPr;

        private object obj = new object();
        private object obj2 = new object();

        private long ticksInicioGrabado = 0;

        private VideoCodec videoCodecGrabacion = VideoCodec.MPEG4;
        private string contenedorExtencion = "avi";
        private string pathDispositivoDefecto = AppContext.BaseDirectory + "dispositivodefecto.txt";

        private bool clonarImagenVideo = false;

        bool pararGrabar = false;

        long numeroPrevio ;
        long  horaInicioGrabacion ;


        public PropiedadesDispositivo DispositivoPorDefecto
        {
            get
            {

                var binaryFU = new BinaryFileUtil<PropiedadesDispositivo>();

                var fiDispositivoDefecto = new FileInfo(pathDispositivoDefecto);
                if (!fiDispositivoDefecto.Exists)
                {

                    var propiedadesDefecto = new PropiedadesDispositivo { Entrada = "Dispositivo", Formato = "HDMI", NombreDispositivo = "Dispositivo" };
                    return propiedadesDefecto;
                }
                else
                {
                    return binaryFU.Deserialize(pathDispositivoDefecto);
                }

            }

            set
            {
                var binaryFU = new BinaryFileUtil<PropiedadesDispositivo>();
                var fiDispositivoDefecto = new FileInfo(pathDispositivoDefecto);
                binaryFU.Serialize(value, pathDispositivoDefecto);
                //File.WriteAllLines(pathDispositivoDefecto, new string[] {value });

            }
        }

        public PropiedadesDispositivo DispositivoPorDefectoMem { get; set; }

        public List<string> PathImagenes
        {
            get
            {
                if (PathImagenesPr == null)
                {
                    PathImagenesPr = new List<string>();
                }
                return PathImagenesPr;
            }
            set
            {

                PathImagenesPr = value;
                var error = false;
                string msgerror = "";

                Task.Factory.StartNew(() =>
                {
                    Parallel.ForEach(PathImagenesPr, (pathImagen) =>
                    {
                        Bitmap imagenCapt = null;

                        try
                        {
                            imagenCapt = (Bitmap)new Bitmap(pathImagen).Clone();

                            lock (obj)
                            {
                                imageListCaptured.Images.Add(pathImagen, imagenCapt);
                                var listViewIte = new ListViewItem()
                                {
                                    Name = pathImagen,
                                    Text = Path.GetFileName(pathImagen),
                                    ImageIndex = imageListCaptured.Images.IndexOfKey(pathImagen),
                                };

                                listViewImages.Items.Add(listViewIte);
                            }


                        }
                        catch (Exception er)
                        {
                            error = true;

                            msgerror += "\n" + er.Message;
                        }


                    });
                    if (error)
                        MessageBox.Show(this, "Error, no se pudo cargar uno o varios archivos" + msgerror, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    listViewImages.Refresh();
                    LabelCantidadImagenes.Text = listViewImages.Items.Count.ToString();
                }
                );
            }
        }

        private List<string> PathVideosPr;

        public List<string> PathVideos
        {
            get
            {
                if (PathVideosPr == null)
                {
                    PathVideosPr = new List<string>();
                }
                return PathVideosPr;
            }
            set
            {

                PathVideosPr = value;
                var error = false;
                string msgerror = "";
                List<ListViewItem> listaViewItems = new List<ListViewItem>();
                Parallel.ForEach(PathVideosPr, new ParallelOptions { MaxDegreeOfParallelism = 8 }, (pathVideo) =>
                {

                    try
                    {
                        Bitmap imagen = null;

                        var finfo = new FileInfo(pathVideo);

                        if (!finfo.Exists)
                        {
                            throw new Exception("Error");
                        }

                        using (VideoFileReader reader = new VideoFileReader())
                        {
                            reader.Open(pathVideo);

                            var frame = reader.ReadVideoFrame();
                            if (frame != null)
                            {
                                imagen = (Bitmap)reader.ReadVideoFrame().Clone();
                                reader.Close();
                            }
                            else
                            {
                                reader.Close();
                                throw new Exception("Error leyedo archivo");
                            }

                        }

                        lock (obj)
                        {

                            imageListVideos.Images.Add(pathVideo, imagen);
                            var listViewIte = new ListViewItem()
                            {
                                Name = pathVideo,
                                Text = Path.GetFileName(pathVideo),
                                ImageIndex = imageListVideos.Images.IndexOfKey(pathVideo),
                            };
                            listaViewItems.Add(listViewIte);
                            //listViewIamgenesVideos.Items.Add(listViewIte);
                        }


                    }
                    catch (Exception er)
                    {
                        //error = true;
                        msgerror += msgerror + "\n";

                        Assembly myAssembly = Assembly.GetExecutingAssembly();
                        Stream myStream = myAssembly.GetManifestResourceStream("MediaCampturerControlerLib.imagenVideoDefault.jpg");
                        Bitmap imagen = new Bitmap(myStream);

                        lock (obj)
                        {
                            imageListVideos.Images.Add(pathVideo, imagen);
                            var listViewIte = new ListViewItem()
                            {
                                Name = pathVideo,
                                Text = Path.GetFileName(pathVideo),
                                ImageIndex = imageListVideos.Images.IndexOfKey(pathVideo),
                            };
                            listaViewItems.Add(listViewIte);
                            //listViewIamgenesVideos.Items.Add(listViewIte);
                        }
                    }
                });
                listViewIamgenesVideos.Items.AddRange(listaViewItems.ToArray());
                labelCntImgVideos.Text = listViewIamgenesVideos.Items.Count.ToString();
                if (error)
                    MessageBox.Show(this, "Error, no se pudo cargar uno o varios archivos. \n" + msgerror, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


                listViewIamgenesVideos.Refresh();



            }
        }

        private List<String> ArchivosEliminadosPr;

        public List<String> ArchivosEliminados
        {
            get
            {
                if (ArchivosEliminadosPr == null)
                {
                    ArchivosEliminadosPr = new List<string>();
                }
                return ArchivosEliminadosPr;
            }
            set { ArchivosEliminadosPr = value; }
        }



        private FilterInfoCollection MisDispositivos;
        private VideoCaptureDevice MiWebCam;


        private VideoFileWriter FileWriter = new VideoFileWriter();

        private AVIWriter writer = new AVIWriter();

        //private SaveFileDialog saveAvi;
        //private Bitmap Imagen;

        private const string PARAR_GRABAR = "Parar Grabación";
        private const string GRABAR_VIDEO = "Grabar Video";
        private const string DESCONECTAR = "Desconectar de Dispositivo";

        private string nombreArchivoVideo;
        private Image imagenVideo;
        private Image imagenVideoPreview;

        FilterInfoCollection MisDispositivosCompresores;

        public UserControlVideoCapturerPlus()
        {
            InitializeComponent();
            this.path = @"c:\temp\capturador";
            this.PathImagenesPr = new List<string>();
            this.PathVideosPr = new List<string>();
            this.ArchivosEliminadosPr = new List<string>();

            this.buttonMinimizar.Visible = false;
            buttonMaximizar.Visible = false;
        }



        public UserControlVideoCapturerPlus(string path)
        {
            InitializeComponent();
            DirectoryInfo dirinfo = new DirectoryInfo(path);
            if (!dirinfo.Exists)
            {
                dirinfo.Create();
            }

            this.path = path;
            this.PathImagenesPr = new List<string>();
            this.PathVideosPr = new List<string>();
            this.ArchivosEliminadosPr = new List<string>();

            this.buttonMinimizar.Visible = false;
            buttonMaximizar.Visible = false;
        }


        public UserControlVideoCapturerPlus(string path, string pathDispositivoDefecto)
        {
            InitializeComponent();
            DirectoryInfo dirinfo = new DirectoryInfo(path);
            if (!dirinfo.Exists)
            {
                dirinfo.Create();
            }

            this.path = path;
            this.PathImagenesPr = new List<string>();
            this.PathVideosPr = new List<string>();
            this.ArchivosEliminadosPr = new List<string>();

            this.buttonMinimizar.Visible = false;
            buttonMaximizar.Visible = false;
            this.pathDispositivoDefecto = pathDispositivoDefecto + "dispositivodefecto.txt";
        }




        private void UserControlVideoCapturerPlus_Load(object sender, EventArgs e)
        {
            CargarDispositivos();
        }


        private void comboBoxDispositivos_SelectedIndexChanged(object sender, EventArgs e)
        {

            int indice = comboBoxDispositivos.SelectedIndex;
            string nombreVideo = MisDispositivos[indice].MonikerString;
            var WebCam = new VideoCaptureDevice(nombreVideo);
            comboBoxCapabilitis.Items.Clear();
            comboBoxInputs.Items.Clear();

            //CARGA CAPACIDADES DEL DISPOSITIVO
            foreach (var capability in WebCam.VideoCapabilities)
            {
                string nombre = $"{capability.FrameSize.Width.ToString()} x {capability.FrameSize.Height.ToString()} - FrameRate {capability.AverageFrameRate.ToString()} - {capability.MaximumFrameRate.ToString()} - Bitcount {capability.BitCount.ToString()}";
                comboBoxCapabilitis.Items.Add(nombre);
            }



            if (comboBoxCapabilitis.Items.Count > 0)
            {

                comboBoxCapabilitis.SelectedIndex = String.IsNullOrEmpty(DispositivoPorDefectoMem.Formato) ? -1 : comboBoxCapabilitis.Items.IndexOf(DispositivoPorDefectoMem.Formato);

                if (comboBoxCapabilitis.SelectedIndex < 0)
                {

                    //comboBoxDispositivos.Text = MisDispositivos[0].Name;
                    comboBoxCapabilitis.SelectedIndex = 0;
                }


            }
            else
            {
                comboBoxCapabilitis.Text = "";
                comboBoxCapabilitis.SelectedIndex = -1;

            }



            //CARGA VIDEO INPUTS DISPONIBLES
            foreach (var input in WebCam.AvailableCrossbarVideoInputs)
            {
                comboBoxInputs.Items.Add(input.Index + "-" + input.Type.ToString());

            }


            if (comboBoxInputs.Items.Count > 0)
            {

                comboBoxInputs.SelectedIndex = String.IsNullOrEmpty(DispositivoPorDefectoMem.Entrada) ? -1 : comboBoxInputs.Items.IndexOf(DispositivoPorDefectoMem.Entrada);

                if (comboBoxInputs.SelectedIndex < 0)
                {

                    //comboBoxDispositivos.Text = MisDispositivos[0].Name;
                    comboBoxInputs.SelectedIndex = 0;
                }

                comboBoxInputs.Enabled = true;
            }
            else
            {
                comboBoxInputs.SelectedIndex = -1;
                comboBoxInputs.Enabled = false;
                comboBoxInputs.Text = "";
            }


            MiWebCam = WebCam;
        }

        

        public void CargarDispositivos()
        {
            MisDispositivos = new FilterInfoCollection(FilterCategory.VideoInputDevice);

            DispositivoPorDefectoMem = DispositivoPorDefecto;

            MisDispositivosCompresores = new FilterInfoCollection(FilterCategory.VideoCompressorCategory);

            if (MisDispositivos != null && MisDispositivos.Count > 0)
            {
                foreach (FilterInfo dispositivo in MisDispositivos)
                {

                    comboBoxDispositivos.Items.Add(dispositivo.Name);
                }


                comboBoxDispositivos.SelectedIndex = String.IsNullOrEmpty(DispositivoPorDefectoMem.NombreDispositivo) ? -1 : comboBoxDispositivos.Items.IndexOf(DispositivoPorDefectoMem.NombreDispositivo);

                if (comboBoxDispositivos.SelectedIndex >= 0)
                {
                    comboBoxDispositivos.Text = DispositivoPorDefectoMem.NombreDispositivo;
                }
                else
                {
                    comboBoxDispositivos.Text = MisDispositivos[0].Name;
                    comboBoxDispositivos.SelectedIndex = 0;
                }

            }

        }

        private void CerrarWebCam()
        {
            if (buttonGrabar.Text == PARAR_GRABAR)
            {
                buttonGrabarVideo_Click(this, null);
            }

            if (MiWebCam != null && MiWebCam.IsRunning)
            {
                if (FileWriter != null && FileWriter.IsOpen)
                {
                    FileWriter.Close();
                    FileWriter.Dispose();
                    FileWriter = null;
                }


                MiWebCam.SignalToStop();
                MiWebCam.WaitForStop();
                MiWebCam.Stop();
                MiWebCam = null;

            }

        }


        private void buttonConectarDispositivo_Click(object sender, EventArgs e)
        {

            CerrarWebCam();
            if (buttonObtenerVideo.Text != DESCONECTAR)
            {

                if (comboBoxDispositivos.SelectedIndex >= 0 && comboBoxCapabilitis.SelectedIndex >= 0)
                {
                    buttonMaximizar.Visible = true;

                    buttonObtenerVideo.Text = DESCONECTAR;
                    int indice = comboBoxDispositivos.SelectedIndex;
                    string nombreVideo = MisDispositivos[indice].MonikerString;

                    MiWebCam = new VideoCaptureDevice(nombreVideo);
                    MiWebCam.VideoResolution = MiWebCam.VideoCapabilities[comboBoxCapabilitis.SelectedIndex];



                    int alto = MiWebCam.VideoResolution.FrameSize.Height * videoSourcePlayerCamera.Width / MiWebCam.VideoResolution.FrameSize.Width;
                    int diffAlto = alto - videoSourcePlayerCamera.Height;
                    videoSourcePlayerCamera.Height = alto;


                    //    listViewIamgenesVideos.Top += diffAlto;

                    labelCntImgVideos.Top = listViewIamgenesVideos.Top - labelCntImgVideos.Height - 2;

                    //    listViewImages.Height += diffAlto;


                    if (imageListCaptured.Images.Count == 0)
                    {
                        imageListCaptured.ImageSize = new Size(imageListCaptured.ImageSize.Width, MiWebCam.VideoResolution.FrameSize.Height * imageListCaptured.ImageSize.Width / MiWebCam.VideoResolution.FrameSize.Width);
                    }


                    if (imageListVideos.Images.Count == 0)
                    {
                        imageListVideos.ImageSize = new Size(imageListVideos.ImageSize.Width, MiWebCam.VideoResolution.FrameSize.Height * imageListVideos.ImageSize.Width / MiWebCam.VideoResolution.FrameSize.Width);
                    }







                    if (MiWebCam.AvailableCrossbarVideoInputs.Length > 0)
                    {
                        MiWebCam.CrossbarVideoInput = MiWebCam.AvailableCrossbarVideoInputs[comboBoxInputs.SelectedIndex];
                    }

                    MiWebCam.NewFrame += new NewFrameEventHandler(CapturandoImagen2);




                    OpenVideoSource(MiWebCam);

                    //videoSourcePlayerCamera.NewFrame += CapturandoImagen2;


                    try
                    {
                        int min, max, step, def;
                        CameraControlFlags ccflags;
                        // VideoProcAmpFlags vpflags;
                        MiWebCam.GetCameraPropertyRange(CameraControlProperty.Exposure, out min, out max, out step, out def, out ccflags);
                    }
                    catch (Exception ex)
                    {
                        var error = ex.Message;

                    }

                    //guadar dispositivo por defecto
                    this.DispositivoPorDefecto = new PropiedadesDispositivo
                    {
                        NombreDispositivo = comboBoxDispositivos.SelectedItem.ToString(),
                        Entrada = comboBoxInputs.SelectedIndex > -1 ? comboBoxInputs.SelectedItem.ToString() : "",
                        Formato = comboBoxCapabilitis.SelectedIndex > -1 ? comboBoxCapabilitis.SelectedItem.ToString() : "",
                    };


                    buttonObtenerVideo.ImageIndex = 4;

                //    buttonMaximizar_Click(sender, e);

                }
                else
                {
                    MessageBox.Show(this, "Debe seleccionar un dispositivo", "Dispositivos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
            else
            {
                buttonObtenerVideo.Text = "Conectar con dispositivo";
                buttonObtenerVideo.ImageIndex = 3;
                buttonMaximizar.Visible = false;
              //  if (buttonMinimizar.Visible)
               //     buttonMinimizar_Click(sender, e);
            }


        }

        private void OpenVideoSource(IVideoSource source)
        {
            // set busy cursor
            this.Cursor = Cursors.WaitCursor;

            // stop current video source
            CerrarComponente();

            // start new video source

            videoSourcePlayerCamera.VideoSource = source;

            //   videoSourcePlayerCamera.VideoSource.NewFrame += new NewFrameEventHandler(CapturandoImagen);



            videoSourcePlayerCamera.Start();

            // reset stop watch
            //stopWatch = null;

            // start timer
            //timer.Start();

            this.Cursor = Cursors.Default;
        }

        public void CerrarComponente()
        {
            CloseCurrentVideoSource();
            CerrarWebCam();
        }

        private void CloseCurrentVideoSource()
        {
            if (videoSourcePlayerCamera.VideoSource != null)
            {
                videoSourcePlayerCamera.SignalToStop();

                // wait ~ 3 seconds
                for (int i = 0; i < 30; i++)
                {
                    if (!videoSourcePlayerCamera.IsRunning)
                        break;
                    System.Threading.Thread.Sleep(100);
                }

                if (videoSourcePlayerCamera.IsRunning)
                {
                    videoSourcePlayerCamera.Stop();
                }

                videoSourcePlayerCamera.VideoSource = null;
            }
        }

        /// <summary>
        /// Evento de obtención de imagenes desde camara, tambien se guarda frames en el video .avi
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="newFrameEventArgs"></param>
        private void CapturandoImagen2(object sender, NewFrameEventArgs newFrameEventArgs)
        {
            if (MiWebCam != null && MiWebCam.IsRunning)
            {

                long numeroActual = DateTime.Now.Ticks;


                if (newFrameEventArgs.Frame != null)
                {
                    //SI SE ENCUENTRA GRABANDO
                    var lapsoTiempo = numeroActual - numeroPrevio;
                    var lapsoTiempoTS = TimeSpan.FromTicks(lapsoTiempo);

                    var totalTiempoTS = new TimeSpan(numeroActual - horaInicioGrabacion);

                    if (Convert.ToDecimal(lapsoTiempoTS.TotalMilliseconds) > (1000.0m / MiWebCam.VideoResolution.AverageFrameRate))
                    {

                        imagenVideo = newFrameEventArgs.Frame;

                        //imagenVideo= Clone<Bitmap>(newFrameEventArgs.Frame);

                        //imagenVideo = (Bitmap)newFrameEventArgs.Frame.Clone();

                        if (clonarImagenVideo)
                        {
                            imagenVideoPreview = (Bitmap)imagenVideo.Clone();
                            clonarImagenVideo = false;
                        }

                        if (!pararGrabar && buttonGrabar.Text == PARAR_GRABAR && FileWriter != null && FileWriter.IsOpen)
                        {
                            try
                            {
                                FileWriter.WriteVideoFrame((Bitmap)imagenVideo, totalTiempoTS);

                                if (totalTiempoTS.TotalMilliseconds > 30000)
                                {
                                    FileWriter.Flush();
                                }
                                numeroPrevio = numeroActual;
                            }

                            catch (AccessViolationException ex)
                            {
                                FileWriter.WriteVideoFrame(newFrameEventArgs.Frame);
                                MessageBox.Show(this, "Error " + ex);
                            }

                            catch (Exception er)
                            {
                                Console.WriteLine(er.Message);
                                //FileWriter.WriteVideoFrame(newFrameEventArgs.Frame);
                                // MessageBox.Show(this,this,"Error " + er.Message);
                            }
                        }
                    }
                }

            }
        }

        private void buttonGrabarVideo_Click(object sender, EventArgs e)
        {
            clonarImagenVideo = true;

            if (buttonGrabar.Text == PARAR_GRABAR)  //CUANDO ESTÁ GRABANDO (y se da clic para PARAR DE GRABAR)
            {

                buttonGrabar.Text = GRABAR_VIDEO;
                timerRecording.Stop();


                buttonGrabar.ImageIndex = 1;
                buttonObtenerVideo.Enabled = true;
                if (MiWebCam == null)
                { return; }
                else if (MiWebCam.IsRunning)
                {

                    pararGrabar = true;

                    try
                    {
                        FileWriter.Flush();

                        FileWriter.Close();
                        FileWriter.Dispose();
                        FileWriter = null;
                    }
                    catch (Exception er)
                    {
                        MessageBox.Show(this, er.Message);
                    }




                    Task.Factory.StartNew(() =>
                    {
                        listViewIamgenesVideos.Invoke((MethodInvoker)delegate
                        {
                            while (clonarImagenVideo)
                            {

                            }
                            if (imagenVideoPreview != null)
                            {
                                imageListVideos.Images.Add(nombreArchivoVideo, imagenVideoPreview);
                                listViewIamgenesVideos.Items.Add(nombreArchivoVideo, Path.GetFileName(nombreArchivoVideo), imageListVideos.Images.IndexOfKey(nombreArchivoVideo));
                                listViewIamgenesVideos.Refresh();
                                labelCntImgVideos.Text = listViewIamgenesVideos.Items.Count.ToString();
                                imagenVideo = null;
                            }

                        });


                    });

                }
            }
            else  //CUANDO ESTA SIN GRABAR Y SE DA CLIC PARA EMPEZAR A GRABAR
            {
                pararGrabar = false;
                if ((MiWebCam == null || !MiWebCam.IsRunning) && comboBoxDispositivos.SelectedIndex >= 0)
                {
                    buttonConectarDispositivo_Click(sender, e);

                }



                if (MiWebCam != null && MiWebCam.IsRunning)//&& Imagen != null)
                {
                    buttonObtenerVideo.Enabled = false;




                    timerRecording.Start();
                    ticksInicioGrabado = DateTime.Now.Ticks;
                    buttonGrabar.ImageIndex = 0;
                    nombreArchivoVideo = $"{path}\\{DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff")}.{contenedorExtencion}";
                    numeroPrevio = DateTime.Now.Ticks;
                    horaInicioGrabacion = numeroPrevio;
                    int h = MiWebCam.VideoResolution.FrameSize.Height;
                    int w = MiWebCam.VideoResolution.FrameSize.Width;

                    PathVideosPr.Add(nombreArchivoVideo);

                    int bitrate = (MiWebCam.VideoResolution.BitCount) * h * w;
                    int fotogramasPorSegundo = MiWebCam.VideoResolution.AverageFrameRate;
                  //  label2.Text = fotogramasPorSegundo.ToString() + " fps";
                    try
                    {
                        if (FileWriter != null)
                        {
                            FileWriter.Flush();
                            FileWriter.Close();
                            FileWriter.Dispose();
                            FileWriter = null;
                        }

                        FileWriter = new VideoFileWriter();
                        FileWriter.Open(nombreArchivoVideo, w, h, fotogramasPorSegundo, videoCodecGrabacion, bitrate);

                        buttonGrabar.Text = PARAR_GRABAR;

                    }
                    catch
                    {

                    }




                }
                else
                {
                    MessageBox.Show(this, "No hay conexión a ningún dispositivo de video.", "Conexión", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }

            }

        }


        private void buttonCapturarImg_Click_1(object sender, EventArgs e)
        {

            if (buttonObtenerVideo.Text == DESCONECTAR)
            {

                string nombreArchivo = $"{path}\\{DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff")}.bmp";

                using (MemoryStream memory = new MemoryStream())
                {
                    using (FileStream fs = new FileStream(nombreArchivo, FileMode.Create, FileAccess.Write))
                    {

                        var Imagen = videoSourcePlayerCamera.GetCurrentVideoFrame();
                        if (Imagen != null)
                        {
                            Imagen.Save(memory, ImageFormat.Bmp);
                            byte[] bytes = memory.ToArray();
                            fs.Write(bytes, 0, bytes.Length);
                            imageListCaptured.Images.Add(nombreArchivo, Imagen);
                        }

                    }
                    // MessageBox.Show(this,$"Imagen guardada en {path}");
                }

                //Este codigo causa  "A generic error occurred in GDI+."
                //imagenCapturada.Save(nombreArchivo, System.Drawing.Imaging.ImageFormat.Jpeg);

                PathImagenes.Add(nombreArchivo);
                listViewImages.Items.Add(nombreArchivo, Path.GetFileName(nombreArchivo), imageListCaptured.Images.IndexOfKey(nombreArchivo));
                LabelCantidadImagenes.Text = listViewImages.Items.Count.ToString();
                listViewImages.Refresh();
            }
            else
            {
                MessageBox.Show(this, "No se encuentra conectado a ningún dispositivo.");
            }

        }


        private void buttonAgregarDesdeArchivo_Click(object sender, EventArgs e)
        {
            if (openFileDialogImagen.ShowDialog() == DialogResult.OK)
            {
                string fileExtention = Path.GetExtension(openFileDialogImagen.FileName);

                Bitmap imagenDesdeArchivo = new Bitmap(openFileDialogImagen.OpenFile());


                string nombreArchivo = $"{path}\\{DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff")}.jpg";

                using (MemoryStream memory = new MemoryStream())
                {
                    using (FileStream fs = new FileStream(nombreArchivo, FileMode.Create, FileAccess.Write))
                    {
                        imagenDesdeArchivo.Save(memory, ImageFormat.Jpeg);
                        byte[] bytes = memory.ToArray();
                        fs.Write(bytes, 0, bytes.Length);
                    }
                    // MessageBox.Show(this,$"Imagen guardada en {path}");
                }

                //Este codigo causa  "A generic error occurred in GDI+."
                //imagenCapturada.Save(nombreArchivo, System.Drawing.Imaging.ImageFormat.Jpeg);
                imageListCaptured.Images.Add(nombreArchivo, imagenDesdeArchivo);

                PathImagenes.Add(nombreArchivo);
                listViewImages.Items.Add(nombreArchivo, Path.GetFileName(nombreArchivo), imageListCaptured.Images.IndexOfKey(nombreArchivo));
                listViewImages.Refresh();
            }

        }

        public Boolean SavingVideo()
        {
            return !buttonObtenerVideo.Enabled;
        }

        private void buttonMaximizar_Click(object sender, EventArgs e)
        {
            if (MiWebCam != null && MiWebCam.VideoResolution != null)
            {
                tableLayoutPanel3.Location = new Point(0, 0);
                tableLayoutPanel3.Size = new Size(tableLayoutPanel3.Parent.Width, tableLayoutPanel3.Parent.Height); 
               // videoSourcePlayerCamera.
              //  videoSourcePlayerCamera.Size= new Size(tableLayoutPanel3.Parent.Width, tableLayoutPanel3.Parent.Height);
                videoSourcePlayerCamera.ClientSize=
                                    videoSourcePlayerCamera.GetPreferredSize(new Size(MiWebCam.VideoResolution.FrameSize.Width, MiWebCam.VideoResolution.FrameSize.Height));
                // videoSourcePlayerCamera.Size=new Size(MiWebCam.VideoResolution.FrameSize.Width, MiWebCam.VideoResolution.FrameSize.Height);


                //listViewIamgenesVideos.Visible = false;
                tableLayoutPanel2.Visible = false;
                tableLayoutPanel1.Visible = false;
                tableLayoutPanel4.Visible = false;
                tableLayoutPanel5.Visible = false;


                buttonMinimizar.Visible = true;
                buttonMaximizar.Visible = false;



              
            }





        }

        private void timerRecording_Tick(object sender, EventArgs e)
        {
            AnimacionTick();
        }

        private void AnimacionTick()
        {
          

            if (buttonGrabar.ImageIndex == 5)
                buttonGrabar.ImageIndex = 6;
            else
                buttonGrabar.ImageIndex = 5;


            long ticksActualGrabando = DateTime.Now.Ticks;

            long ticksTiempoGrabacion = ticksActualGrabando - ticksInicioGrabado;

            var tiempoGrabacion = new TimeSpan(ticksTiempoGrabacion);

            labelTiempoGrabacion.Text = $"{tiempoGrabacion.Hours.ToString("D2")}:{tiempoGrabacion.Minutes.ToString("D2")}:{tiempoGrabacion.Seconds.ToString("D2")}";



        }
    }
}
