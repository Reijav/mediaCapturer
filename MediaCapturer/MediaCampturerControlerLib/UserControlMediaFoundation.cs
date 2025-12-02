using Accord.Controls;
using MediaFoundation;
using MediaFoundation.Misc;
using MediaFoundation.ReadWrite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace MediaCampturerControlerLib
{


    public partial class UserControlMediaFoundation : UserControl
    {
        private IMFSourceReader _reader;
        private IMFSinkWriter _writer;
        private int _videoStreamIndex;
        private bool _isRecording = false;

        // Set the attribute to request video capture devices
        // Base attribute key
        public static readonly Guid MF_DEVSOURCE_ATTRIBUTE_SOURCE_TYPE =
            new Guid("C6E13360-30AC-11d0-A18C-00A0C9118956");

        // Video capture devices
        public static readonly Guid MF_DEVSOURCE_ATTRIBUTE_SOURCE_TYPE_VIDCAP_GUID =
            new Guid("e7e75e4c-039c-4410-815b-874bdc60025e");

        // private static readonly Guid MF_DEVSOURCE_ATTRIBUTE_SOURCE_TYPE_VIDCAP_GUID =  new Guid("e7e75e4c-039c-4410-815b-874bdc60025e");

        public UserControlMediaFoundation()
        {
            InitializeComponent();
        }

        IMFActivate[] devices;

        private void UserControlMediaFoundation_Load(object sender, EventArgs e)
        {

            MFExtern.MFStartup(0x20070, MFStartup.Full);

            IMFAttributes attributes;
            MFExtern.MFCreateAttributes(out attributes, 1);

            // Set the attribute for video capture devices
            attributes.SetGUID(
                MF_DEVSOURCE_ATTRIBUTE_SOURCE_TYPE,
                MF_DEVSOURCE_ATTRIBUTE_SOURCE_TYPE_VIDCAP_GUID);

            // Enumerate devices
            
            int count;
            MFExtern.MFEnumDeviceSources(attributes, out devices, out count);

            if (count == 0)
            {
                MessageBox.Show("No video capture devices found.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                string friendlyName;
                devices[i].GetAllocatedString(
                    MFAttributesClsid.MF_DEVSOURCE_ATTRIBUTE_FRIENDLY_NAME,
                    out friendlyName,
                    out _);

                listBox1.Items.Add($"{i}: {friendlyName}");
            }

            InitializeCamera();
        }





        private void InitializeCamera()
        {

            devices[0].ActivateObject(typeof(IMFMediaSource).GUID, out object source);

            // Crear lector de frames
            MFExtern.MFCreateSourceReaderFromMediaSource((IMFMediaSource)source, null, out _reader);

          
        }



        private void buttonGrabar_Click(object sender, EventArgs e)
        {
            if (_isRecording)
            {
                StopRecording();
            }
            else
            {
                StartRecording("captura.mp4");
            }
        }


        private void StartRecording(string fileName)
        {
            // Crear SinkWriter para grabar MP4 H.264
            MFExtern.MFCreateSinkWriterFromURL(fileName, null, null, out _writer);

            IMFMediaType outType;
            MFExtern.MFCreateMediaType(out outType);
            outType.SetGUID(MFAttributesClsid.MF_MT_MAJOR_TYPE, MFMediaType.Video);
            outType.SetGUID(MFAttributesClsid.MF_MT_SUBTYPE, MFMediaType.H264);
            outType.SetUINT32(MFAttributesClsid.MF_MT_AVG_BITRATE, 800000);
            outType.SetUINT32(MFAttributesClsid.MF_MT_INTERLACE_MODE, (int)MFVideoInterlaceMode.Progressive);
            MFExtern.MFSetAttributeSize(outType, MFAttributesClsid.MF_MT_FRAME_SIZE, 640, 480);
            MFExtern.MFSetAttributeRatio(outType, MFAttributesClsid.MF_MT_FRAME_RATE, 30, 1);

            _writer.AddStream(outType, out _videoStreamIndex);
            _writer.BeginWriting();

            _isRecording = true;
        }


        public Boolean SavingVideo()
        {
            return _isRecording;
        }

        private void StopRecording()
        {
            if (_isRecording)
            {
                _writer.Finalize_();
                _isRecording = false;
                MessageBox.Show("Grabación finalizada. Archivo guardado como captura.mp4");
            }
        }

        private int _width = 640;
        private int _height = 480;
        private void timerPreview_Tick(object sender, EventArgs e)
        {
            _reader.ReadSample((int)MF_SOURCE_READER.FirstVideoStream, 0,
                        out int _, out MF_SOURCE_READER_FLAG _, out long _, out IMFSample sample);

            if (sample == null) return;

            sample.ConvertToContiguousBuffer(out IMFMediaBuffer buffer);

            try
            {
                buffer.Lock(out IntPtr pBuffer, out int maxLen, out int currentLength);
                try
                {
                    // create bitmap matching the forced RGB32 output
                    Bitmap bmp = new Bitmap(_width, _height, PixelFormat.Format32bppArgb);
                    BitmapData bmpData = bmp.LockBits(new Rectangle(0, 0, _width, _height),
                                                      ImageLockMode.WriteOnly, bmp.PixelFormat);
                    try
                    {
                        int bytesPerImage = Math.Abs(bmpData.Stride) * _height;
                        int bytesToCopy = Math.Min(currentLength, bytesPerImage);

                        // 1) copy unmanaged -> managed
                        byte[] managed = new byte[bytesToCopy];
                        Marshal.Copy(pBuffer, managed, 0, bytesToCopy);

                        // 2) copy managed -> bitmap memory (IntPtr)
                        Marshal.Copy(managed, 0, bmpData.Scan0, bytesToCopy);
                    }
                    finally
                    {
                        bmp.UnlockBits(bmpData);
                    }

                    // show image (clone to detach from bmp object lifetime)
                    pictureBoxPreview.Image?.Dispose();
                    pictureBoxPreview.Image = (Bitmap)bmp.Clone();
                    bmp.Dispose();
                }
                finally
                {
                    buffer.Unlock();
                }

                // if recording, write the sample to sink writer
                if (_isRecording)
                {
                    _writer.WriteSample(_videoStreamIndex, sample);
                }
            }
            finally
            {
                if (sample != null) Marshal.ReleaseComObject(sample);
                if (buffer != null) Marshal.ReleaseComObject(buffer);
            }
        }
    }
}
