using System;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;
using Minio;
using Minio.DataModel.Args;


namespace generatorPDF;
public class BirthdayCardGenerator
{
    public static void GeneratePDF(string mess, string nameis)
    {
        var date = DateTime.Now.ToString("MMMM-dd-yyyy-ss");
        QuestPDF.Settings.License = LicenseType.Community;

        string name = nameis;

        string message = mess;

        GenerateCard(name, message,date);
        Console.WriteLine($"✅ {name}-BirthdayCard-{date}.pdf");
    }

    public static async Task GenerateCard(string name, string message, string dateis)
    {
        

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A5.Landscape());
                page.Margin(40);
                page.Background(Colors.Yellow.Lighten3);
                page.DefaultTextStyle(x => x.FontSize(20));

                page.Content().Column(column =>
                {
                    column.Spacing(20);

                    column.Item().AlignCenter().Text("Happy Birthday!")
                        .Bold().FontSize(36).FontColor(Colors.Pink.Darken1);

                    column.Item().AlignCenter().Text($"Dear {name},")
                        .FontSize(24).FontColor(Colors.Blue.Medium);

                    column.Item().AlignCenter().Text(message)
                        .FontSize(20).Italic().FontColor(Colors.Black);

                    column.Item().AlignCenter().Text($"— Sent with love on {dateis}")
                        .FontSize(14).FontColor(Colors.Grey.Medium);
                });
            });
        })
        .GeneratePdf($"{name}-BirthdayCard-{dateis}.pdf");

        await SendToMinio($"{name}-BirthdayCard-{dateis}.pdf");
    }

    public static async Task SendToMinio(string filePath)
    {
        // MinIO server connection details
        var endpoint = "192.168.1.14:9000";
        var accessKey = "<minio-user";
        var secretKey = "<minio-passworf>";
        var bucketName = "bcards";
        var objectName = Path.GetFileName(filePath);

        try
        {
            var minio = new MinioClient()
                .WithEndpoint(endpoint)
                .WithCredentials(accessKey, secretKey)
                .WithSSL(false) // disable for localhost
                .Build();

            // Ensure bucket exists
            bool found = await minio.BucketExistsAsync(
                new BucketExistsArgs().WithBucket(bucketName));

            if (!found)
            {
                await minio.MakeBucketAsync(
                    new MakeBucketArgs().WithBucket(bucketName));
                Console.WriteLine($"🪣 Created bucket '{bucketName}'");
            }

            // Upload PDF
            await minio.PutObjectAsync(
                new PutObjectArgs()
                    .WithBucket(bucketName)
                    .WithObject(objectName)
                    .WithFileName(filePath)
                    .WithContentType("application/pdf"));

            Console.WriteLine($"📤 Uploaded to MinIO bucket '{bucketName}' as '{objectName}'");

            // Delete local file after upload
            File.Delete(filePath);
            Console.WriteLine($"🧹 Deleted local file: {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error uploading to MinIO: {ex.Message}");
        }
    }
}
