using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Models;

namespace Potentia.PotentiaCode.Character;

public class PotentiaRelicPool : CustomRelicPoolModel
{
    public override string EnergyColorName => ModelDb.CardPool<PotentiaCardPool>().EnergyColorName;
    public override Color LabOutlineColor => Potentia.Color;
}