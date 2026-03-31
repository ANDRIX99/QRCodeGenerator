using System;
using System.Drawing;
using System.Drawing.Imaging;
using QRCoder;

Console.WriteLine("--- Generatore QR Code ---");
Console.WriteLine($"Inserisci il link: ");

string input = Console.ReadLine();

if (string.IsNullOrWhiteSpace(input))
{
    Console.WriteLine("Il link non può essere vuoto!");
    return;
}

// 1. Inizializza il generatore
using (QRCodeGenerator qrGenerator = new QRCodeGenerator())
{
    // 2. Crea i dati del QR (Livello di correzione errore 'Q' è un buon compromesso)
    QRCodeData qrCodeData = qrGenerator.CreateQrCode(input, QRCodeGenerator.ECCLevel.Q);

    // 3. Crea l'oggetto grafico (utilizziamo PngByteQRCode per massima compatibilità)
    PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
    byte[] qrCodeAsPngByteArr = qrCode.GetGraphic(20); // 20 è la dimensione dei pixel

    // 4. Salva il file sul disco
    string fileName = "mio_qrcode.png";
    File.WriteAllBytes(fileName, qrCodeAsPngByteArr);

    Console.WriteLine($"\nSuccesso! Il QR Code è stato salvato come: {Path.GetFullPath(fileName)}");
}