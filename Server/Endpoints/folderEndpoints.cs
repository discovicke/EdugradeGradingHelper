using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Server.Services;
using Server.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Server.Endpoints
{
    public static class FolderEndpoints
    {
        public static void ConfigureFolderEndpoints(this WebApplication app)
        {
            app.MapPost("/api/folder", (
                FolderServices service, 
                FolderRequestDto request, 
                IWebHostEnvironment env) =>
            {
                var rootFolderPath = Path.Combine(env.ContentRootPath, "Stored");
                
                Directory.CreateDirectory(rootFolderPath);

                var folderPath = Path.Combine(rootFolderPath, request.Name);
                
                var createFolder = service.CreateDir(request.Name, folderPath);
                
                Directory.CreateDirectory(folderPath);

                return Results.Created(folderPath, new FolderResponseDto
                {
                    Id = createFolder.Id,
                    Name = createFolder.Name,
                    Path = createFolder.Path,
                });
                /*return Results.Created($"/api/folder/{request.Name}", createFolder);*/
            });
        }
    }
}