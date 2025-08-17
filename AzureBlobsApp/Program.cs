
using Azure;
using Azure.Storage.Blobs;

var connectionStr = "DefaultEndpointsProtocol=https;AccountName=blobstoragetestemba;AccountKey=patAttpS2G8C2U2GQJ7nFmA7O+ybkdy59oqkA6cfuGCE5HGwA+wOGM90tOpF2MeZ+WvwJWgeAWUZ+AStFRvE4Q==;EndpointSuffix=core.windows.net";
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