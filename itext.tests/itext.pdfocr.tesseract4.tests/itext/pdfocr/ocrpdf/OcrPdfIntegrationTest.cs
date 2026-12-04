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
using iText.Commons.Internal.Runtime;
using iText.Commons.Utils;
using iText.Kernel.Colors;
using iText.Kernel.Logs;
using iText.Kernel.Pdf;
using iText.Kernel.Utils;
using iText.Pdfocr;
using iText.Pdfocr.Logs;
using iText.Pdfocr.Tesseract4;
using iText.Pdfocr.Tesseract4.Exceptions;
using iText.Pdfocr.Tesseract4.Logs;
using iText.Test;
using iText.Test.Attributes;

namespace iText.Pdfocr.Ocrpdf {
    public abstract class OcrPdfIntegrationTest : IntegrationTestHelper {
        private static readonly String TARGET_DIRECTORY = GetTargetDirectory() + "OcrPdfIntegrationTest/";

        private static readonly String CMP_DIRECTORY = TEST_DOCUMENTS_DIRECTORY + "OcrPdfIntegrationTest/";

        private readonly AbstractTesseract4OcrEngine tesseractReader;

        private readonly String testType;

        public OcrPdfIntegrationTest(IntegrationTestHelper.ReaderType type) {
            tesseractReader = GetTesseractReader(type);
            this.testType = StringNormalizer.ToLowerCase(type.ToString());
        }

        [NUnit.Framework.OneTimeSetUp]
        public static void Init() {
            CreateOrClearDestinationFolder(TARGET_DIRECTORY);
        }

        [NUnit.Framework.SetUp]
        public virtual void InitTesseractProperties() {
            Tesseract4OcrEngineProperties ocrEngineProperties = new Tesseract4OcrEngineProperties();
            ocrEngineProperties.SetPathToTessData(GetTessDataDirectory());
            tesseractReader.SetTesseract4OcrEngineProperties(ocrEngineProperties);
        }

        [NUnit.Framework.Test]
        public virtual void BasicTest() {
            MakeSearchable("numbers");
        }

        [NUnit.Framework.Test]
        public virtual void PageRotationTest() {
            MakeSearchable("pageRotation");
        }

        [NUnit.Framework.Test]
        public virtual void TwoImagesTest() {
            MakeSearchable("2images");
        }

        [NUnit.Framework.Test]
        public virtual void TwoPagesTest() {
            MakeSearchable("2pages");
        }

        [NUnit.Framework.Test]
        public virtual void RotatedTest() {
            // Tesseract doesn't return textangle, that is why the resulting text is not rotated here
            MakeSearchable("rotated");
        }

        [NUnit.Framework.Test]
        public virtual void MixedRotationTest() {
            MakeSearchable("mixedRotation");
        }

        [NUnit.Framework.Test]
        public virtual void NotRecognizableTest() {
            MakeSearchable("notRecognizable");
        }

        [NUnit.Framework.Test]
        public virtual void ImageIntersectionTest() {
            MakeSearchable("imageIntersection");
        }

        [NUnit.Framework.Test]
        public virtual void WhiteTextTest() {
            // Not OCRed by tesseract
            MakeSearchable("whiteText");
        }

        [NUnit.Framework.Test]
        public virtual void ChangedImageProportionTest() {
            MakeSearchable("changedImageProportion");
        }

        [NUnit.Framework.Test]
        public virtual void TextWithImagesTest() {
            MakeSearchable("textWithImages");
        }

        [NUnit.Framework.Test]
        public virtual void InvisibleTextImageTest() {
            MakeSearchable("invisibleTextImage");
        }

        [NUnit.Framework.Test]
        public virtual void SkewedRotated45Test() {
            MakeSearchable("skewedRotated45");
        }

        [NUnit.Framework.Test]
        public virtual void MultiFilesTest() {
            IList<FileInfo> files = JavaUtil.ArraysAsList<FileInfo>(new FileInfo(TEST_IMAGES_DIRECTORY + "german_01.jpg"
                ), new FileInfo(TEST_IMAGES_DIRECTORY + "noisy_01.png"), new FileInfo(TEST_IMAGES_DIRECTORY + "nümbérs.jpg"
                ));
            String resultPdfPath = TARGET_DIRECTORY + "multiFiles_" + testType + ".pdf";
            String expectedPdfPath = CMP_DIRECTORY + "cmp_multiFiles.pdf";
            OcrPdfCreatorProperties properties = CreatorProperties("Text1", "Image1", DeviceCmyk.CYAN);
            OcrPdfCreator ocrPdfCreator = new OcrPdfCreator(tesseractReader, properties);
            using (PdfWriter writer = new PdfWriter(resultPdfPath)) {
                ocrPdfCreator.CreatePdf(files, writer).Close();
            }
            NUnit.Framework.Assert.IsNull(new CompareTool().CompareByContent(resultPdfPath, expectedPdfPath, GetTargetDirectory
                (), "diff_"));
        }

        [NUnit.Framework.Test]
        [LogMessage(KernelLogMessageConstant.JPXDECODE_FILTER_DECODING, LogLevel = LogLevelConstants.INFO)]
        [LogMessage(PdfOcrLogMessageConstant.CANNOT_OCR_IMAGE, LogLevel = LogLevelConstants.ERROR)]
        [LogMessage(Tesseract4LogMessageConstant.CANNOT_READ_INPUT_IMAGE, LogLevel = LogLevelConstants.ERROR)]
        public virtual void Jpeg2000Test() {
            Exception e = NUnit.Framework.Assert.Catch<PdfOcrInputTesseract4Exception>(() => MakeSearchableWithoutCompare
                ("jpeg2000"));
            String message = e.Message;
            // Exception message is each run unique and looks like
            // "pdfocr_img_f31dce56-6917-49ac-b437-92d296936f5413047335812688118701.jp2 format is not supported."
            message = ".jp2 " + message.Substring(message.IndexOf("format", StringComparison.Ordinal));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(PdfOcrTesseract4ExceptionMessageConstant.INCORRECT_INPUT_IMAGE_FORMAT
                , ".jp2"), message);
        }

        [NUnit.Framework.Test]
        [LogMessage(PdfOcrLogMessageConstant.CANNOT_OCR_IMAGE, LogLevel = LogLevelConstants.ERROR)]
        [LogMessage(Tesseract4LogMessageConstant.CANNOT_READ_INPUT_IMAGE, LogLevel = LogLevelConstants.ERROR)]
        public virtual void Jbig2Test() {
            Exception e = NUnit.Framework.Assert.Catch<PdfOcrInputTesseract4Exception>(() => MakeSearchableWithoutCompare
                ("jbig2"));
            String message = e.Message;
            // Exception message is each run unique and looks like
            // "pdfocr_img_55d1a7ff-de74-41ab-a72f-6876fb8ead471913987692833581352.jbig2 format is not supported."
            message = ".jbig2 " + message.Substring(message.IndexOf("format", StringComparison.Ordinal));
            NUnit.Framework.Assert.AreEqual(MessageFormatUtil.Format(PdfOcrTesseract4ExceptionMessageConstant.INCORRECT_INPUT_IMAGE_FORMAT
                , ".jbig2"), message);
        }

        private String MakeSearchableWithoutCompare(String fileName) {
            String path = TEST_PDFS_DIRECTORY + fileName + ".pdf";
            String resultPdfPath = TARGET_DIRECTORY + fileName + "_" + testType + ".pdf";
            DoOcrAndSavePdfToPath(tesseractReader, path, resultPdfPath, JavaCollectionsUtil.SingletonList<String>("eng"
                ), null, DeviceCmyk.MAGENTA, false, false);
            return resultPdfPath;
        }

        private void MakeSearchable(String fileName) {
            String resultPdfPath = MakeSearchableWithoutCompare(fileName);
            String expectedPdfPath = CMP_DIRECTORY + fileName + ".pdf";
            NUnit.Framework.Assert.IsNull(new CompareTool().CompareByContent(resultPdfPath, expectedPdfPath, GetTargetDirectory
                (), "diff_"));
        }

        private OcrPdfCreatorProperties CreatorProperties(String textLayerName, String imageLayerName, Color color
            ) {
            OcrPdfCreatorProperties ocrPdfCreatorProperties = new OcrPdfCreatorProperties();
            ocrPdfCreatorProperties.SetTextLayerName(textLayerName);
            ocrPdfCreatorProperties.SetTextColor(color);
            ocrPdfCreatorProperties.SetImageLayerName(imageLayerName);
            return ocrPdfCreatorProperties;
        }
    }
}
