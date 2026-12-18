using System.Collections.Generic;
namespace BlazorDemos
{
    internal partial class SampleConfig
    {
        private static readonly string[] AztecNotificationDescription =
        {
            "Added support for Aztec Code, a compact 2D barcode commonly used for tickets, boarding passes, identity documents, and healthcare labels. Customize symbol forms, layers, error correction, display text, and export options"
        };

        private static readonly string[] StandardPdf417NotificationDescription =
        {
            "Added support for Standard PDF417 barcode, a high-capacity stacked two-dimensional symbology with built-in error correction for identification and logistics applications."
        };

        private static readonly string[] CompactPdf417NotificationDescription =
        {
            "Added support for Compact PDF417 barcode, a narrower PDF417 variant that omits the right row indicator for space-constrained labeling."
        };

        private static readonly string[] MacroPdf417NotificationDescription =
        {
            "Added support for Macro PDF417 barcode, enabling large data to be split across multiple linked PDF417 symbols using file ID and segment settings."
        };

        private static readonly string[] MicroPdf417NotificationDescription =
        {
            "Added support for MicroPDF417 barcode, a compact PDF417 variant designed for small-item marking with limited printing space."
        };

        public List<Sample> Barcode { get; set; } = new List<Sample>{
            new Sample
            {
                Name = "EAN-8",
                Category = "Linear Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/default-functionalities",
                FileName = "DefaultFunctionalities.razor",
                MetaTitle = "Blazor Barcodes Examples - EAN-8 | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - EAN-8 Default Functionalities",
                MetaDescription = "See how the Syncfusion Blazor EAN-8 barcode generates compact retail codes with size options and check digit validation for reliable small-package scanning",
                CustomCanonicalUrl = "https://www.syncfusion.com/blazor-components/blazor-barcode"
            },
            new Sample
            {
                Name = "EAN-13",
                Category = "Linear Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/ean-13",
                FileName = "Ean13.razor",
                MetaTitle = "Blazor Barcodes Examples - EAN-13 | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - EAN-13",
                MetaDescription = "See how the Syncfusion Blazor EAN-13 barcode creates standard product IDs with country codes and check digits to ensure compliant retail labeling and scanning"
            },
            new Sample
            {
                Name = "Code 128",
                Category = "Linear Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/code-128",
                FileName = "Code128.razor",
                MetaTitle = "Blazor Barcodes Examples - Code 128 | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Code 128",
                MetaDescription = "See how the Syncfusion Blazor Code 128 barcode offers high-density numeric encoding with subset selection and check digit to improve logistics labeling"
            },
            new Sample
            {
                Name = "Code 128A",
                Category = "Linear Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/code-128a",
                FileName = "Code128A.razor",
                MetaTitle = "Blazor Barcodes Examples - Code 128A | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Code 128A",
                MetaDescription = "See how the Syncfusion Blazor Code 128A encodes uppercase and control codes with check digit support and formatting options for documentation barcodes"
            },
            new Sample
            {
                Name = "Code 128B",
                Category = "Linear Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/code-128b",
                FileName = "Code128B.razor",
                MetaTitle = "Blazor Barcodes Examples - Code 128B | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Code 128B",
                MetaDescription = "See how the Syncfusion Blazor Code 128B barcode encodes mixed-case text with compact sizing and error checking, ideal for retail and inventory labeling"
            },
            new Sample
            {
                Name = "Code 128C",
                Category = "Linear Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/code-128c",
                FileName = "Code128C.razor",
                MetaTitle = "Blazor Barcodes Examples - Code 128C | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Code 128C",
                MetaDescription = "See how the Syncfusion Blazor Code 128C barcode encodes paired digits for compact numeric storage with automatic check digit calculation for logistics"
            },
             new Sample
            {
                Name = "UPC-A",
                Category = "Linear Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/upc-a",
                FileName = "UpcA.razor",
                MetaTitle = "Blazor Barcodes Examples - UPC-A | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - UPC-A",
                MetaDescription = "See how the Syncfusion Blazor UPC-A barcode generates 12-digit barcodes with automatic check digit calculation and sizing to support point-of-sale scanning"
            },
            new Sample
            {
                Name = "UPC-E",
                Category = "Linear Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/upc-e",
                FileName = "UpcE.razor",
                MetaTitle = "Blazor Barcodes Examples - UPC-E | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - UPC-E",
                MetaDescription = "See how the Syncfusion Blazor UPC-E barcode generates compact 8 digit codes with zero suppression and check digit support for efficient small package labeling."
            },
            new Sample
            {
                Name = "Code 32",
                Category = "Linear Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/code-32",
                FileName = "Code32.razor",
                MetaTitle = "Blazor Barcodes Examples - Code 32 | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Code 32",
                MetaDescription = "See how the Syncfusion Blazor Code 32 barcode creates Italian pharma codes with check digit calculation and formatting options to meet regulatory needs"
            },
            new Sample
            {
                Name = "Code 39",
                Category = "Linear Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/code-39",
                FileName = "Code39.razor",
                MetaTitle = "Blazor Barcodes Examples - Code 39 | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Code 39",
                MetaDescription = "See how the Syncfusion Blazor Code 39 barcode encodes alphanumeric data with full character support, sizing options, and checks for robust inventory labeling"
            },
            new Sample
            {
                Name = "Extended Code 39",
                Category = "Linear Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/extended-code-39",
                FileName = "Code39Extension.razor",
                MetaTitle = "Blazor Barcodes - Extended Code 39 | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Extended Code 39",
                MetaDescription = "See how the Syncfusion Blazor Extended Code 39 encodes full ASCII with checksum support and customization to increase data density for complex labeling"
            },
            new Sample
            {
                Name = "Code 93",
                Category = "Linear Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/code-93",
                FileName = "Code93.razor",
                MetaTitle = "Blazor Barcodes Examples - Code 93 | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Code 93",
                MetaDescription = "See how the Syncfusion Blazor Code 93 barcode delivers high-density alphanumeric encoding with checksum and compact layout for secure inventory tagging"
            },
            
            new Sample
            {
                Name = "Codabar",
                Category = "Linear Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/codabar",
                FileName = "Codabar.razor",
                MetaTitle = "Blazor Barcodes Examples - Codabar | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Codabar",
                MetaDescription = "See how the Syncfusion Blazor Codabar barcode supports healthcare encoding with customizable start/stop characters and self-checking for reliable scanning"
            },            
           
            new Sample
            {
                Name = "GS1 Code128",
                Category = "GS1 Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/gs1-code128",
                FileName = "GS1Code128.razor",
                MetaTitle = "Blazor Barcodes Examples - GS1 Code128 | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - GS1 Code128",
                MetaDescription = "Generate GS1-128 barcodes in Blazor that encode GS1 application identifiers with automatic check digits for supply chain and logistics labeling.",
            },
            new Sample
            {
                Name = "ITF-14",
                Category = "GS1 Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/itf-14",
                FileName = "GS1ITF14.razor",
                MetaTitle = "Blazor Barcodes Examples - GS1 ITF 14 | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - GS1 ITF 14",
                MetaDescription = "Create ITF-14 barcodes in Blazor for shipping cartons and cases, with bearer bars and check digit support for reliable logistics scanning.",
            },
            new Sample
            {
                Name = "GS1 DataBar Omnidirectional",
                Category = "GS1 Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/gs1-databar-omnidirectional",
                FileName = "GS1DatabarOmnidirectional.razor",
                MetaTitle = "Blazor GS1 DataBar Omnidirectional Examples | Barcodes | Syncfusion",
                HeaderText = "Blazor Barcode Example - GS1 DataBar Omnidirectional",
                MetaDescription = "Render GS1 DataBar Omnidirectional barcodes in Blazor to encode a 14-digit GTIN in a compact symbol that scans in any direction at retail checkout.",
            },
             new Sample
            {
                Name = "GS1 DataBar Stacked",
                Category = "GS1 Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/gs1-databar-stacked",
                FileName = "GS1DatabarStacked.razor",
                MetaTitle = "Blazor GS1 DataBar Stacked Examples | Barcodes | Syncfusion",
                HeaderText = "Blazor Barcode Example - GS1 DataBar Stacked",
                MetaDescription = "Render GS1 DataBar Stacked barcodes in Blazor, a two-row version of DataBar that encodes a GTIN in a narrower symbol for small product labels.",
            },
            new Sample
            {
                Name = "GS1 DataBar Stacked Omnidirectional",
                Category = "GS1 Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/gs1-databar-stacked-omnidirectional",
                FileName = "GS1DatabarStackedOmniDirectional.razor",
                MetaTitle = "Blazor GS1 DataBar Stacked Omnidirectional | Syncfusion",
                HeaderText = "Blazor Barcode Example - GS1 DataBar Stacked Omnidirectional",
                MetaDescription = "Render GS1 DataBar Stacked Omnidirectional barcodes in Blazor, a two-row symbol for omnidirectional scanning of GTINs on small or curved items.",
            },
            new Sample
            {
                Name = "GS1 DataBar Limited",
                Category = "GS1 Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/gs1-databar-limited",
                FileName = "GS1DataBarLimited.razor",
                MetaTitle = "Blazor GS1 DataBar Limited Examples | Barcodes | Syncfusion",
                HeaderText = "Blazor Barcode Example - GS1 DataBar Limited",
                MetaDescription = "Render GS1 DataBar Limited barcodes in Blazor to encode a GTIN beginning with 0 or 1 in a compact symbol for small items not scanned omnidirectionally.",
            },
            new Sample
            {
                Name = "GS1 DataBar Expanded",
                Category = "GS1 Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/gs1-databar-expanded",
                FileName = "GS1DataBarExpanded.razor",
                MetaTitle = "Blazor GS1 DataBar Expanded Examples | Barcodes | Syncfusion",
                HeaderText = "Blazor Barcode Example - GS1 DataBar Expanded",
                MetaDescription = "Render GS1 DataBar Expanded barcodes in Blazor to encode a GTIN plus extra data like weight, expiry date, or lot number using GS1 application identifiers.",
            }, 
            new Sample
            {
                Name = "GS1 DataBar Expanded Stacked",
                Category = "GS1 Barcodes",
                Directory = "Barcodes/Barcode",
                Url = "barcodes/gs1-databar-expanded-stacked",
                FileName = "GS1DataBarExpandedStacked.razor",
                MetaTitle = "Blazor GS1 DataBar Expanded Stacked | Barcodes | Syncfusion",
                HeaderText = "Blazor Barcode Example - GS1 DataBar Expanded Stacked",
                MetaDescription = "Render GS1 DataBar Expanded Stacked barcodes in Blazor, a multi-row version of DataBar Expanded that fits GS1 application data on narrow labels.",
            }
        };

        public List<Sample> BarcodeQRCode { get; set; } = new List<Sample>{
            new Sample
            {
                Name = "QR Code",
                Directory = "Barcodes/QRCodeGenerator",
                Url = "barcodes/qr-code",
                FileName = "QRCode.razor",
                MetaTitle = "Blazor Barcodes Examples - QR Code | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - QR Code",
                MetaDescription = "See how the Syncfusion Blazor QR Code generates high-capacity 2D codes with error correction for URLs, text, and data encoding with customizable sizing"
            },
            new Sample
            {
                Name = "QR Code with Logo",
                Directory = "Barcodes/QRCodeGenerator",
                Url = "barcodes/qr-code-with-logo",
                FileName = "QRCodeWithLogo.razor",
                MetaTitle = "Blazor QR Code with Logo Examples | Syncfusion",
                HeaderText = "Blazor Barcode Example - QR Code with Logo",
                MetaDescription = "See how the Syncfusion Blazor QR Code with embedded logo maintains scannability while adding branding to 2D codes with customizable logo positioning"
            },
            new Sample
            {
                Name = "GS1 QR Code",
				Directory = "Barcodes/QRCodeGenerator",
                Url = "barcodes/gs1-qr-code",
                FileName = "GS1QRCode.razor",
                MetaTitle = "Blazor Barcodes Examples - GS1 QR Code | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - GS1 QR Code",
                MetaDescription = "See how the Syncfusion Blazor GS1 QR Code encodes GS1 application identifiers in 2D format for enhanced supply chain traceability",
            }
        };

        public List<Sample> BarcodeDataMatrix { get; set; } = new List<Sample>{
            new Sample
            {
                Name = "Data Matrix",
                Directory = "Barcodes/DataMatrixGenerator",
                Url = "barcodes/data-matrix",
                FileName = "DataMatrix.razor",
                MetaTitle = "Blazor Barcodes Examples - Data Matrix | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Data Matrix",
                MetaDescription = "See how the Syncfusion Blazor Data Matrix generates compact 2D codes with strong error correction and sizing options for marking small items for robust scanning"
            },
            new Sample
            {
                Name = "GS1 Data Matrix",
				Directory = "Barcodes/DataMatrixGenerator",
                Url = "barcodes/gs1-data-matrix",
                FileName = "GS1DataMatrix.razor",
                MetaTitle = "Blazor GS1 Data Matrix Examples | Syncfusion",
                HeaderText = "Blazor Barcode Example - GS1 Data Matrix",
                MetaDescription = "See how the Syncfusion Blazor GS1 Data Matrix encodes GS1 application identifiers in 2D format with strong error correction for supply chain tracking",
            }
        };

        public List<Sample> BarcodeAztec { get; set; } = new List<Sample>{
            new Sample
            {
                Name = "Aztec Code",
                Type = SampleType.New,
                Directory = "Barcodes/AztecGenerator",
                Url = "barcodes/aztec",
                FileName = "Aztec.razor",
                MetaTitle = "Blazor Barcodes Examples - Aztec Code | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Aztec Code",
                MetaDescription = "See how the Syncfusion Blazor Aztec barcode generates compact 2D codes with high data capacity and reliable scanning.",
                NotificationDescription = AztecNotificationDescription
            }
        };

        public List<Sample> BarcodeDotCode { get; set; } = new List<Sample>{
			  new Sample
			{
				Name = "DotCode",
                Directory = "Barcodes/DotCodeGenerator",
				Url = "barcodes/dot-code",
				FileName = "DotCode.razor",
				MetaTitle = "Blazor Barcodes Examples - DotCode | Barcodes Demos | Syncfusion",
				HeaderText = "Blazor Barcode Example - DotCode",
				MetaDescription = "See how the Syncfusion Blazor DotCode encodes data in compact dot matrix format for high-density product and regulatory labeling",
			},
			new Sample
            {
                Name = "GS1 DotCode",
				Directory = "Barcodes/DotCodeGenerator",
                Url = "barcodes/gs1-dotcode",
                FileName = "GS1DotCode.razor",
                MetaTitle = "Blazor Barcodes Examples - GS1 DotCode | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - GS1 DotCode",
                MetaDescription = "See how the Syncfusion Blazor GS1 DotCode encodes GS1 data in compact dot matrix format for high-density product and regulatory labeling",
            }
        };

        public List<Sample> BarcodePdf417 { get; set; } = new List<Sample>{
            new Sample
            {
                Name = "Standard PDF417",
                Type = SampleType.New,
                Directory = "Barcodes/PDF417Generator",
                Url = "barcodes/pdf417",
                FileName = "StandardPdf417.razor",
                MetaTitle = "Blazor Barcodes Examples - Standard PDF417 | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Standard PDF417",
                MetaDescription = "See how the Syncfusion Blazor Standard PDF417 encodes large data in a stacked 2D symbology with error correction",
                NotificationDescription = StandardPdf417NotificationDescription
            },
            new Sample
            {
                Name = "Compact PDF417",
                Type = SampleType.New,
                Directory = "Barcodes/PDF417Generator",
                Url = "barcodes/compact-pdf417",
                FileName = "CompactPdf417.razor",
                MetaTitle = "Blazor Barcodes Examples - Compact PDF417 | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Compact PDF417",
                MetaDescription = "See how the Syncfusion Blazor Compact PDF417 reduces symbol width for space-constrained labeling",
                NotificationDescription = CompactPdf417NotificationDescription
            },
            new Sample
            {
                Name = "Macro PDF417",
                Type = SampleType.New,
                Directory = "Barcodes/PDF417Generator",
                Url = "barcodes/macro-pdf417",
                FileName = "MacroPdf417.razor",
                MetaTitle = "Blazor Barcodes Examples - Macro PDF417 | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - Macro PDF417",
                MetaDescription = "See how the Syncfusion Blazor Macro PDF417 splits large data across multiple linked symbols using file ID and segment settings",
                NotificationDescription = MacroPdf417NotificationDescription
            },
            new Sample
            {
                Name = "MicroPDF417",
                Type = SampleType.New,
                Directory = "Barcodes/PDF417Generator",
                Url = "barcodes/micro-pdf417",
                FileName = "MicroPdf417.razor",
                MetaTitle = "Blazor Barcodes Examples - MicroPDF417 | Barcodes Demos | Syncfusion",
                HeaderText = "Blazor Barcode Example - MicroPDF417",
                MetaDescription = "See how the Syncfusion Blazor MicroPDF417 encodes small data in a compact PDF417 variant for limited print areas",
                NotificationDescription = MicroPdf417NotificationDescription
            }
        };
    }
}

