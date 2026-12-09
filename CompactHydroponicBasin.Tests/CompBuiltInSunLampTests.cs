using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CompactHydroponicBasin.Tests;

/// <summary>
/// Unit tests for pure Built-in Sun Lamp state and power calculations in
/// <see cref="BasinMath"/>.
/// </summary>
[TestClass]
public sealed class CompBuiltInSunLampTests
{
  /// <summary>
  /// Verifies that effective sun lamp state is gated by research unlock status
  /// without requiring mutation of the persisted toggle state.
  /// </summary>
  [TestMethod]
  [DataRow(false, false, false)]
  [DataRow(true, false, false)]
  [DataRow(false, true, false)]
  [DataRow(true, true, true)]
  public void ComputeEffectiveSunLampEnabled_CombinesStoredAndUnlockedFlags(
    bool storedEnabled,
    bool sunLampUnlocked,
    bool expectedEffective)
  {
    Assert.AreEqual(
      expectedEffective,
      BasinMath.ComputeEffectiveSunLampEnabled(
        storedEnabled,
        sunLampUnlocked));
  }

  /// <summary>
  /// Verifies that toggling the sun lamp on is blocked while research is
  /// locked and permitted once unlocked.
  /// </summary>
  [TestMethod]
  [DataRow(true, false, false)]
  [DataRow(false, false, false)]
  [DataRow(true, true, true)]
  [DataRow(false, true, false)]
  public void ComputeNextSunLampEnabled_AllowsEnableOnlyWhenUnlocked(
    bool requestedEnabled,
    bool sunLampUnlocked,
    bool expectedNext)
  {
    Assert.AreEqual(
      expectedNext,
      BasinMath.ComputeNextSunLampEnabled(
        requestedEnabled,
        sunLampUnlocked));
  }

  /// <summary>
  /// Verifies that total power consumption matches standby (50 W) when off or
  /// locked, and 2,950 W when stored as enabled and unlocked.
  /// </summary>
  [TestMethod]
  [DataRow(false, false, 50f)]
  [DataRow(true, false, 50f)]
  [DataRow(false, true, 50f)]
  [DataRow(true, true, 2950f)]
  public void ComputeBasinPowerConsumption_MatchesExpectedWattage(
    bool storedEnabled,
    bool sunLampUnlocked,
    float expectedWatts)
  {
    float actual = BasinMath.ComputeBasinPowerConsumption(
      BasinConstants.BasePowerConsumptionWatts,
      BasinConstants.SunLampExtraPowerWatts,
      storedEnabled,
      sunLampUnlocked);

    Assert.AreEqual(expectedWatts, actual, 0.001f);
  }
}
