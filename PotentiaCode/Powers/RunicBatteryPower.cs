using MegaCrit.Sts2.Core.Entities.Powers;

namespace Potentia.PotentiaCode.Powers;

// The actual logic for this power lies in RunicBatteryPatches, which checks if the card's owner has this power.
public class RunicBatteryPower() : PotentiaPower
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
}