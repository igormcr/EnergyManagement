using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
namespace TsaEnergy.Models.Entities
{
    public class Asset : TSADigital.Models.Entities._Base.Entity
    {
        [Key]
        [DisplayName("Id do Ativo")]
        public int idAsset { get; set; }

        [DisplayName("Id do Pai do Ativo")]
        public int ?idAssetParent { get; set; }

        [DisplayName("Nome do Ativo")]
        [Required(ErrorMessage = "Campo obrigatório")]
        public string name { get; set; }

        [DisplayName("Tipo do Ativo")]
        public string AssetType { get; set; }

        [DisplayName("Nome reduzido")]
        public string shortName { get; set; }

        //[NotMapped]
        //public ICollection<Asset> AssetParents { get; set; }
        //[NotMapped]
        //public List<SelectListItem> AssetDocumentsOptions { get; set; }
    }
}


