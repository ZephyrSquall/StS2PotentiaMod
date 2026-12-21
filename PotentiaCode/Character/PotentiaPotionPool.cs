using BaseLib.Abstracts;
using Potentia.PotentiaCode.Extensions;
using Godot;
using MegaCrit.Sts2.Core.Models;

namespace Potentia.PotentiaCode.Character;

public class PotentiaPotionPool : CustomPotionPoolModel
{
    public override string EnergyColorName => ModelDb.CardPool<PotentiaCardPool>().EnergyColorName;
    public override Color LabOutlineColor => Potentia.Color;
}