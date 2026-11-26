using Intersect.Enums;
using Intersect.GameObjects.Ranges;
using Newtonsoft.Json;

// ReSharper disable InconsistentNaming

namespace Intersect.Framework.Core.GameObjects.Items;

public partial class EquipmentProperties
{
    [JsonIgnore]
    public ItemRange StatRange_Strength
    {
        get => StatRanges.TryGetValue(Stat.Strength, out var range) ? range : StatRange_Strength = new ItemRange();
        set => StatRanges[Stat.Strength] = value;
    }

    [JsonIgnore]
    public ItemRange StatRange_Dexterity
    {
        get => StatRanges.TryGetValue(Stat.Dexterity, out var range) ? range : StatRange_Dexterity = new ItemRange();
        set => StatRanges[Stat.Dexterity] = value;
    }

    [JsonIgnore]
    public ItemRange StatRange_Intelligence
    {
        get =>
            StatRanges.TryGetValue(Stat.Intelligence, out var range) ? range : StatRange_Intelligence = new ItemRange();
        set => StatRanges[Stat.Intelligence] = value;
    }

    [JsonIgnore]
    public ItemRange StatRange_Stamina
    {
        get => StatRanges.TryGetValue(Stat.Stamina, out var range) ? range : StatRange_Stamina = new ItemRange();
        set => StatRanges[Stat.Stamina] = value;
    }

    [JsonIgnore]
    public ItemRange StatRange_Spirit
    {
        get => StatRanges.TryGetValue(Stat.Spirit, out var range) ? range : StatRange_Spirit = new ItemRange();
        set => StatRanges[Stat.Spirit] = value;
    }

    [JsonIgnore]
    public ItemRange StatRange_Luck
    {
        get => StatRanges.TryGetValue(Stat.Luck, out var range) ? range : StatRange_Luck = new ItemRange();
        set => StatRanges[Stat.Luck] = value;
    }
}