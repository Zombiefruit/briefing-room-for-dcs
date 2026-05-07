/*
==========================================================================
This file is part of Briefing Room for DCS World, a mission
generator for DCS World, by @akaAgar (https://github.com/akaAgar/briefing-room-for-dcs)

Briefing Room for DCS World is free software: you can redistribute it
and/or modify it under the terms of the GNU General Public License
as published by the Free Software Foundation, either version 3 of
the License, or (at your option) any later version.

Briefing Room for DCS World is distributed in the hope that it will
be useful, but WITHOUT ANY WARRANTY; without even the implied warranty
of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with Briefing Room for DCS World. If not, see https://www.gnu.org/licenses/
==========================================================================
*/

#nullable enable

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using BriefingRoom4DCS.Data;
using BriefingRoom4DCS.Mission;
using BriefingRoom4DCS.Template;
using PuppeteerSharp;

namespace BriefingRoom4DCS.Generator
{
    public class Imagery
    {
        private static string UNKOWN_IMAGE_PATH = Path.Combine(BRPaths.INCLUDE_JPG, "Flags", $"Unknown.png");

        /// <summary>
        /// Initialize the browser for HTML rendering. Call this at application startup.
        /// </summary>
        public static Task InitializeAsync() => BrowserManager.InitializeAsync();


        /// <summary>
        /// Shutdown the browser. Call this at application shutdown.
        /// </summary>
        public static Task ShutdownAsync() => BrowserManager.ShutdownAsync();

        internal static async Task GenerateCampaignImages(IDatabase database, CampaignTemplate campaignTemplate, DCSCampaign campaign, string baseFileName)
        {
            string titleHTML = Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "CampaignTitleImage.html"));
            string winHTML = Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "CampaignWinImage.html"));
            string lossHTML = Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "CampaignLossImage.html"));
            string[] theaterImages = Directory.GetFiles(Path.Combine(BRPaths.INCLUDE_JPG, "Theaters"), $"{database.GetEntry<DBEntryTheater>(campaignTemplate.ContextTheater).DCSID}*.*")
                .Where(x => x.EndsWith(".jpg") || x.EndsWith(".png")).ToArray();
            var backgroundImage = "_default.jpg";
            if (theaterImages.Length > 0)
                backgroundImage = Path.GetFileName(Toolbox.RandomFrom(theaterImages));

            GeneratorTools.ReplaceKey(ref titleHTML, "BackgroundImage", GetInternalImageHTMLBase64(Path.Combine(BRPaths.INCLUDE_JPG, "Theaters", backgroundImage)));
            GeneratorTools.ReplaceKey(ref winHTML, "BackgroundImage", GetInternalImageHTMLBase64(Path.Combine(BRPaths.INCLUDE_JPG, "Sky.jpg")));
            GeneratorTools.ReplaceKey(ref lossHTML, "BackgroundImage", GetInternalImageHTMLBase64(Path.Combine(BRPaths.INCLUDE_JPG, "Fire.jpg")));
            var playerFlagPath = Path.Combine(BRPaths.INCLUDE_JPG, "Flags", $"{campaignTemplate.GetCoalitionID(campaignTemplate.ContextPlayerCoalition)}.png");
            if (!File.Exists(playerFlagPath))
                playerFlagPath = UNKOWN_IMAGE_PATH;
        
            GeneratorTools.ReplaceKey(ref titleHTML, "PlayerFlag", GetInternalImageHTMLBase64(playerFlagPath));
            GeneratorTools.ReplaceKey(ref winHTML, "PlayerFlag", GetInternalImageHTMLBase64(playerFlagPath));
            GeneratorTools.ReplaceKey(ref lossHTML, "PlayerFlag", GetInternalImageHTMLBase64(playerFlagPath));

            var enemyFlagPath = Path.Combine(BRPaths.INCLUDE_JPG, "Flags", $"{campaignTemplate.GetCoalitionID(campaignTemplate.ContextPlayerCoalition.GetEnemy())}.png");
            
            if (!File.Exists(enemyFlagPath))
                enemyFlagPath = UNKOWN_IMAGE_PATH;
            
            GeneratorTools.ReplaceKey(ref titleHTML, "EnemyFlag", GetInternalImageHTMLBase64(enemyFlagPath));
            GeneratorTools.ReplaceKey(ref winHTML, "EnemyFlag", GetInternalImageHTMLBase64(enemyFlagPath));
            GeneratorTools.ReplaceKey(ref lossHTML, "EnemyFlag", GetInternalImageHTMLBase64(enemyFlagPath));
           

            GeneratorTools.ReplaceKey(ref titleHTML, "MissionName", campaign.Name);
            GeneratorTools.ReplaceKey(ref winHTML, "MissionName", campaign.Name);
            GeneratorTools.ReplaceKey(ref lossHTML, "MissionName", campaign.Name);

            GeneratorTools.ReplaceKey(ref titleHTML, "Watermark", GetInternalImageHTMLBase64(Path.Combine(BRPaths.INCLUDE_JPG, "IconSlim.png")));
            GeneratorTools.ReplaceKey(ref winHTML, "Watermark", GetInternalImageHTMLBase64(Path.Combine(BRPaths.INCLUDE_JPG, "IconSlim.png")));
            GeneratorTools.ReplaceKey(ref lossHTML, "Watermark", GetInternalImageHTMLBase64(Path.Combine(BRPaths.INCLUDE_JPG, "IconSlim.png")));

            var langKey = campaign.Missions[0].LangKey;
            
            // Render all 3 campaign images in parallel
            await Task.WhenAll(
                GenerateCampaignImageAsync(database, langKey, titleHTML, campaign, $"{baseFileName}_Title"),
                GenerateCampaignImageAsync(database, langKey, winHTML, campaign, $"{baseFileName}_Success"),
                GenerateCampaignImageAsync(database, langKey, lossHTML, campaign, $"{baseFileName}_Failure")
            );

        }

        internal static async Task GenerateTitleImage(IDatabase database, DCSMission mission)
        {
            string html = Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "MissionTitleImage.html"));
            string[] theaterImages = Directory.GetFiles(Path.Combine(BRPaths.INCLUDE_JPG, "Theaters"), $"{database.GetEntry<DBEntryTheater>(mission.TemplateRecord.ContextTheater).DCSID}*.*")
               .Where(x => x.EndsWith(".jpg") || x.EndsWith(".png")).ToArray();
            var backgroundImage = "_default.jpg";
            if (theaterImages.Length > 0)
                backgroundImage = Path.GetFileName(Toolbox.RandomFrom(theaterImages));
            GeneratorTools.ReplaceKey(ref html, "BackgroundImage", GetInternalImageHTMLBase64(Path.Combine(BRPaths.INCLUDE_JPG, "Theaters", backgroundImage)));

            var playerFlagPath = Path.Combine(BRPaths.INCLUDE_JPG, "Flags", $"{mission.TemplateRecord.GetCoalitionID(mission.TemplateRecord.ContextPlayerCoalition)}.png");
            if (!File.Exists(playerFlagPath))
                playerFlagPath = UNKOWN_IMAGE_PATH;
            GeneratorTools.ReplaceKey(ref html, "PlayerFlag", GetInternalImageHTMLBase64(playerFlagPath));

            var enemyFlagPath = Path.Combine(BRPaths.INCLUDE_JPG, "Flags", $"{mission.TemplateRecord.GetCoalitionID(mission.TemplateRecord.ContextPlayerCoalition.GetEnemy())}.png");
            if (!File.Exists(enemyFlagPath))
                enemyFlagPath = UNKOWN_IMAGE_PATH;
            GeneratorTools.ReplaceKey(ref html, "EnemyFlag", GetInternalImageHTMLBase64(enemyFlagPath));
            
            GeneratorTools.ReplaceKey(ref html, "MissionName", mission.Briefing.Name);
            GeneratorTools.ReplaceKey(ref html, "Watermark", GetInternalImageHTMLBase64(Path.Combine(BRPaths.INCLUDE_JPG, "IconSlim.png")));

            await GenerateTitleImageAsync(database, html, mission);
        }

        internal static async Task GenerateTargetSiteImage(IDatabase database, DCSMission mission)
        {
            if (mission.ObjectiveCoordinates.Count == 0)
                return;

            var title = database.Language.Translate(mission.LangKey, "TargetSiteImagery");
            var note = database.Language.Translate(mission.LangKey, "TargetSiteImageryNote");
            byte[] imageBytes;

            try
            {
                var mapHtml = BuildTargetSiteMapHtml(database, mission);
                var imagePath = await GenerateTargetSiteImagePath(mapHtml, waitForMap: true);
                imageBytes = await File.ReadAllBytesAsync(imagePath);
                File.Delete(imagePath);
            }
            catch (Exception ex)
            {
                BriefingRoom.PrintToLog($"Target-site map imagery failed, using tactical fallback: {ex.Message}", LogMessageErrorLevel.Warning);
                var fallbackHtml = BuildTargetSiteFallbackHtml(database, mission);
                var imagePath = await GenerateTargetSiteImagePath(fallbackHtml, waitForMap: false);
                imageBytes = await File.ReadAllBytesAsync(imagePath);
                File.Delete(imagePath);
            }

            var base64 = Convert.ToBase64String(imageBytes);
            var resourceFileName = $"target_site_{mission.UniqueID}.png";
            mission.AddMediaFile($"{BRPaths.MIZ_RESOURCES}{resourceFileName}", imageBytes);
            mission.AppendValue("MapResourcesFiles", $"[\"ResKey_TargetSiteImage_{mission.UniqueID}\"] = \"resources/{resourceFileName}\",\n");
            mission.AppendValue("BriefingPictureFileNamesBlue", $"[2] = \"ResKey_TargetSiteImage_{mission.UniqueID}\",\n");
            mission.SetValue(
                "BriefingTargetImageryHTML",
                $"<section class=\"target-site-imagery\"><h3>{WebUtility.HtmlEncode(title)}</h3><img src=\"data:image/png;base64,{base64}\" alt=\"{WebUtility.HtmlEncode(title)}\" /><p class=\"target-site-imagery-note\">{WebUtility.HtmlEncode(note)}</p></section>");
        }

        internal static async Task GenerateKneeboardImagesAsync(IDatabase database, DCSMission mission)
        {
            var html = mission.Briefing.GetBriefingKneeBoardTasksAndRemarksHTML(database, mission);
            await GenerateKneeboardImageAsync(database, html, "Tasks", mission);

            html = mission.Briefing.GetBriefingKneeBoardFlightsHTML(database, mission);
            await GenerateKneeboardImageAsync(database, html, "Flights", mission);

            html = mission.Briefing.GetBriefingKneeBoardGroundHTML(database, mission);
            await GenerateKneeboardImageAsync(database, html, "Ground", mission);

            foreach (var flight in mission.Briefing.FlightBriefings)
            {
                html = flight.GetFlightBriefingKneeBoardHTML(database, mission.LangKey);
                await GenerateKneeboardImageAsync(database, html, flight.Name, mission, flight.Type);
            }
        }



        public static async Task<List<byte[]>> GenerateKneeboardImageAsync(IDatabase database, string langKey, string html)
        {
            List<byte[]> output = new();
            try
            {
                var imagePaths = await GenerateKneeboardImagePaths(html);
                foreach (var path in imagePaths)
                {
                    var imgData = await File.ReadAllBytesAsync(path);
                    using var ms = new MemoryStream();
                    output.Add(imgData);
                    File.Delete(path);
                }
                return output;

            }
            catch (Exception e)
            {
                throw new BriefingRoomException(database, langKey, "FailedToCreateKneeboard", e);
            }

        }

        private static async Task<int> GenerateKneeboardImageAsync(IDatabase database, string html, string name, DCSMission mission, string aircraftID = "")
        {
            try
            {
                var midPath = !string.IsNullOrEmpty(aircraftID) ? $"{aircraftID}/" : "";
                var imagePaths = await GenerateKneeboardImagePaths(html);
                var multiImage = imagePaths.Count() > 1;
                var inc = 0;
                foreach (var path in imagePaths)
                {
                    var imgData = await File.ReadAllBytesAsync(path);
                    mission.AddMediaFile($"KNEEBOARD/{midPath}IMAGES/{name}{(multiImage ? inc : "")}.png", imgData);
                    File.Delete(path);
                    inc++;
                }
                mission.AddMediaFile($"KNEEBOARD_HTML/{midPath}IMAGES/{name}.html", Encoding.UTF8.GetBytes(html));

                return inc;

            }
            catch (Exception e)
            {
                throw new BriefingRoomException(database, mission.LangKey, "FailedToCreateKneeboard", e);
            }

        }

        private static async Task GenerateTitleImageAsync(IDatabase database, string html, DCSMission mission)
        {
            try
            {
                var imagePath = await GenerateTitleImagePath(html);
                var imgData = await File.ReadAllBytesAsync(imagePath);
                mission.AddMediaFile($"{BRPaths.MIZ_RESOURCES}title_{mission.UniqueID}.png", imgData);
                File.Delete(imagePath);
                mission.AddMediaFile($"{BRPaths.MIZ_RESOURCES}title_{mission.UniqueID}.html", Encoding.UTF8.GetBytes(html));
            }
            catch (Exception e)
            {
                throw new BriefingRoomException(database, mission.LangKey, "FailedToCreateTitleImage", e);
            }

        }

        private static async Task GenerateCampaignImageAsync(IDatabase database, string langKey, string html, DCSCampaign campaign, string fileName)
        {
            try
            {
                var imagePath = await GenerateTitleImagePath(html);
                var imgData = await File.ReadAllBytesAsync(imagePath);
                campaign.AddMediaFile($"{fileName}.png", imgData);
                File.Delete(imagePath);
                campaign.AddMediaFile($"{fileName}.html", Encoding.UTF8.GetBytes(html));
            }
            catch (Exception e)
            {
                throw new BriefingRoomException(database, langKey, "FailedToCreateTitleImage", e);
            }

        }

        private static async Task<string[]> GenerateKneeboardImagePaths(string html)
        {
            var iWidth = 768;
            var iHeight = 1024;
            
            var page = await BrowserManager.GetPooledPageAsync();
            try
            {
                await page.SetViewportAsync(new ViewPortOptions { Width = iWidth, Height = iHeight });
                // Use DOMContentLoaded - faster since images are base64 embedded
                await page.SetContentAsync(html, new NavigationOptions { WaitUntil = [WaitUntilNavigation.DOMContentLoaded] });
                
                // Get full page height for multi-page kneeboards
                var bodyHeight = await page.EvaluateExpressionAsync<int>("document.body.scrollHeight");
                var pageCount = (int)Math.Ceiling((double)bodyHeight / iHeight);
                
                var imagePaths = new List<string>();
                for (int i = 0; i < pageCount; i++)
                {
                    var tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.png");
                    await page.EvaluateExpressionAsync($"window.scrollTo(0, {i * iHeight})");
                    await page.ScreenshotAsync(tempPath, new ScreenshotOptions
                    {
                        Clip = new PuppeteerSharp.Media.Clip
                        {
                            X = 0,
                            Y = 0,
                            Width = iWidth,
                            Height = iHeight
                        },
                        Type = ScreenshotType.Png
                    });
                    imagePaths.Add(tempPath);
                }

                return imagePaths.ToArray();
            }
            finally
            {
                BrowserManager.ReturnPageToPool(page);
            }
        }

        private static async Task<string> GenerateTitleImagePath(string html)
        {
            var iWidth = 1024;
            var iHeight = 1024;
            
            var page = await BrowserManager.GetPooledPageAsync();
            try
            {
                await page.SetViewportAsync(new ViewPortOptions { Width = iWidth, Height = iHeight });
                // Use DOMContentLoaded - faster since images are base64 embedded
                await page.SetContentAsync(html, new NavigationOptions { WaitUntil = [WaitUntilNavigation.DOMContentLoaded] });
                
                var tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.png");
                await page.ScreenshotAsync(tempPath, new ScreenshotOptions
                {
                    Clip = new PuppeteerSharp.Media.Clip
                    {
                        X = 0,
                        Y = 0,
                        Width = iWidth,
                        Height = iHeight
                    },
                    Type = ScreenshotType.Png
                });

                return tempPath;
            }
            finally
            {
                BrowserManager.ReturnPageToPool(page);
            }
        }

        private static async Task<string> GenerateTargetSiteImagePath(string html, bool waitForMap)
        {
            const int width = 960;
            const int height = 540;
            var page = await BrowserManager.GetPooledPageAsync();

            try
            {
                await page.SetViewportAsync(new ViewPortOptions { Width = width, Height = height });
                await page.SetContentAsync(html, new NavigationOptions
                {
                    WaitUntil = [WaitUntilNavigation.DOMContentLoaded],
                    Timeout = waitForMap ? 15000 : 5000
                });

                if (waitForMap)
                    await page.WaitForExpressionAsync("window.briefingRoomTargetSiteReady === true", new WaitForFunctionOptions { Timeout = 12000 });

                var tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.png");
                await page.ScreenshotAsync(tempPath, new ScreenshotOptions
                {
                    Clip = new PuppeteerSharp.Media.Clip
                    {
                        X = 0,
                        Y = 0,
                        Width = width,
                        Height = height
                    },
                    Type = ScreenshotType.Png
                });

                return tempPath;
            }
            finally
            {
                BrowserManager.ReturnPageToPool(page);
            }
        }

        private static string BuildTargetSiteMapHtml(IDatabase database, DCSMission mission)
        {
            var projectorScript = File.ReadAllText(Path.Combine(BRPaths.ROOT, "src", "CommonGUI", "wwwroot", "js", "DCSProjector.js"));
            var boundariesScript = File.ReadAllText(Path.Combine(BRPaths.ROOT, "src", "CommonGUI", "wwwroot", "js", "boundries.js"));
            var objectiveData = CoordinatesArray(mission.ObjectiveCoordinates);
            var frontLineData = CoordinatesArray(mission.FrontLine);
            var title = JavaScriptString(database.Language.Translate(mission.LangKey, "TargetSiteImagery"));
            var objectiveLabel = JavaScriptString(database.Language.Translate(mission.LangKey, "Objective"));
            var ingressLabel = JavaScriptString(database.Language.Translate(mission.LangKey, "TargetSiteImageryIngress"));
            var theater = JavaScriptString(mission.TheaterDB.DCSID);
            var home = CoordinateArray(mission.AverageInitialPosition);
            var center = CoordinateArray(mission.ObjectivesCenter);

            return $$"""
<!doctype html>
<html>
<head>
  <meta charset="utf-8">
  <link rel="stylesheet" href="https://unpkg.com/leaflet@1.9.4/dist/leaflet.css">
  <style>
    html, body, #map { width: 960px; height: 540px; margin: 0; padding: 0; overflow: hidden; background: #1c2423; font-family: Arial, sans-serif; }
    .leaflet-control-attribution { display: none; }
    .target-label { color: #fff3e0; font-weight: 700; text-shadow: 0 1px 4px #000; white-space: nowrap; }
    .target-dot { width: 18px; height: 18px; border: 3px solid #fff3e0; border-radius: 50%; background: #e24b42; box-shadow: 0 0 0 10px rgba(226, 75, 66, .22); }
    .home-dot { width: 14px; height: 14px; border: 3px solid #06283c; border-radius: 50%; background: #98d8ff; }
    .title { position: absolute; left: 14px; top: 12px; z-index: 1000; color: white; background: rgba(0,0,0,.55); padding: 6px 10px; font-weight: 700; letter-spacing: 0; }
  </style>
</head>
<body>
  <div id="map"></div>
  <div class="title"></div>
  <script src="https://cdnjs.cloudflare.com/ajax/libs/proj4js/2.8.1/proj4.js"></script>
  <script src="https://unpkg.com/leaflet@1.9.4/dist/leaflet.js"></script>
  <script src="https://unpkg.com/esri-leaflet@3.0.10/dist/esri-leaflet.js"></script>
  <script>
{{projectorScript}}
{{boundariesScript}}
const theater = {{theater}};
const title = {{title}};
const objectiveLabel = {{objectiveLabel}};
const ingressLabel = {{ingressLabel}};
const objectives = {{objectiveData}};
const frontLine = {{frontLineData}};
const home = {{home}};
const center = {{center}};
window.briefingRoomTargetSiteReady = false;

function dcsToLeaflet(pos) {
  const projector = GetDCSMapProjector(theater);
  const ll = DCStoLatLong([pos[0], pos[1]], projector);
  return [ll[1], ll[0]];
}

function addTextMarker(map, latLng, text, className, offset) {
  return L.marker(latLng, {
    interactive: false,
    icon: L.divIcon({
      className: className || "target-label",
      html: text,
      iconAnchor: offset || [-20, -8]
    })
  }).addTo(map);
}

try {
  document.querySelector(".title").textContent = title;
  const map = L.map("map", { zoomControl: false, attributionControl: false, preferCanvas: true });
  L.esri.basemapLayer("Imagery").addTo(map);
  L.esri.basemapLayer("ImageryLabels").addTo(map);

  const bounds = [];
  const objectiveLatLngs = objectives.map(dcsToLeaflet);
  for (let i = 0; i < objectiveLatLngs.length; i++) {
    bounds.push(objectiveLatLngs[i]);
    L.marker(objectiveLatLngs[i], { icon: L.divIcon({ className: "", html: "<div class='target-dot'></div>", iconAnchor: [9, 9] }) }).addTo(map);
    addTextMarker(map, objectiveLatLngs[i], objectiveLabel + " " + (i + 1));
  }

  const homeLatLng = dcsToLeaflet(home);
  const centerLatLng = dcsToLeaflet(center);
  bounds.push(homeLatLng);
  bounds.push(centerLatLng);
  L.marker(homeLatLng, { icon: L.divIcon({ className: "", html: "<div class='home-dot'></div>", iconAnchor: [7, 7] }) }).addTo(map);
  addTextMarker(map, homeLatLng, ingressLabel, "target-label", [-16, -18]);
  L.polyline([homeLatLng, centerLatLng], { color: "#95dcff", weight: 3, dashArray: "8 7", opacity: .9 }).addTo(map);

  if (frontLine.length > 1) {
    const frontLineLatLngs = frontLine.map(dcsToLeaflet);
    for (let i = 0; i < frontLineLatLngs.length; i++) bounds.push(frontLineLatLngs[i]);
    L.polyline(frontLineLatLngs, { color: "#ffd05c", weight: 4, dashArray: "9 8", opacity: .95 }).addTo(map);
  }

  map.fitBounds(bounds, { padding: [70, 70], maxZoom: 14 });
  setTimeout(function () { window.briefingRoomTargetSiteReady = true; }, 1800);
} catch (error) {
  document.body.setAttribute("data-error", error && error.message ? error.message : "map error");
}
  </script>
</body>
</html>
""";
        }

        private static string BuildTargetSiteFallbackHtml(IDatabase database, DCSMission mission)
        {
            const double width = 960;
            const double height = 540;
            const double padding = 52;
            var objectiveCoordinates = mission.ObjectiveCoordinates.ToList();
            var referenceCoordinates = objectiveCoordinates
                .Append(mission.AverageInitialPosition)
                .Concat(mission.FrontLine)
                .ToList();

            var minX = referenceCoordinates.Min(coordinate => coordinate.X);
            var maxX = referenceCoordinates.Max(coordinate => coordinate.X);
            var minY = referenceCoordinates.Min(coordinate => coordinate.Y);
            var maxY = referenceCoordinates.Max(coordinate => coordinate.Y);
            var rangeX = Math.Max(maxX - minX, 10000);
            var rangeY = Math.Max(maxY - minY, 10000);
            var centerX = (minX + maxX) / 2.0;
            var centerY = (minY + maxY) / 2.0;
            minX = centerX - rangeX / 2.0;
            maxX = centerX + rangeX / 2.0;
            minY = centerY - rangeY / 2.0;
            maxY = centerY + rangeY / 2.0;

            (double x, double y) Project(Coordinates coordinates)
            {
                var x = padding + ((coordinates.X - minX) / (maxX - minX)) * (width - padding * 2);
                var y = padding + ((maxY - coordinates.Y) / (maxY - minY)) * (height - padding * 2);
                return (x, y);
            }

            static string Number(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
            static string Point((double x, double y) point) => $"{Number(point.x)},{Number(point.y)}";

            var objectiveLabel = WebUtility.HtmlEncode(database.Language.Translate(mission.LangKey, "Objective"));
            var title = WebUtility.HtmlEncode(database.Language.Translate(mission.LangKey, "TargetSiteImagery"));
            var ingress = WebUtility.HtmlEncode(database.Language.Translate(mission.LangKey, "TargetSiteImageryIngress"));
            var home = Project(mission.AverageInitialPosition);
            var center = Project(mission.ObjectivesCenter);
            var svg = new StringBuilder();

            svg.AppendLine("<!doctype html><html><body style=\"margin:0;background:#14201f\"><svg viewBox=\"0 0 960 540\" xmlns=\"http://www.w3.org/2000/svg\">");
            svg.AppendLine("<defs><filter id=\"terrainNoise\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.012\" numOctaves=\"5\" seed=\"12\"/><feColorMatrix type=\"matrix\" values=\"0.22 0.11 0.04 0 0.12 0.14 0.22 0.08 0 0.16 0.07 0.12 0.17 0 0.09 0 0 0 1 0\"/></filter><linearGradient id=\"shade\" x1=\"0\" x2=\"1\" y1=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#5a6b62\"/><stop offset=\"0.55\" stop-color=\"#233030\"/><stop offset=\"1\" stop-color=\"#111918\"/></linearGradient></defs>");
            svg.AppendLine("<rect width=\"960\" height=\"540\" fill=\"url(#shade)\"/><rect width=\"960\" height=\"540\" filter=\"url(#terrainNoise)\" opacity=\"0.58\"/>");
            svg.AppendLine($"<text x=\"18\" y=\"34\" fill=\"#ffffff\" font-size=\"20\" font-family=\"Arial\" font-weight=\"700\">{title}</text>");

            for (var x = padding; x <= width - padding; x += 60)
                svg.AppendLine($"<line x1=\"{Number(x)}\" y1=\"{Number(padding)}\" x2=\"{Number(x)}\" y2=\"{Number(height - padding)}\" stroke=\"#d8e7db\" stroke-opacity=\"0.10\"/>");
            for (var y = padding; y <= height - padding; y += 60)
                svg.AppendLine($"<line x1=\"{Number(padding)}\" y1=\"{Number(y)}\" x2=\"{Number(width - padding)}\" y2=\"{Number(y)}\" stroke=\"#d8e7db\" stroke-opacity=\"0.10\"/>");

            if (mission.FrontLine.Count > 1)
                svg.AppendLine($"<polyline points=\"{string.Join(" ", mission.FrontLine.Select(coordinate => Point(Project(coordinate))))}\" fill=\"none\" stroke=\"#f8d36a\" stroke-width=\"4\" stroke-opacity=\"0.9\" stroke-dasharray=\"10 8\"/>");

            svg.AppendLine($"<line x1=\"{Number(home.x)}\" y1=\"{Number(home.y)}\" x2=\"{Number(center.x)}\" y2=\"{Number(center.y)}\" stroke=\"#9ed8ff\" stroke-width=\"3\" stroke-opacity=\"0.85\" stroke-dasharray=\"8 7\"/>");
            svg.AppendLine($"<circle cx=\"{Number(home.x)}\" cy=\"{Number(home.y)}\" r=\"7\" fill=\"#9ed8ff\" stroke=\"#06283c\" stroke-width=\"3\"/>");
            svg.AppendLine($"<text x=\"{Number(home.x + 14)}\" y=\"{Number(home.y - 10)}\" fill=\"#eaf8ff\" font-size=\"16\" font-family=\"Arial\" font-weight=\"700\">{ingress}</text>");

            for (var index = 0; index < objectiveCoordinates.Count; index++)
            {
                var point = Project(objectiveCoordinates[index]);
                svg.AppendLine($"<circle cx=\"{Number(point.x)}\" cy=\"{Number(point.y)}\" r=\"22\" fill=\"#ff4b42\" fill-opacity=\"0.22\" stroke=\"#fff5e8\" stroke-width=\"3\"/>");
                svg.AppendLine($"<circle cx=\"{Number(point.x)}\" cy=\"{Number(point.y)}\" r=\"5\" fill=\"#fff5e8\"/>");
                svg.AppendLine($"<text x=\"{Number(point.x + 28)}\" y=\"{Number(point.y + 6)}\" fill=\"#fff5e8\" font-size=\"16\" font-family=\"Arial\" font-weight=\"700\">{objectiveLabel} {index + 1}</text>");
            }

            svg.AppendLine("</svg></body></html>");
            return svg.ToString();
        }

        private static string CoordinateArray(Coordinates coordinates) =>
            $"[{coordinates.X.ToString(CultureInfo.InvariantCulture)},{coordinates.Y.ToString(CultureInfo.InvariantCulture)}]";

        private static string CoordinatesArray(IEnumerable<Coordinates> coordinates) =>
            "[" + string.Join(",", coordinates.Select(CoordinateArray)) + "]";

        private static string JavaScriptString(string value) =>
            "\"" + (value ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "\\n") + "\"";

        private static string GetInternalImageHTMLBase64(string filePath)
        {
            var bytes = File.ReadAllBytes(filePath);
            var fileBase64 = Convert.ToBase64String(bytes);
            return $"data:image/png;base64, {fileBase64}";
        }
    }
}
