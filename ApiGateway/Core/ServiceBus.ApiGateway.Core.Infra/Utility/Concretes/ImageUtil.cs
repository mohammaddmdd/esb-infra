using ServiceBus.ApiGateway.Core.Infra.Uitlity.Core.Interfaces;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace ServiceBus.ApiGateway.Core.Infra.Utility.Concretes
{
    public class ImageUtil : IImageUtil
    {
        private byte[] ConvertToBytes(string base64String)
        {
            byte[] result = new byte[0];
            if (!string.IsNullOrWhiteSpace(base64String))
            {
                result = Convert.FromBase64String(base64String);
            }

            return result;
        }

        private string ConvertToBase64String(byte[] bytes)
        {
            string result = string.Empty;
            if (bytes != null && bytes.Length > 0)
            {
                result = Convert.ToBase64String(bytes);
            }
            return result;
        }

        private byte[] CompressToThumbnail(byte[] imageBytes, int photoWidth, int photoHeight)
        {
            if (imageBytes == null || imageBytes.Length == 0)
            {
                return new byte[0];
            }

            using (MemoryStream inStream = new MemoryStream())
            {
                inStream.Write(imageBytes, 0, imageBytes.Length);

                using (Image image = Image.FromStream(inStream))
                {

                    using (Image thumb = image.GetThumbnailImage(photoWidth, photoHeight, null, IntPtr.Zero))
                    {

                        using (MemoryStream outStream = new MemoryStream())
                        {
                            thumb.Save(outStream, ImageFormat.Jpeg);

                            return outStream.ToArray();
                        }
                    }
                }
            }
        }

        public string CompressToThumbnail(string base64String, int photoWidth, int photoHeight)
        {
            string result = string.Empty;

            if (string.IsNullOrWhiteSpace(base64String))
            {
                return result;
            }

            byte[] imgThumbBytes;
            byte[] imgBytes = ConvertToBytes(base64String);

            if (imgBytes == null || imgBytes.Length == 0)
            {
                return result;
            }

            try
            {
                using (MemoryStream inStream = new MemoryStream())
                {
                    inStream.Write(imgBytes, 0, imgBytes.Length);

                    using (Image image = Image.FromStream(inStream))
                    {

                        using (Image thumb = image.GetThumbnailImage(photoWidth, photoHeight, null,
                                IntPtr.Zero))
                        {

                            using (MemoryStream outStream = new MemoryStream())
                            {
                                thumb.Save(outStream, ImageFormat.Jpeg);

                                imgThumbBytes = outStream.ToArray();
                            }
                        }
                    }
                }

            }
            catch (System.Exception ex)
            {
                return null;
            }

            result = ConvertToBase64String(imgThumbBytes);

            return result;
        }

    }
}