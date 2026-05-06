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

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using BriefingRoom4DCS.Data;
using BriefingRoom4DCS.Generator;

namespace BriefingRoom4DCS.Mission
{
    public sealed class DCSMissionBriefing
    {

        public string Name { get; internal set; } = "";
        public string Description { get; internal set; } = "";

        private readonly Dictionary<DCSMissionBriefingItemType, List<string>> Items;

        public List<DCSMissionFlightBriefing> FlightBriefings { get; set; } = new List<DCSMissionFlightBriefing>();

        internal DCSMissionBriefing(string langKey)
        {
            Items = new Dictionary<DCSMissionBriefingItemType, List<string>> { };
            var enumList = Enum.GetValues(typeof(DCSMissionBriefingItemType));
            foreach (DCSMissionBriefingItemType enumItem in enumList)
            {
                Items.Add(enumItem, new List<string>());
            }
        }

        internal DCSMissionBriefing(DCSMissionBriefing oldBriefing)
        {
            Name = oldBriefing.Name;
            Description = oldBriefing.Description;
            Items = oldBriefing.Items.ToDictionary(x => x.Key, x => x.Value.ToList());
            FlightBriefings = oldBriefing.FlightBriefings.ToList();
        }

        public List<string> GetItems(DCSMissionBriefingItemType briefingItemType)
        {
            return Items[briefingItemType];
        }

        public void UpdateItem(DCSMissionBriefingItemType briefingItemType, int index, string str)
        {
            Items[briefingItemType][index] = str;
        }

        internal void AddItem(DCSMissionBriefingItemType briefingItemType, string briefingItem, bool insertFirst = false)
        {
            if (insertFirst)
                Items[briefingItemType].Insert(0, briefingItem);
            else
                Items[briefingItemType].Add(briefingItem);
        }

        public string GetBriefingAsHTML(IDatabase database, DCSMission mission ,bool htmlHeaderAndFooter = true)
        {
            string html = Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "Briefing.html"));
            if (htmlHeaderAndFooter)
                html = Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "BriefingHeader.html")) + html + Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "BriefingFooter.html"));
            html = database.Language.ReplaceValues(mission.LangKey, html);
            html = mission.ReplaceValues(html, true);

            GeneratorTools.ReplaceKey(ref html, "BriefingAirbases", GeneratorTools.MakeHTMLTable(GetItems(DCSMissionBriefingItemType.Airbase)));
            GeneratorTools.ReplaceKey(ref html, "BriefingFlightGroups", GeneratorTools.MakeHTMLTable(GetItems(DCSMissionBriefingItemType.FlightGroup)));
            GeneratorTools.ReplaceKey(ref html, "BriefingRemarks", GeneratorTools.MakeHTMLList(GetItems(DCSMissionBriefingItemType.Remark).Distinct().ToList()));
            GeneratorTools.ReplaceKey(ref html, "BriefingTasks", GeneratorTools.MakeHTMLList(GetItems(DCSMissionBriefingItemType.Task)));
            GeneratorTools.ReplaceKey(ref html, "BriefingJTAC", GeneratorTools.MakeHTMLTable(GetItems(DCSMissionBriefingItemType.JTAC)));
            GeneratorTools.ReplaceKey(ref html, "BriefingWaypoints", GeneratorTools.MakeHTMLTable(GetItems(DCSMissionBriefingItemType.Waypoint)));
            GeneratorTools.ReplaceKey(ref html, "BriefingTargetImagery", GenerateTargetSiteImageryHTML(database, mission));

            return html;
        }

        public string GetShortBriefingAsHTML(IDatabase database, DCSMission mission)
        {
            string html = Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "BriefingShort.html"));
            html = database.Language.ReplaceValues(mission.LangKey, html);
            html = mission.ReplaceValues(html, true);

            return html;
        }

        public string GetBriefingKneeBoardTasksAndRemarksHTML(IDatabase database, DCSMission mission)
        {
            string html = Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "KneeboardHeader.html")) +
                Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "KneeboardTasksRemarks.html")) +
                Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "BriefingFooter.html"));

            html = database.Language.ReplaceValues(mission.LangKey, html);
            html = mission.ReplaceValues(html, true);

            GeneratorTools.ReplaceKey(ref html, "BriefingRemarks", GeneratorTools.MakeHTMLList(GetItems(DCSMissionBriefingItemType.Remark).Distinct().ToList()));
            GeneratorTools.ReplaceKey(ref html, "BriefingTasks", GeneratorTools.MakeHTMLList(GetItems(DCSMissionBriefingItemType.Task)));

            return html;
        }

        public string GetBriefingKneeBoardFlightsHTML(IDatabase database, DCSMission mission)
        {
            string html = Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "KneeboardHeader.html")) +
                Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "KneeboardFlights.html")) +
                Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "BriefingFooter.html"));

            html = database.Language.ReplaceValues(mission.LangKey, html);
            html = mission.ReplaceValues(html, true);
            GeneratorTools.ReplaceKey(ref html, "BriefingFlightGroups", GeneratorTools.MakeHTMLTable(GetItems(DCSMissionBriefingItemType.FlightGroup)));

            return html;
        }

         public string GetBriefingKneeBoardGroundHTML(IDatabase database, DCSMission mission)
        {
            string html = Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "KneeboardHeader.html")) +
                Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "KneeboardGround.html")) +
                Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "BriefingFooter.html"));

            html = database.Language.ReplaceValues(mission.LangKey, html);
            html = mission.ReplaceValues(html, true);

            GeneratorTools.ReplaceKey(ref html, "BriefingAirbases", GeneratorTools.MakeHTMLTable(GetItems(DCSMissionBriefingItemType.Airbase)));
            GeneratorTools.ReplaceKey(ref html, "BriefingJTAC", GeneratorTools.MakeHTMLTable(GetItems(DCSMissionBriefingItemType.JTAC)));

            return html;
        }

        public string GetBriefingAsRawText(IDatabase database, ref DCSMission mission, string newLine = "\n")
        {
            string text = Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "Briefing.txt"));
            text = database.Language.ReplaceValues(mission.LangKey, text);
            text = mission.ReplaceValues(text);

            GeneratorTools.ReplaceKey(ref text, "BriefingAirbases", GeneratorTools.MakeRawTextList(GetItems(DCSMissionBriefingItemType.Airbase)).Replace("\t", "    ").Replace(Constants.HTML_SLASH_BREAK, "/").Replace("<br />", " "));
            GeneratorTools.ReplaceKey(ref text, "BriefingFlightGroups", GeneratorTools.MakeRawTextList(GetItems(DCSMissionBriefingItemType.FlightGroup)).Replace("\t", "    "));
            GeneratorTools.ReplaceKey(ref text, "BriefingRemarks", GeneratorTools.MakeRawTextList(GetItems(DCSMissionBriefingItemType.Remark).Distinct().ToList()).Replace("\t", "    "));
            GeneratorTools.ReplaceKey(ref text, "BriefingTasks", GeneratorTools.MakeRawTextList(GetItems(DCSMissionBriefingItemType.Task)).Replace("\t", "    "));
            GeneratorTools.ReplaceKey(ref text, "BriefingWaypoints", GeneratorTools.MakeRawTextList(GetItems(DCSMissionBriefingItemType.Waypoint)).Replace("\t", "    "));
            GeneratorTools.ReplaceKey(ref text, "BriefingJTAC", GeneratorTools.MakeRawTextList(GetItems(DCSMissionBriefingItemType.JTAC)).Replace("\t", "    "));

            return text.Replace("\r\n", "\n").Replace("\n", newLine).Replace("\"", "''");
        }

        public string GetEditorNotes(IDatabase database, string langKey, string newLine = "\n")
        {
            string text = Toolbox.ReadAllTextIfFileExists(Path.Combine(BRPaths.INCLUDE_HTML, "EditorNotes.txt"));
            text = database.Language.ReplaceValues(langKey, text);
            GeneratorTools.ReplaceKey(ref text, "TARGETGROUPNAMES", GeneratorTools.MakeRawTextList(GetItems(DCSMissionBriefingItemType.TargetGroupName)).Replace("\t", "    "));
            return text.Replace("\r\n", "\n").Replace("\n", newLine).Replace("\"", "''");
        }

        private static string GenerateTargetSiteImageryHTML(IDatabase database, DCSMission mission)
        {
            if (mission.ObjectiveCoordinates.Count == 0)
                return "";

            const double width = 720;
            const double height = 360;
            const double padding = 36;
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
            var imageryNote = WebUtility.HtmlEncode(database.Language.Translate(mission.LangKey, "TargetSiteImageryNote"));
            var home = Project(mission.AverageInitialPosition);
            var center = Project(mission.ObjectivesCenter);
            var svg = new StringBuilder();

            svg.AppendLine("<section class=\"target-site-imagery\">");
            svg.AppendLine($"<h3>{title}</h3>");
            svg.AppendLine($"<svg viewBox=\"0 0 {Number(width)} {Number(height)}\" role=\"img\" aria-label=\"{title}\" xmlns=\"http://www.w3.org/2000/svg\">");
            svg.AppendLine("<defs>");
            svg.AppendLine("<filter id=\"terrainNoise\"><feTurbulence type=\"fractalNoise\" baseFrequency=\"0.018\" numOctaves=\"5\" seed=\"12\"/><feColorMatrix type=\"matrix\" values=\"0.24 0.12 0.04 0 0.10 0.16 0.24 0.08 0 0.13 0.07 0.13 0.18 0 0.09 0 0 0 1 0\"/></filter>");
            svg.AppendLine("<linearGradient id=\"shade\" x1=\"0\" x2=\"1\" y1=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#53605a\"/><stop offset=\"0.55\" stop-color=\"#222b2d\"/><stop offset=\"1\" stop-color=\"#101617\"/></linearGradient>");
            svg.AppendLine("</defs>");
            svg.AppendLine($"<rect x=\"0\" y=\"0\" width=\"{Number(width)}\" height=\"{Number(height)}\" fill=\"url(#shade)\"/>");
            svg.AppendLine($"<rect x=\"0\" y=\"0\" width=\"{Number(width)}\" height=\"{Number(height)}\" filter=\"url(#terrainNoise)\" opacity=\"0.55\"/>");

            for (var x = padding; x <= width - padding; x += 48)
                svg.AppendLine($"<line x1=\"{Number(x)}\" y1=\"{Number(padding)}\" x2=\"{Number(x)}\" y2=\"{Number(height - padding)}\" stroke=\"#d8e7db\" stroke-opacity=\"0.08\"/>");
            for (var y = padding; y <= height - padding; y += 48)
                svg.AppendLine($"<line x1=\"{Number(padding)}\" y1=\"{Number(y)}\" x2=\"{Number(width - padding)}\" y2=\"{Number(y)}\" stroke=\"#d8e7db\" stroke-opacity=\"0.08\"/>");

            if (mission.FrontLine.Count > 1)
            {
                var frontLinePoints = string.Join(" ", mission.FrontLine.Select(coordinate => Point(Project(coordinate))));
                svg.AppendLine($"<polyline points=\"{frontLinePoints}\" fill=\"none\" stroke=\"#f8d36a\" stroke-width=\"3\" stroke-opacity=\"0.85\" stroke-dasharray=\"9 7\"/>");
            }

            svg.AppendLine($"<line x1=\"{Number(home.x)}\" y1=\"{Number(home.y)}\" x2=\"{Number(center.x)}\" y2=\"{Number(center.y)}\" stroke=\"#9ed8ff\" stroke-width=\"2\" stroke-opacity=\"0.75\" stroke-dasharray=\"7 6\"/>");
            svg.AppendLine($"<text x=\"{Number(home.x + 8)}\" y=\"{Number(home.y - 8)}\" fill=\"#cdefff\" font-family=\"monospace\" font-size=\"13\">{ingress}</text>");

            for (var index = 0; index < objectiveCoordinates.Count; index++)
            {
                var point = Project(objectiveCoordinates[index]);
                svg.AppendLine($"<circle cx=\"{Number(point.x)}\" cy=\"{Number(point.y)}\" r=\"18\" fill=\"#ff5d4f\" fill-opacity=\"0.18\" stroke=\"#ffb09d\" stroke-width=\"2\"/>");
                svg.AppendLine($"<circle cx=\"{Number(point.x)}\" cy=\"{Number(point.y)}\" r=\"4\" fill=\"#ffe1cc\"/>");
                svg.AppendLine($"<text x=\"{Number(point.x + 24)}\" y=\"{Number(point.y + 5)}\" fill=\"#ffe1cc\" font-family=\"monospace\" font-size=\"14\">{objectiveLabel} {index + 1}</text>");
            }

            svg.AppendLine("</svg>");
            svg.AppendLine($"<p class=\"target-site-imagery-note\">{imageryNote}</p>");
            svg.AppendLine("</section>");

            return svg.ToString();
        }

    }
}
