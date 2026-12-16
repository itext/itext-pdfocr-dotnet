/*
This file is part of the iText (R) project.
Copyright (c) 1998-2026 Apryse Group NV
Authors: Apryse Software.

This program is offered under a commercial and under the AGPL license.
For commercial licensing, contact us at https://itextpdf.com/sales.  For AGPL licensing, see below.

AGPL licensing:
This program is free software: you can redistribute it and/or modify
it under the terms of the GNU Affero General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU Affero General Public License for more details.

You should have received a copy of the GNU Affero General Public License
along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Extensions.Logging;
using iText.Commons;
using iText.Commons.Utils;
using iText.IO.Image;
using iText.IO.Source;
using iText.IO.Util;
using iText.Pdfocr.Exceptions;
using iText.Pdfocr.Logs;

namespace iText.Pdfocr.Util {
    /// <summary>Utility class to handle tiff images.</summary>
    public sealed class TiffImageUtil {
        private static readonly ILogger LOGGER = ITextLogManager.GetLogger(typeof(iText.Pdfocr.Util.TiffImageUtil)
            );

        private TiffImageUtil() {
        }

        // Private constructor will prevent the instantiation of this class directly.
        /// <summary>Retrieves all images from a TIFF file.</summary>
        /// <param name="inputFile">TIFF file to retrieve images from</param>
        /// <returns>
        /// the list of
        /// <see cref="IronSoftware.Drawing.AnyBitmap"/>
        /// 's in the TIFF file
        /// </returns>
        public static IList<IronSoftware.Drawing.AnyBitmap> GetAllImages(FileInfo inputFile) {
            try {
                IronSoftware.Drawing.AnyBitmap originalImage = IronSoftware.Drawing.AnyBitmap.FromFile(inputFile.FullName);
                return new List<IronSoftware.Drawing.AnyBitmap>(originalImage.GetAllFrames);
            } catch (Exception e) {
                LOGGER.LogError(MessageFormatUtil.Format(
                    PdfOcrLogMessageConstant.CANNOT_RETRIEVE_PAGES_FROM_IMAGE, inputFile.FullName, e.Message));
            }

            return new List<IronSoftware.Drawing.AnyBitmap>();
        }
        
        /// <summary>Retrieves all images from a TIFF file.</summary>
        /// <param name="inputImage">TIFF stream to retrieve images from</param>
        /// <returns>
        /// the list of
        /// <see cref="IronSoftware.Drawing.AnyBitmap"/>
        /// 's in the TIFF stream
        /// </returns>
        public static IList<IronSoftware.Drawing.AnyBitmap> GetAllImages(MemoryStream inputImage) {
            try {
                IronSoftware.Drawing.AnyBitmap originalImage = IronSoftware.Drawing.AnyBitmap.FromStream(inputImage);
                inputImage.Reset();
                return new List<IronSoftware.Drawing.AnyBitmap>(originalImage.GetAllFrames);
            } catch (Exception e) {
                LOGGER.LogError(MessageFormatUtil.Format(
                    PdfOcrLogMessageConstant.CANNOT_RETRIEVE_PAGES_FROM_IMAGE_STREAM, e.Message));
            }

            return new List<IronSoftware.Drawing.AnyBitmap>();
        }

        /// <summary>Checks whether image type is TIFF.</summary>
        /// <param name="inputImage">
        /// input
        /// <see cref="System.IO.FileInfo"/>
        /// to check for TIFF image type
        /// </param>
        /// <returns>
        /// 
        /// <see langword="true"/>
        /// if provided image is TIFF image,
        /// <see langword="false"/>
        /// otherwise
        /// </returns>
        public static bool IsTiffImage(FileInfo inputImage) {
            return GetImageType(inputImage) == ImageType.TIFF;
        }
        
        /// <summary>Checks whether image type is TIFF.</summary>
        /// <param name="inputImage">
        /// input
        /// <see cref="System.IO.MemoryStream"/>
        /// to check for TIFF image type
        /// </param>
        /// <returns>
        /// 
        /// <see langword="true"/>
        /// if provided image is TIFF image,
        /// <see langword="false"/>
        /// otherwise
        /// </returns>
        public static bool IsTiffImage(MemoryStream inputImage)
        {
            return GetImageType(inputImage) == ImageType.TIFF;
        }

        /// <summary>Gets the image type.</summary>
        /// <param name="inputImage">
        /// input
        /// <see cref="System.IO.FileInfo"/>
        /// to get image type for
        /// </param>
        /// <returns>
        /// image type
        /// <see cref="iText.IO.Image.ImageType"/>
        /// </returns>
        public static ImageType GetImageType(FileInfo inputImage) {
            ImageType type;
            try {
                type = ImageTypeDetector.DetectImageType(UrlUtil.ToURL(inputImage.FullName));
            }
            catch (Exception e) {
                LOGGER.LogError(MessageFormatUtil.Format(PdfOcrLogMessageConstant.CANNOT_READ_INPUT_IMAGE, e.Message));
                throw new PdfOcrInputException(MessageFormatUtil.Format(
                    PdfOcrExceptionMessageConstant.CANNOT_READ_INPUT_IMAGE_PARAMS, inputImage.FullName));
            }
            return type;
        }
        
        /// <summary>Gets the image type.</summary>
        /// <param name="inputImage">
        /// input
        /// <see cref="System.IO.MemoryStream"/>
        /// to get image type for
        /// </param>
        /// <returns>
        /// image type
        /// <see cref="iText.IO.Image.ImageType"/>
        /// </returns>
        public static ImageType GetImageType(MemoryStream inputImage) {
            ImageType type;
            try {
                type = ImageTypeDetector.DetectImageType(inputImage);
                inputImage.Reset();
            }
            catch (Exception e) {
                LOGGER.LogError(MessageFormatUtil.Format(PdfOcrLogMessageConstant.CANNOT_READ_INPUT_IMAGE, e.Message));
                throw new PdfOcrInputException(PdfOcrExceptionMessageConstant.CANNOT_READ_INPUT_IMAGE_PARAMS).SetMessageParams("");
            }
            return type;
        }
        
        /// <summary>Counts number of pages in the provided tiff image.</summary>
        /// <param name="inputImage">
        /// input image
        /// <see cref="System.IO.FileInfo"/>
        /// </param>
        /// <returns>number of pages in the provided TIFF image</returns>
        public static int GetNumberOfPageTiff(FileInfo inputImage) {
            RandomAccessFileOrArray raf = new RandomAccessFileOrArray(
                new RandomAccessSourceFactory().CreateBestSource(inputImage.FullName));
            int numOfPages = TiffImageData.GetNumberOfPages(raf);
            raf.Close();
            return numOfPages;
        }
    }
}
