using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.VisualBasic;

namespace Server.Services.OldFiles
{
    public class FolderServices
    {
        public static List<Folder> folders = [];
        private int currentId = 1;

        public Folder CreateDir(string name, string path)
        {

            var newFolder = new Folder
            {
                Id = currentId++,
                Name = name,
                Path = path
            };
            folders.Add(newFolder);
            return newFolder;
        }

    }

    public class Folder
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;

    }


}