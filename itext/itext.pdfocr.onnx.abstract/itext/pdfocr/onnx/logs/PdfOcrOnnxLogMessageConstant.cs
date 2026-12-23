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

namespace iText.Pdfocr.Onnx.Logs {
    /// <summary>Class that bundles all the log message templates as constants.</summary>
    public sealed class PdfOcrOnnxLogMessageConstant {
        public const String FAILED_TO_CONFIGURE_ORT_TELEMETRY = "Failed to configure ONNX Runtime telemetry: {0}";

        public const String ORT_TELEMETRY_IS_CONFIGURED = "ONNX Runtime telemetry is already configured " + "for the current process. Further telemetry configuration calls have no effect.";

        private PdfOcrOnnxLogMessageConstant() {
        }
        // Private constructor will prevent the instantiation of this class directly.
    }
}
