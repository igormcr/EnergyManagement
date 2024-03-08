using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using TsaEnergy.Models.Entities;

namespace TsaEnergy.Models.View
{
    public class ViewAssetWiki
    {
        public Asset asset { get; set; }
        public Asset name { get; set; }
        public string json { get; set; }

        [NotMapped]
        public List<TsaEnergy.Models.Entities.Dashboard> listDashboard { get; set; }

        [NotMapped]
        public List<TsaEnergy.Models.Entities.PanelsGrafana> listPanel { get; set; }

        [NotMapped]
        public string urlPanel { get; set; }

        [NotMapped]
        public string urlDashboard { get; set; }

        [NotMapped]
        public string SelectedDocumentOption { get; set; }
    }
   
}
