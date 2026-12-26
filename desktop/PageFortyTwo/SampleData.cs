namespace PageFortyTwo;

public sealed record ProjectData(
    string Name,
    IReadOnlyList<string> Periods,
    IReadOnlyList<Document> MainDocuments,
    IReadOnlyList<Document> Files);

public sealed record CompanyData(string Name, IReadOnlyList<string> Sites, IReadOnlyList<ProjectData> Projects);

public static class SampleData
{
    public static IReadOnlyList<CompanyData> Companies { get; } =
    [
        new("PT Aruna Lestari", ["Kalimantan Timur", "Kalimantan Selatan"],
        [
            new("RKL-RPL · Semester II 2026", ["Semester I 2026", "Semester II 2026"],
                [new("Laporan Pelaksanaan.docx", "OneDrive", "Today at 10:24", "Bab III / Hasil Pemantauan",
                    "Hasil Pemantauan Kualitas Air Permukaan\n\nPengambilan sampel dilakukan di dua titik pantau, yaitu hulu dan hilir Sungai A. Hasil pengujian disajikan per titik pantau.")],
                [
                    new("Hasil Uji Air Sungai.pdf", "OneDrive", "Yesterday", "Page 3 / Hulu, 12 August 2026",
                        "Hasil pengujian air permukaan\n\nTSS     32 mg/L\nMerkuri     <0,0005 mg/L\nDebit     [kosong]"),
                    new("Data Pemantauan.xlsx", "OneDrive", "22 Dec", "Air Permukaan / B4:C5",
                        "Titik pantau     TSS (mg/L)\nHulu                  32\nHilir                   45"),
                    new("Persetujuan Lingkungan.pdf", "Google Drive", "18 Dec", "Page 12 / Lingkup pemantauan",
                        "Pemantauan kualitas air permukaan dilakukan di bagian hulu dan hilir Sungai A."),
                    new("Peta Titik Pantau.pdf", "OneDrive", "16 Dec", "Page 1 / Legenda",
                        "AP-01     Hulu Sungai A\nAP-02     Hilir Sungai A")
                ]),
            new("AMDAL", [],
                [
                    new("Kerangka Acuan.docx", "OneDrive", "3 Dec", "Bab 1 / Pendahuluan",
                        "Kerangka Acuan\n\nPenyusunan dokumen lingkungan hidup untuk rencana kegiatan."),
                    new("ANDAL.docx", "OneDrive", "10 Dec", "Bab 4 / Rencana kegiatan",
                        "Analisis Dampak Lingkungan\n\nRencana kegiatan dan dampak penting yang diperkirakan terjadi."),
                    new("RKL-RPL.docx", "OneDrive", "12 Dec", "Bab 1 / Pendahuluan",
                        "Rencana Pengelolaan dan Pemantauan Lingkungan Hidup\n\nBentuk pengelolaan dan pemantauan lingkungan hidup.")
                ],
                [
                    new("Dokumen Lingkungan.pdf", "OneDrive", "9 Dec", "Page 2 / Ringkasan",
                        "Ringkasan dokumen lingkungan hidup."),
                    new("Peta Lokasi.pdf", "Google Drive", "8 Dec", "Page 1 / Legenda",
                        "AP-01     Hulu Sungai A\nAP-02     Hilir Sungai A")
                ]),
            new("RINTEK", [],
                [new("Laporan RINTEK.docx", "OneDrive", "20 Nov", "Bab 1 / Pendahuluan",
                    "Rencana Induk Teknis\n\nUraian teknis kegiatan.")],
                [new("Persetujuan Lingkungan.pdf", "Google Drive", "18 Dec", "Page 12 / Lingkup pemantauan",
                    "Pemantauan kualitas air permukaan dilakukan di bagian hulu dan hilir Sungai A.")]),
            new("PERTEK Emisi", [],
                [new("Laporan PERTEK Emisi.docx", "OneDrive", "15 Nov", "Bab 2 / Hasil",
                    "Persetujuan Teknis Emisi\n\nHasil pengujian emisi.")],
                [new("Persetujuan Lingkungan.pdf", "Google Drive", "18 Dec", "Page 12 / Lingkup pemantauan",
                    "Pemantauan kualitas air permukaan dilakukan di bagian hulu dan hilir Sungai A.")])
        ]),
        new("PT Bumi Lestari Mandiri", ["Kalimantan Barat"],
        [
            new("RKL-RPL · Semester I 2026", ["Semester I 2026"],
                [new("Laporan Pelaksanaan.docx", "OneDrive", "12 Aug", "Bab III / Hasil Pemantauan",
                    "Hasil Pemantauan Kualitas Air Permukaan\n\nPengambilan sampel dilakukan di dua titik pantau.")],
                [
                    new("Hasil Uji Air Sungai.pdf", "OneDrive", "10 Aug", "Page 2 / Hulu",
                        "Hasil pengujian air permukaan\n\nTSS     28 mg/L\nMerkuri     <0,0005 mg/L"),
                    new("Peta Titik Pantau.pdf", "OneDrive", "8 Aug", "Page 1 / Legenda",
                        "AP-01     Hulu Sungai A\nAP-02     Hilir Sungai A")
                ])
        ])
    ];
}
