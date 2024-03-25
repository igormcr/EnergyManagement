using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TsaEnergy.Data;
using TsaEnergy.Models;
using TsaEnergy.Models.Entities;
using TsaEnergy.Models.View;


using Microsoft.AspNetCore.Authorization;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using TsaEnergy.Migrations;

namespace TsaEnergy.Controllers
{
    [Authorize]
    public class AssetDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private List<string> charts;

        public AssetDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new ViewAssetWiki();
            //model.medias = new List<Media>();
            //var listAssetMedia = _context.Media.ToList();
            var tablecontrol = _context.TableControls.ToList();
            //foreach (var i in listAssetMedia)
            //{
            //    i.path = i.path.Replace("wwwroot", "");
            //    model.medias.Add(i);
            //}
            var listasset = _context.Asset.Where(asset => asset.idAssetParent == null).ToList();
            model.asset = listasset[0];
            return View(model);
        }
        //public IActionResult Details(int id)
        //{
        //    var model = new ViewAssetWiki();
        //    //model.medias = new List<Media>();
        //    //var listAssetMedia = _context.Media.ToList();
        //    //var tablecontrol = _context.TableControls.ToList();
        //    //foreach (var i in listAssetMedia)
        //    //{
        //    //    i.path = i.path.Replace("wwwroot", "");
        //    //    model.medias.Add(i);
        //    //}
        //    var selectedAsset = _context.Asset.FirstOrDefault(asset => asset.id == id);
        //    model.asset = selectedAsset;
        //    return View(model);
        //}

        public string GetGrafanaUrl(string servidor)
        {
            try
            {
                string query = $"SELECT data FROM SystemParameters WHERE name = 'servidor'";
                var result = _context.SystemParameters.FirstOrDefault(p => p.name == servidor);
                if (result != null)
                {
                    string data = result.data;
                    return data;
                }
                else
                {
                    return $"Não foi encontrado nenhum registro para o servidor '{servidor}'.";
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar os parâmetros do sistema: " + ex.Message);
            }
        }


        public async Task<IActionResult> CodeQR(int? id)
        {

            if (id == null)
            {
                return NotFound();
            }

            var assets = await _context.Asset.Where(a => a.id == id).FirstOrDefaultAsync();
            if (assets == null)
            {
                return NotFound();
            }


            TempData["Dados"] = HttpContext.Request.Path;
            var applicationDbContext = _context.Asset.Where(a => a.id == id);
            return View(await applicationDbContext.ToListAsync());
        }


        public IActionResult Details(int? id)
        {
            ViewBag.Id = id;
            string selectContent = "";
            string myTabContent = "";
            if (id == null)
            {
                return NotFound();
            }
            var model = new ViewAssetWiki();
            model.listDashboard = new List<Models.Entities.Dashboard>();
            model.listPanel = new List<Models.Entities.PanelsGrafana>();

            //List<locationAsset> AssetList = new List<locationAsset>();
            //model.medias = new List<Media>();
            //var asset = _context.Asset.Include(a => a.FactoryModel).Where(a => a.id == id).FirstOrDefault();
            //if (asset.idFactoryModel != null)
            //{
            //    var factoryMedia = _context.FactoryMedias
            //                                .FirstOrDefault(fm => fm.id == asset.idFactoryModel);
            //    if (factoryMedia != null)
            //    {
            //        var medias = _context.Media
            //                            .Where(m => m.id == factoryMedia.idMedia)
            //                            .ToList();
            //        // Agora você tem uma lista de medias associadas a essa factoryMedia
            //    }
            //}

            var assets = _context.Asset.ToList();

            int assetIndex = 0;
            /// ADCIONA AS MIDIAS 
            //var listAssetMedia = _context.AssetMedia.Include(a => a.Media).Where(a => a.idAsset == id).ToList();
            //var listAssetDocuments = _context.AssetDocuments.ToList();
            //model.asset = asset;
            //foreach (var i in listAssetMedia)
            //{

            //    i.Media.path = i.Media.path.Replace("wwwroot", "");
            //    i.Media.root = listAssetMedia[assetIndex].Media.root;
            //    assetIndex++;
            //    model.medias.Add(i.Media);
            //}

            //region Abas modelo de fabricante

            //var listFactoryMedia = _context.FactoryMedias.Include(a => a.Media).Where(a => a.idFactoryModel == asset.idFactoryModel).ToList();
            //model.factoryMedias = new List<FactoryMedia>();
            //foreach (var i in listFactoryMedia)
            //{
            //    i.Media.path = i.Media.path.Replace("wwwroot", "");
            //    model.factoryMedias.Add(i);
            //}
            var panelsGrafana = _context.Grafana.FirstOrDefault(m => m.AssetId == id);
            try
            {
                var chartsTask = GetChartNamesInPanel(panelsGrafana.uid);
                var charts = chartsTask.Result;
                foreach (var chart in charts)
                {
                    selectContent += $"<option value='{chart}'>{chart}</option>";
                }
            }
            catch { }

            //region Abas Dashboard                
            var dash = _context.Dashboards.Where(a => a.AssetId == id).ToList();
            foreach (var i in dash)
            {
                model.listDashboard.Add(i);
                //adiciona o conteudo da Aba da Dashboard criada
                myTabContent = "<div id='two' role='tabpanel' aria-labelledby='tab" + i.name + "' style='overflow-x:auto;' > ";
                string grafanaUrl = GetGrafanaUrl("servidor");
                model.urlDashboard = grafanaUrl + i.grafanaCode + "?orgId=1&theme=light&kiosk=tv&kiosk-type=tv_no_sidebar&edit=true";
                myTabContent += "<iframe id ='two'  src='" + model.urlDashboard + "' width='100%' height='600'  frameborder='0' allowtransparency='true'></iframe>";
            }
            myTabContent += "<br><button type='button' class='btn btn-success' onclick='criarPainel()'>Adicionar Gráfico</button><br><br>";
            myTabContent += $"<input type='hidden' id='hiddenGraph' name='uid' value='{panelsGrafana.uid}' />";
            myTabContent += "<select id='selectChart'><option value= >Selecione um gráfico</option>";
            if (selectContent.Length > 0)
            {
                myTabContent += selectContent;
            }
            myTabContent += "</select><br>";
            myTabContent += "<br><button type='button' class='btn btn-secondary' onclick='editarPainel()'>Editar Gráfico</button>";
            myTabContent += $"<input type='hidden' id='hiddenEdit' name='uid' value='{panelsGrafana.uid}' />";
            myTabContent += "<button type='button' class='btn btn-danger' onclick='excluirPainel()'>Excluir Gráfico</button>";
            myTabContent += $"<input type='hidden' id='uidHidden' name='uid' value='{panelsGrafana.uid}' />";
            myTabContent += "</div>";
            ViewBag.MyTabContent = myTabContent;


            // Adiciona os pontos no mapa e seleciona a cor do id correspondente
            var j = 0;
            //foreach (var a in assets)
            //{
            //    j++;
            //    //var la = new locationAsset();
            //    //la.name = a.name + "\n <a href=\"/Wiki/AssetWiki/" + a.id + "\">WiKi</a>";
            //    //la.positionY = a.positionY;
            //    //la.positionX = a.positionX;
            //    if (j == id)
            //    {
            //        la.color = "red";
            //    }
            //    else
            //        la.color = "blue";


            //    AssetList.Add(la);

            //}
            /// ADICIONA O QR CODE
            TempData["Dados"] = Url.ActionLink().Replace("Assets/CodeQR", "Wiki/AssetWiki");


            //CONVERTE OS ASSETS EM JSON PRA PLOTAR OS PONOTS NO MAPA
     //       string json = JsonConvert.SerializeObject(AssetList, Formatting.Indented,
     //                new JsonSerializerSettings()
     //                {
     //                    ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore
     //                });

     //       model.json = json;

     //       // Obtenha os registros relevantes da tabela AssetDocuments de forma síncrona
     //       var assetDocuments = _context.AssetDocuments
     //           .Where(ad => ad.assetRef == model.asset.name)
     //           .ToList(); // Síncrono

     //       // Supondo que você já inicializou a ViewModel
     //       model.AssetDocumentsOptions = assetDocuments
     //.Select(ad => new AssetDocuments
     //{
     //    name = ad.name,
     //    type = ad.type,
     //    root = ad.root,
     //    Level = ad.root == null ? 0 : ad.root.Split('/').Length
     //})
     //.ToList();
            return View(model);
        }





        public IActionResult GetDocumentOptions(string name)
        {
            //var folder = _context.AssetDocuments
            //    .Where(m => m.name == name)
            //    .FirstOrDefault(); // Use FirstOrDefault para obter uma única linha, se existir

            //if (folder != null)
            //{
            //    // Agora, você tem o ID da AssetDocuments, pode buscar na tabela Media
            //    var mediaItems = _context.Media
            //    .Where(m => m.root == folder.id.ToString())
            //    .Select(m => new
            //    {
            //        mediaId = m.id,  // Adicione a propriedade id
            //        value = m.id,
            //        text = $"{m.name}.{m.type} | Versão: {m.version}"
            //    })
            //    .ToList();


            //return Json(mediaItems);
            return null;
            }

            // Se não encontrar a AssetDocuments, retorne uma resposta vazia ou um código de erro, conforme necessário
            //return Json(new List<object>());
        //}
        [HttpGet]
        public IActionResult GetFactoryModels(int assetId)
        {
            // Verifica se há um asset com o ID fornecido
            var asset = _context.Asset.FirstOrDefault(a => a.id == assetId);
            if (asset == null)
            {
                return NotFound(); // Retorna uma resposta NotFound caso o asset não seja encontrado
            }

            // Verifica se o asset tem um factoryModel associado
            //if (asset.idFactoryModel != null)
            //{
            //    // Busca todas as factoryMedia associadas ao asset
            //    var factoryMedias = _context.FactoryMedias
            //                                .Where(fm => fm.idFactoryModel == asset.idFactoryModel)
            //                                .ToList();

            //    // Lista para armazenar as mídias associadas
            //    List<Media> medias = new List<Media>();

            //    // Verifica se foram encontradas factoryMedias
            //    if (factoryMedias != null && factoryMedias.Any())
            //    {
            //        // Para cada factoryMedia encontrada, busca as mídias associadas
            //        foreach (var factoryMedia in factoryMedias)
            //        {
            //            var media = _context.Media.FirstOrDefault(m => m.id == factoryMedia.idMedia);
            //            if (media != null)
            //            {
            //                medias.Add(media);
            //            }
            //        }
            //    }

            // Retorna as mídias associadas como JSON
            //return Json(medias);
            return null;
            //}

            //// Retorna uma lista vazia caso não haja factoryMedia associado ao asset
            //return Json(new List<Media>());
        }



        [HttpGet]
        public IActionResult GetMediaPath(int id)
        {
            //var media = _context.Media.FirstOrDefault(m => m.id == id);

            //if (media != null)
            //{
            //    return Json(media.path);
            //}

            return Json(null);
        }

        [HttpGet("GetMediaData")]
        public IActionResult GetMediaData(string documentId)
        {
            // Lógica para obter os dados da tabela Media com base no ID do documento
            // Substitua a lógica abaixo com a lógica real do seu aplicativo
            //var mediaData = _context.Media
            //    .Where(m => m.root == documentId)
            //    .ToList();

            //return Ok(mediaData);
            return null;
        }
        public async Task<string> GetFromSystemParameters(string parameterName)
        {
            var systemParameter = await _context.SystemParameters.Where(o => o.name == parameterName).FirstOrDefaultAsync();

            if (systemParameter != null)
            {
                var urlSplit = systemParameter.data.Split(',');

                if (urlSplit.Length > 1)
                {
                    return urlSplit[1].Trim();
                }
            }

            return null;
        }
        public async Task<List<string>> GetChartNamesInPanel(string uid)
        {
            using (HttpClient httpClient = new HttpClient())
            {
                string grafanaUrl = GetGrafanaUrl("servidor");
                httpClient.BaseAddress = new Uri(grafanaUrl);
                var bearer = await GetFromSystemParameters("grafana");
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearer);

                HttpResponseMessage response = await httpClient.GetAsync($"/api/dashboards/uid/{uid}");

                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        var dashboard = await response.Content.ReadAsAsync<GrafanaDash>();
                        List<string> chartNames = dashboard.dashboard.panels
                            .Select((panel, index) => $"{index + 1} - {panel.title}")
                            .ToList();
                        return chartNames;
                    }
                    catch (Exception ex) { List<string> chartNames = new List<string>() ; chartNames.Add("first"); chartNames[0] = "error"; return chartNames; }

                    
                }

                else
                {
                    List<string> retorno = new List<string>();
                    return retorno;
                }
            }
        }

    }
}
