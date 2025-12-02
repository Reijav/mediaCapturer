using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace MediaCampturerControlerLib
{
    public class ServicioOptimizacionVideo
    {
        private String pathffempeg;


        public ServicioOptimizacionVideo(String pathffempeg)
        {
            this.pathffempeg = pathffempeg;
        }


        public void OptimizarVideo( String argArchivo, String argNuevoArchivo)
        {


            // Use ProcessStartInfo class
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.CreateNoWindow = false;
            //startInfo.UseShellExecute = true;

            FileInfo ffmpegFile = new FileInfo($"{this.pathffempeg}\\bin\\ffmpeg.exe");
            if (!ffmpegFile.Exists)
            {
                MessageBox.Show("Error no existe ffmpeg");
            }


            startInfo.FileName = $"{this.pathffempeg}\\bin\\ffmpeg.exe";
            startInfo.WindowStyle = ProcessWindowStyle.Hidden;


            startInfo.RedirectStandardOutput = false;
            startInfo.RedirectStandardInput = false;

            startInfo.UseShellExecute = true;

            int processorCount = Environment.ProcessorCount;
            int cntProccessorsAllowed = Convert.ToInt16(processorCount / 2);
            if (cntProccessorsAllowed < 1)
            {
                cntProccessorsAllowed = 1;
            }
            Console.WriteLine("Cantidad de procesadores "+ cntProccessorsAllowed.ToString());

            //startInfo.RedirectStandardOutput = true;  -threads ${cntProccessorsAllowed} 
            //ffmpeg  -y -i  "C:\InternalViewData\nombre-1715953855\Broncoscopia20240218\2024-02-18-21-57-17-737.avi" -threads 8 -vcodec libx264 -crf 28 "C:\InternalViewData\nombre-1715953855\Broncoscopia20240218\nuevo.avi"  
            //usar -hwaccel cuda  si se tiene nvidia  -> ver https://docs.nvidia.com/video-technologies/video-codec-sdk/11.1/ffmpeg-with-nvidia-gpu/index.html
            startInfo.Arguments = $"-y -i  \"{argArchivo}\" -threads {cntProccessorsAllowed.ToString()}  -vcodec libx264 -crf 28 \"{argNuevoArchivo}\"";

            Console.WriteLine(startInfo.Arguments);


            try
            {
                String retMessage = "";

                using (Process process = Process.Start(startInfo))
                {
                    process.WaitForExit();
                }
                FileInfo fi2 = new FileInfo($"{argNuevoArchivo}");

                if (fi2.Exists)
                {
                    FileInfo f1 = new FileInfo(argArchivo);
                    f1.Delete();

                    fi2.CopyTo(argArchivo);

                    FileInfo fi3 = new FileInfo($"{argNuevoArchivo}");
                    fi3.Delete();
                }

            }
            catch (Exception er)
            {
                Console.WriteLine(er.Message);
                MessageBox.Show("Error " + er.Message);
                // Log error.
            }
            finally
            {
               // this.CopiaRealizada.Invoke(this, new ProcesoRealizadoEventArgs(true));
            }

        }


    }
}
