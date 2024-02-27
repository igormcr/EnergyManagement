using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TsaEnergy.Models
{
    public class CreateDashboardServidor
    {
        public DashboardServidor dashboard { get; set; }
        public int folderId { get; set; }
        public string folderUid { get; set; }
        public string message { get; set; }
        public bool overwrite { get; set; }
    }

    public class DashboardServidor
    {
        public object id { get; set; }
        public object uid { get; set; }
        public string title { get; set; }
        public List<string> tags { get; set; }
        public string timezone { get; set; }
        public List<string> rows { get; set; }
        public int schemaVersion { get; set; }
        public int version { get; set; }
        public bool editable { get; set; }
        public string style { get; set; }
        public string refresh { get; set; }
    }
}
