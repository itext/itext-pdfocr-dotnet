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
using Microsoft.Extensions.Logging;
using iText.Commons;
using iText.Commons.Utils;
using iText.Pdfocr.Onnx.Logs;
using Microsoft.ML.OnnxRuntime;

namespace iText.Pdfocr.Onnx {
    /// <summary>ONNX Runtime environment provider which also manages ONNX Runtime telemetry of pdfOCR.</summary>
    /// <remarks>
    /// ONNX Runtime environment provider which also manages ONNX Runtime telemetry of pdfOCR.
    /// <para />
    /// ONNX Runtime collects telemetry by default. PdfOCR disables it by default.
    /// This can be adjusted via
    /// <see cref="SetTelemetryEnabled(bool)"/>
    /// before the first OCR engine is created.
    /// If
    /// <c>ORT_DISABLE_TELEMETRY</c>
    /// environment variable is set, pdfOCR does not change the telemetry state
    /// and leaves the variable to ONNX Runtime.
    /// <para />
    /// Since telemetry is disabled via API after ONNX Runtime environment is created, ONNX Runtime may emit
    /// some initial events (e.g. process information) on environment creation, before the API can be called.
    /// On Linux and macOS, set
    /// <c>ORT_DISABLE_TELEMETRY=1</c>
    /// before the process starts to avoid sending initial events.
    /// On Windows,
    /// <c>ORT_DISABLE_TELEMETRY</c>
    /// is ignored by ONNX Runtime, so setting it does not disable telemetry.
    /// Keep the variable unset to let pdfOCR disable telemetry via the API. Initial events may still be recorded and sent.
    /// </remarks>
    public sealed class OrtEnvironmentProvider {
        private static readonly ILogger LOGGER = ITextLogManager.GetLogger(typeof(iText.Pdfocr.Onnx.OrtEnvironmentProvider));

        /// <summary>Name of the environment variable, which is read by ONNX Runtime on its environment creation.</summary>
        private const String ORT_DISABLE_TELEMETRY = "ORT_DISABLE_TELEMETRY";

        private static volatile bool isTelemetryEnabled = false;

        private static volatile bool isTelemetryConfigured = false;

        private OrtEnvironmentProvider() {
            // Private constructor will prevent the instantiation of this class directly.
        }

        /// <summary>
        /// Manages ONNX Runtime telemetry which is applied once per process,
        /// so it should be set before the first OCR engine is created.
        /// </summary>
        /// <remarks>
        /// Manages ONNX Runtime telemetry which is applied once per process,
        /// so it should be set before the first OCR engine is created.
        /// <para />
        /// Once telemetry is configured, the call is ignored and a warning is logged. The setting has no effect if
        /// <c>ORT_DISABLE_TELEMETRY</c>
        /// environment variable is set: pdfOCR leaves telemetry to ONNX Runtime,
        /// so telemetry may stay disabled even when
        /// <see langword="true"/>
        /// is passed.
        /// </remarks>
        /// <param name="enableTelemetry">
        /// 
        /// <see langword="true"/>
        /// to send telemetry on ONNX Runtime usage,
        /// <see langword="false"/>
        /// to disable it
        /// </param>
        public static void SetTelemetryEnabled(bool enableTelemetry) {
            // Not atomic with the check in getEnvironment(): a call that races with the creation of the first predictor
            // may be neither applied nor reported. This is accepted, because the setting is expected to be configured once
            // at startup, before any OCR engine is created, and the failure direction is safe (telemetry stays disabled).
            if (isTelemetryConfigured) {
                LOGGER.LogWarning(PdfOcrOnnxLogMessageConstant.ORT_TELEMETRY_IS_CONFIGURED);
                return;
            }
            iText.Pdfocr.Onnx.OrtEnvironmentProvider.isTelemetryEnabled = enableTelemetry;
        }

//\cond DO_NOT_DOCUMENT
        /// <summary>
        /// Gets ONNX Runtime environment and applies telemetry setting to it after the native environment is created.
        /// </summary>
        /// <returns>
        /// <see cref="Microsoft.ML.OnnxRuntime.OrtEnv"/>
        /// ONNX Runtime environment
        /// </returns>
        internal static OrtEnv GetEnvironment() {
            OrtEnv environment = OrtEnv.Instance();
            if (!isTelemetryConfigured) {
                String value = Environment.GetEnvironmentVariable(ORT_DISABLE_TELEMETRY);
                if (value == null) {
                    try {
                        if (iText.Pdfocr.Onnx.OrtEnvironmentProvider.isTelemetryEnabled) {
                            environment.EnableTelemetryEvents();
                        } else {
                            environment.DisableTelemetryEvents();
                        }
                    }
                    catch (OnnxRuntimeException e) {
                        LOGGER.LogWarning(
                            MessageFormatUtil.Format(PdfOcrOnnxLogMessageConstant.FAILED_TO_CONFIGURE_ORT_TELEMETRY, 
                            e.Message));
                    }
                }
                isTelemetryConfigured = true;
            }
            return environment;
        }
//\endcond
    }
}
