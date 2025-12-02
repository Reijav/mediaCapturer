using Accord.Statistics.Models.Regression.Fitting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaCampturerControlerLib
{
    public partial class UserControlFFmpeg : UserControl
    {
        Boolean isRecording=false;
        Process ffmpegProcess = new Process();
        Process previewProcess = new Process();
        private string nombreArchivoVideo;
        String outputFile = @"c:\temp\file.mp4";
        String pathbinFfmpeg = @"D:\Librerias\ffmpeg\bin\ffmpeg.exe";

        List<String> listaDispositivos= new List<String>();
        List<Object> listaCaracteristicas= new List<Object>();

        public UserControlFFmpeg()
        {
            InitializeComponent();
            conectado = false;

        }

        private void UserControlFFmpeg_Load(object sender, EventArgs e)
        {
            Width = 700;
            Height = 500;


          //  FFmpeg.SetExecutablesPath(pathbinFfmpeg); // ruta donde está ffmpeg.exe
            ListVideoDevices();
        }

        public Boolean SavingVideo()
        {
            return isRecording;
        }

        private void buttonGrabar_Click(object sender, EventArgs e)
        {
            if (!isRecording)
            {
                StartRecording();
                buttonGrabar.Text = "Detener";
            }
            else
            {
                StopRecording();
                
            }
        }


        private void ListVideoDevices()
        {
            // Ejecutar ffmpeg para listar dispositivos
            var startInfo = new ProcessStartInfo
            {
                FileName = pathbinFfmpeg,
                Arguments = "-list_devices true -f dshow -i dummy",
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (var process = Process.Start(startInfo))
            {
                string output = process.StandardError.ReadToEnd();
                process.WaitForExit();

                // Parsear lineas que contienen: "[dshow @ ...]  " followed by device name
                foreach (var line in output.Split('\n'))
                {
                    if (line.Contains("DirectShow video devices"))
                        continue;

                    if (line.Contains("video") && line.Contains("\""))
                    {
                        int first = line.IndexOf('"');
                        int last = line.LastIndexOf('"');
                        if (last > first)
                        {
                            string name = line.Substring(first + 1, last - first - 1);
                            listaDispositivos.Add(name);
                            //comboBox1.Items.Add(name);
                           
                        }
                    }

                }
                bindingSource1.DataSource = listaDispositivos;
                comboBox1.SelectedIndex = 0;
                comboBox1_SelectedIndexChanged(null, null);


            }
        }
        private Thread readThread;
        private Boolean conectado;
        private void StartPreview()
        {


            // Configura el nombre de tu cámara (usa ffmpeg -list_devices true -f dshow -i dummy)
            string webcam = $"video=\"{comboBox1.SelectedItem.ToString()}\"";

            // Ejecutar FFmpeg en modo "captura frame a frame" (MJPEG stream a stdout)
            previewProcess = new Process();
            previewProcess.StartInfo.FileName = pathbinFfmpeg;
            previewProcess.StartInfo.Arguments = $"-f dshow -i {webcam} -vf scale={Convert.ToInt32(this.Width / 2)}:{Convert.ToInt32(this.Height / 2)}  -f image2pipe -vcodec mjpeg -";

            //previewProcess.StartInfo.Arguments = $"-f dshow -i {webcam} scale={Convert.ToInt32(this.Width/2)}:{Convert.ToInt32(this.Height/2)}  -q:v 2 -f image2pipe -vcodec mjpeg -";
            previewProcess.StartInfo.UseShellExecute = false;
            previewProcess.StartInfo.RedirectStandardError = true;
            previewProcess.StartInfo.CreateNoWindow = true;
            previewProcess.StartInfo.RedirectStandardOutput = true;
            
            previewProcess.ErrorDataReceived += (s, ea) =>
            {
                if (!string.IsNullOrEmpty(ea.Data))
                {
                    this.Invoke((MethodInvoker)(() =>
                    {
                        textBox1.AppendText(ea.Data + Environment.NewLine);
                    }));
                }
            };

            previewProcess.Start();

            


            var readThread = Task.Factory.StartNew(() =>
            {
                using (var ms = new MemoryStream())
                {


                    var buffer = new byte[1024];
                    var stdout = previewProcess.StandardOutput.BaseStream;
                    String error = null;
                    while (true )
                    {
                        int read = stdout.Read(buffer, 0, buffer.Length);
                        if (read <= 0) break;
                        ms.Write(buffer, 0, read);
                        Console.WriteLine(read);
                        // try to detect JPEG end (FF D9)
                        try
                        {
                            if (ms.Length > 2 &&
                                                   buffer[read - 2] == 0xFF &&
                                                   buffer[read - 1] == 0xD9)
                            {
                                try
                                {
                                    ms.Position = 0;
                                    var img = Image.FromStream(ms);
                                    this.Invoke((Action)(() =>
                                    {
                                        pictureBox1.Image = (Bitmap)img.Clone();
                                    }));
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                    error = ex.Message;

                                }
                                ms.SetLength(0); // reset buffer for next frame
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Error " + ex.Message);
                            error = ex.Message;
                        }

                    }
                    Console.WriteLine("Fin de task");
                }
            });
            //readThread.Start();
            conectado = true;
            buttonGrabar.Enabled = conectado;
            button1.Text = "Desconectar";
            //  timerPreview.Start();
        }


        private void StopPreview()
        {
            try
            {
                if (previewProcess != null && !previewProcess.HasExited)
                {
                    previewProcess.Kill();
                    previewProcess.Dispose();
                }
                previewProcess = null;

                if (readThread != null && readThread.IsAlive)
                {
                    readThread.Abort();
                }
                readThread = null;
                conectado = false;
                buttonGrabar.Enabled = conectado;
                button1.Text = "Conectar";
            }
            catch { }
        }



        private void StartRecording()
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un dispositivo de video.");
                return;
            }

            string deviceName = comboBox1.SelectedItem.ToString();

            // FFmpeg para grabar y mostrar preview con pipe MJPEG
            var startInfo = new ProcessStartInfo
            {
                FileName = pathbinFfmpeg, //vcodec=mjpeg
                                          //  Arguments = $"-f dshow -i video=\"{deviceName}\" -vf scale={((ParametrosVideoFfmpeg)comboBox2.SelectedValue).Resolution}  \"{outputFile}\"", //-vcodec libx264 -preset ultrafast 
                                          //-video_size {((ParametrosVideoFfmpeg)comboBox2.SelectedValue).Resolution} 
                Arguments = $"-f dshow   -i video=\"{deviceName}\"    \"{outputFile}\"", //-vcodec libx264 -preset ultrafast  
                UseShellExecute = false,
                RedirectStandardOutput = false,
                RedirectStandardError = false,
                RedirectStandardInput=true,
                CreateNoWindow = true
            };



            ffmpegProcess = new Process();
            ffmpegProcess.StartInfo = startInfo;


            ffmpegProcess.ErrorDataReceived += (s, ea) =>
            {
                if (!string.IsNullOrEmpty(ea.Data))
                {
                    this.Invoke((MethodInvoker)(() =>
                    {
                        textBox1.AppendText(ea.Data + Environment.NewLine);
                    }));
                }
            };


            ffmpegProcess.Start();

            isRecording = true;
         
        }

        private void StopRecording()
        {
            try
            {
                if (ffmpegProcess != null && !ffmpegProcess.HasExited)
                {
                    // graceful stop
                    ffmpegProcess.StandardInput.WriteLine("q");
                    ffmpegProcess.WaitForExit();
                    ffmpegProcess.Dispose();
                   
                   
                }
            }
            catch(Exception ex)
            {
                // if "q" fails, force kill
                if (ffmpegProcess != null)
                    ffmpegProcess.Kill();
                MessageBox.Show("ERROR " + ex.Message);
            }
            finally
            {
                buttonGrabar.Text = "Grabar";
                isRecording = false;
            }
            ffmpegProcess = null;

        }



        private void button1_Click(object sender, EventArgs e)
        {
            if (conectado)
            {
               
                StopPreview();
            }
            else
            {
                StartPreview();
            }
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            listaCaracteristicas = new List<object>();
           var argumentos= $" -f dshow -list_options true -i video=\"{comboBox1.SelectedItem}\"";

            // Ejecutar ffmpeg para listar dispositivos
            var startInfo = new ProcessStartInfo
            {
                FileName = pathbinFfmpeg,
                Arguments = argumentos,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (var process = Process.Start(startInfo))
            {
                string output = process.StandardError.ReadToEnd();
                process.WaitForExit();

                // Parsear lineas que contienen: "[dshow @ ...]  " followed by device name
                foreach (var line in output.Split('\n'))
                {


                    if (line.Contains("dshow") && line.Contains("="))
                    {
                        /*vcodec=mjpeg  min s=1920x1080 fps=25 max s=1920x1080 fps=25*/

                        var parametrosString = line.Substring(line.IndexOf("]")+1).Trim();
                        //var vcode = parametros[0].Split('=')[1];

                        var indexMin= parametrosString.IndexOf("min");
                        var indexMan= parametrosString.IndexOf("max");

                        var resolucionMinStr= parametrosString.Substring(indexMin, indexMan-indexMin).Replace("min","").Trim();

                        var otrasProperties = parametrosString.Substring(0, indexMin);

                        var resolucionMin = resolucionMinStr.Split(' ');
                        var resolution = resolucionMin[0].Split('=')[1];
                        var fps = resolucionMin[1].Split('=')[1];
                        var parametrosObj = new ParametrosVideoFfmpeg();
                        parametrosObj.Resolution = resolution;
                        parametrosObj.Fps = fps;
                        parametrosObj.Label = $"{fps} - {otrasProperties} - {resolution}";
                        parametrosObj.Other = otrasProperties;
                        listaCaracteristicas.Add(parametrosObj);

                        var resolucionMaxStr = parametrosString.Substring(indexMan).Replace("max","").Trim();
                        var resolucionMax = resolucionMaxStr.Split(' ');
                        var resolutionMx = resolucionMin[0].Split('=')[1];

                        var fpsMax = resolucionMax[1].Split('=')[1];
                        var parametrosObjMax = new ParametrosVideoFfmpeg();
                        parametrosObjMax.Resolution = resolutionMx;
                        parametrosObjMax.Fps = fpsMax;
                        
                        parametrosObjMax.Other = otrasProperties;
                        parametrosObjMax.Label = $"{fpsMax} - {otrasProperties} - {resolutionMx}";
                        listaCaracteristicas.Add(parametrosObjMax);




                    }

                }
                bindingSource2.DataSource = listaCaracteristicas;

                if (listaCaracteristicas.Count > 0)
                {
                    comboBox2.SelectedIndex = 0;
                }

                


            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            var resolution = ((ParametrosVideoFfmpeg)comboBox2.SelectedItem).Resolution;
            Width = Convert.ToInt32(resolution.Split('x')[0]);
            Height = Convert.ToInt32(resolution.Split('x')[1]);
            pictureBox1.Height = Height;
            pictureBox1.Width = Width;
        }
    }
}
