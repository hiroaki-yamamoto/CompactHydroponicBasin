using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CompactHydroponicBasin.Tests;

/// <summary>
/// Verifies XML definition invariants for <c>CHB_CompactHydroponicBasin</c>
/// and its research projects.
/// </summary>
[TestClass]
public sealed class BuildingDefTests
{
  /// <summary>
  /// Ensures the basin renders on <c>LowPlant</c> (matching vanilla
  /// hydroponics) so opaque basin textures do not occlude cultivated crops.
  /// </summary>
  [TestMethod]
  public void CompactHydroponicBasinDef_UsesLowPlantAltitudeLayer()
  {
    XElement basinDef = LoadBasinDef();

    Assert.AreEqual(
      "LowPlant",
      basinDef.Element("altitudeLayer")?.Value);
  }

  /// <summary>
  /// Ensures the basin does not act as a power-grid transmitter while
  /// remaining multi-selectable for command palette actions.
  /// </summary>
  [TestMethod]
  public void CompactHydroponicBasinDef_DoesNotTransmitPower_AndMultiSelects()
  {
    XElement basinDef = LoadBasinDef();

    XElement? powerComp = FindComp(basinDef, "CompProperties_Power");

    Assert.IsNotNull(powerComp);
    Assert.IsNull(powerComp.Element("transmitsPower"));
    Assert.IsNull(
      basinDef.Element("building")?.Element("allowWireConnection"));
    Assert.AreEqual(
      "false",
      basinDef.Element("neverMultiSelect")?.Value);
  }

  /// <summary>
  /// Ensures core building stats, components, and minifiability match
  /// requirements and constants.
  /// </summary>
  [TestMethod]
  public void CompactHydroponicBasinDef_MatchesCoreRequirements()
  {
    XElement basinDef = LoadBasinDef();

    Assert.AreEqual("(2,2)", basinDef.Element("size")?.Value);
    Assert.AreEqual("2.8", basinDef.Element("fertility")?.Value);
    Assert.AreEqual(
      "4",
      basinDef.Element("constructionSkillPrerequisite")?.Value);
    Assert.AreEqual("MinifiedThing", basinDef.Element("minifiedDef")?.Value);
    Assert.AreEqual(
      "120",
      basinDef.Element("statBases")?.Element("WorkToBuild")?.Value);

    XElement? powerComp = FindComp(basinDef, "CompProperties_Power");
    Assert.AreEqual("50", powerComp?.Element("basePowerConsumption")?.Value);

    XElement? lampComp = FindComp(
      basinDef,
      "CompactHydroponicBasin.CompProperties_BuiltInSunLamp");
    Assert.AreEqual(
      "2900",
      lampComp?.Element("extraPowerConsumption")?.Value);

    XElement? glowerComp = FindComp(basinDef, "CompProperties_Glower");
    Assert.AreEqual(
      "CompactHydroponicBasin.CompBuiltInSunLampGlower",
      glowerComp?.Element("compClass")?.Value);
    Assert.AreEqual("0", glowerComp?.Element("overlightRadius")?.Value);
  }

  /// <summary>
  /// Ensures all eight research projects exist with expected costs, tech
  /// levels, and prerequisite chains.
  /// </summary>
  [TestMethod]
  [DataRow("CHB_Res_Basin", "300", "Industrial", "Hydroponics")]
  [DataRow("CHB_Res_SunLamp", "500", "Industrial", "CHB_Res_Basin")]
  [DataRow("CHB_Res_AdvCult", "800", "Industrial", "CHB_Res_SunLamp")]
  [DataRow("CHB_Res_Densify1", "1000", "Industrial", "CHB_Res_Basin")]
  [DataRow("CHB_Res_Densify2", "1000", "Industrial", "CHB_Res_Densify1")]
  [DataRow("CHB_Res_Densify3", "1000", "Industrial", "CHB_Res_Densify2")]
  [DataRow("CHB_Res_Densify4", "1000", "Industrial", "CHB_Res_Densify3")]
  [DataRow("CHB_Res_Densify5", "1000", "Industrial", "CHB_Res_Densify4")]
  public void ResearchProjectDefs_MatchSpecification(
    string defName,
    string expectedCost,
    string expectedTechLevel,
    string expectedPrereq)
  {
    string xmlPath = ResolveDefPath(
      "Defs",
      "ResearchProjectDefs",
      "ResearchProjects_CHBasin.xml");
    XDocument doc = XDocument.Load(xmlPath);

    XElement? proj = doc
      .Root?
      .Elements("ResearchProjectDef")
      .FirstOrDefault(e =>
        string.Equals(
          e.Element("defName")?.Value,
          defName,
          StringComparison.Ordinal));

    Assert.IsNotNull(proj);
    Assert.AreEqual(expectedCost, proj.Element("baseCost")?.Value);
    Assert.AreEqual(expectedTechLevel, proj.Element("techLevel")?.Value);
    Assert.AreEqual(
      expectedPrereq,
      proj.Element("prerequisites")?.Element("li")?.Value);
  }

  private static XElement? FindComp(XElement basinDef, string className)
  {
    return basinDef
      .Element("comps")?
      .Elements("li")
      .FirstOrDefault(e =>
        string.Equals(
          e.Attribute("Class")?.Value,
          className,
          StringComparison.Ordinal));
  }

  private static XElement LoadBasinDef()
  {
    string xmlPath = ResolveDefPath(
      "Defs",
      "ThingDefs_Buildings",
      "Buildings_CHBasin.xml");
    XDocument doc = XDocument.Load(xmlPath);

    XElement? basinDef = doc
      .Root?
      .Elements("ThingDef")
      .FirstOrDefault(e =>
        string.Equals(
          e.Element("defName")?.Value,
          BasinConstants.BuildingDefName,
          StringComparison.Ordinal));

    Assert.IsNotNull(basinDef);
    return basinDef;
  }

  private static string ResolveDefPath(params string[] relativeParts)
  {
    DirectoryInfo? dir = new(AppContext.BaseDirectory);
    while (dir != null)
    {
      string candidate = Path.Combine(
        [dir.FullName, ..relativeParts]);
      if (File.Exists(candidate))
      {
        return candidate;
      }

      dir = dir.Parent;
    }

    throw new FileNotFoundException(
      $"Could not locate {Path.Combine(relativeParts)}.");
  }
}
