var cameraIds = new[] { "CAM-001", "CAM-002", "CAM-003" };

var tasks = cameraIds.Select(cameraId => SimulateCameraAsync(cameraId));

await Task.WhenAll(tasks);

static async Task SimulateCameraAsync(string cameraId)
{
    for (var i = 1; i <= 5; i++)
    {
        Console.WriteLine(
            $"{DateTime.UtcNow:HH:mm:ss.fff} | {cameraId} | Event #{i}");

        await Task.Delay(Random.Shared.Next(500, 1500));
    }
}