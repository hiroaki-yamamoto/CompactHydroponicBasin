using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CompactHydroponicBasin.Tests;

/// <summary>
/// Verifies XML definition invariants for <c>CHB_CompactHydroponicBasin</c>.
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

    XElement? powerComp = basinDef
      .Element("comps")?
      .Elements("li")
      .FirstOrDefault(e =>
        string.Equals(
          e.Attribute("Class")?.Value,
          "CompProperties_Power",
          StringComparison.Ordinal));

    Assert.IsNotNull(powerComp);
    Assert.IsNull(powerComp.Element("transmitsPower"));
    Assert.IsNull(
      basinDef.Element("building")?.Element("allowWireConnection"));
    Assert.AreEqual(
      "false",
      basinDef.Element("neverMultiSelect")?.Value);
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
