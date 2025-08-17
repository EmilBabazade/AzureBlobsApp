
using Azure;
using Azure.Storage.Blobs;

var connectionStr = "secret";
var blobClient = new BlobServiceClient(connectionStr);
var containerName = "aytac";
BlobContainerClient containerClient;
try
{
    var resp = await blobClient.CreateBlobContainerAsync(containerName);
    containerClient = resp.Value;
}
catch(Exception)
{
    containerClient = blobClient.GetBlobContainerClient(containerName);
}
using FileStream fs = new("Capture.PNG", FileMode.Open, FileAccess.Read);
await containerClient.UploadBlobAsync(Guid.NewGuid().ToString(), fs);

await foreach(var blobItem in containerClient.GetBlobsAsync())
{
    Console.WriteLine(blobItem.Name);
}