using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseCors();

var folderSnapshots = new Dictionary<string, Dictionary<string, FileState>>();

app.MapPost("/api/snapshot", ([FromBody] SnapshotRequest request) =>
{
    var path = request.FolderPath;

    if (!Directory.Exists(path))
    {
        return Results.BadRequest("Folder does not exist.");
    }

    var currentDiscoveredFiles = Directory.GetFiles(path)
        .Select(f => new FileInfo(f))
        .ToList();

    var currentSnapshot = new Dictionary<string, FileState>();
    var changes = new List<FileChangeDto>();

    folderSnapshots.TryGetValue(path, out var previousSnapshot);

    foreach (var file in currentDiscoveredFiles)
    {
        int targetVersion = 1;
        string changeType = "Baseline (Unchanged)";

        if (previousSnapshot != null)
        {
            if (!previousSnapshot.TryGetValue(file.Name, out var previousState))
            {
                changeType = "Created";
                targetVersion = 1;
            }
            else if (file.LastWriteTime > previousState.LastModified)
            {
                changeType = "Modified";
                targetVersion = previousState.Version + 1;
            }
            else
            {
                changeType = "Unchanged";
                targetVersion = previousState.Version;
            }
        }

        var newState = new FileState(file.LastWriteTime, targetVersion);
        currentSnapshot[file.Name] = newState;

        changes.Add(new FileChangeDto(file.Name, changeType, targetVersion, DateTime.Now));
    }

    if (previousSnapshot != null)
    {
        foreach (var previous in previousSnapshot)
        {
            if (!currentSnapshot.ContainsKey(previous.Key))
            {
                changes.Add(new FileChangeDto(previous.Key, "Deleted", previous.Value.Version, DateTime.Now));
            }
        }
    }

    folderSnapshots[path] = currentSnapshot;

    return Results.Ok(changes);
});

app.Run();

public record FileState(DateTime LastModified, int Version);


public record SnapshotRequest(string FolderPath);
public record FileChangeDto(string FileName, string ChangeType, int Version, DateTime Timestamp);