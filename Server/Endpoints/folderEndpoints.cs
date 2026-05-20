using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Server.services;
using Server.Dto;

namespace Server.Endpoints
{
    public static class FolderEndpoints
    {

        public static async Task FolderEndpoint(this WebApplication app)
        {
            app.MapPost("/api/folder", (FolderServices service, FolderDto request) =>
            {
                var createFolder = service.CreateDir(request.Name);
                return Results.Created($"/api/folder/{request.Name}", createFolder);

            });
        }



    }
}