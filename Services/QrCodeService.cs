using QRCoder;

namespace smartElevage_api.Services;

public class QrCodeService(IConfiguration config)
{
    public (string code, string publicUrl) Generate(Guid animalId)
    {
        var code = animalId.ToString("N")[..8]; // short 8-char token
        var baseUrl = config["App:BaseUrl"] ?? "https://smartelevage.ma";
        var publicUrl = $"{baseUrl}/q/{code}";
        return (code, publicUrl);
    }

    public byte[] GenerateQrImage(string publicUrl)
    {
        using var qrGenerator = new QRCodeGenerator();
        var qrData = qrGenerator.CreateQrCode(publicUrl, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrData);
        return qrCode.GetGraphic(20);
    }
}