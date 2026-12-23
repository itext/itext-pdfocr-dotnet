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
using iText.Pdfocr.Onnx.Logs;
using iText.Pdfocr.Onnx.Orientation;
using iText.Test;
using iText.Test.Attributes;

namespace iText.Pdfocr.Onnx {
    [NUnit.Framework.Category("UnitTest")]
    public class OrtEnvironmentProviderTest : ExtendedITextTest {
        private static readonly String BASE_DIRECTORY = iText.Test.TestUtil.GetParentProjectDirectory(NUnit.Framework.TestContext
            .CurrentContext.TestDirectory) + "/resources/itext/pdfocr/";

        private static readonly String MOBILENETV3 = BASE_DIRECTORY + "models/mobilenet_v3_small_crop_orientation-5620cf7e.onnx";

        [NUnit.Framework.Test]
        [LogMessage(PdfOcrOnnxLogMessageConstant.ORT_TELEMETRY_IS_CONFIGURED)]
        public virtual void TelemetryIsConfiguredAfterPredictorCreationTest() {
            // This call makes sense if this test was the first one to be executed in the current process.
            // Otherwise, the telemetry might have already been configured.
            IOrientationPredictor orientationPredictor = OnnxOrientationPredictor.MobileNetV3(MOBILENETV3);
            orientationPredictor.Close();
            // Second call will log after telemetry is configured.
            NUnit.Framework.Assert.DoesNotThrow(() => OrtEnvironmentProvider.SetTelemetryEnabled(false));
        }
    }
}
