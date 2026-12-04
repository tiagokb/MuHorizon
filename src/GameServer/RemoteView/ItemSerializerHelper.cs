// <copyright file="ItemSerializerHelper.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameServer.RemoteView;

using MUnique.OpenMU.DataModel.Configuration.Items;
using MUnique.OpenMU.DataModel.Entities;
using MUnique.OpenMU.GameLogic;
using MUnique.OpenMU.Persistence;

/// <summary>
/// A helper class to <see cref="ItemSerializer"/>.
/// </summary>
public static class ItemSerializerHelper
{
    /// <summary>
    /// No socket.
    /// </summary>
    internal const byte NoSocket = 0xFF;

    /// <summary>
    /// The Black Fenrir flag.
    /// </summary>
    private const byte BlackFenrirFlag = 0x01;

    /// <summary>
    /// The Blue Fenrir flag.
    /// </summary>
    private const byte BlueFenrirFlag = 0x02;

    /// <summary>
    /// The Gold Fenrir flag.
    /// </summary>
    private const byte GoldFenrirFlag = 0x04;

    /// <summary>
    /// Gets the excellent (or wing) option byte for an item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns>The byte.</returns>
    public static byte GetExcellentByte(Item item)
    {
        byte result = 0;
        var excellentOptions = item.ItemOptions.Where(o => o.ItemOption?.OptionType == ItemOptionTypes.Excellent || o.ItemOption?.OptionType == ItemOptionTypes.Wing);

        foreach (var option in excellentOptions)
        {
            result |= (byte)(1 << (option.ItemOption!.Number - 1));
        }

        return result;
    }

    /// <summary>
    /// Reads the Fenrir options for an item.
    /// </summary>
    /// <param name="fenrirByte">The fenrir byte.</param>
    /// <param name="persistenceContext">The persistence context.</param>
    /// <param name="item">The item.</param>
    public static void ReadFenrirOptions(byte fenrirByte, IContext persistenceContext, Item item)
    {
        if (fenrirByte == 0)
        {
            return;
        }

        AddFenrirOptionIfFlagSet(fenrirByte, BlackFenrirFlag, ItemOptionTypes.BlackFenrir, persistenceContext, item);
        AddFenrirOptionIfFlagSet(fenrirByte, BlueFenrirFlag, ItemOptionTypes.BlueFenrir, persistenceContext, item);
        AddFenrirOptionIfFlagSet(fenrirByte, GoldFenrirFlag, ItemOptionTypes.GoldFenrir, persistenceContext, item);
    }

    /// <summary>
    /// Gets the Fenrir byte from an item.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <returns>The byte.</returns>
    public static byte GetFenrirByte(Item item)
    {
        byte result = 0;
        if (item.ItemOptions.Any(o => o.ItemOption?.OptionType == ItemOptionTypes.BlackFenrir))
        {
            result |= BlackFenrirFlag;
        }

        if (item.ItemOptions.Any(o => o.ItemOption?.OptionType == ItemOptionTypes.BlueFenrir))
        {
            result |= BlueFenrirFlag;
        }

        if (item.ItemOptions.Any(o => o.ItemOption?.OptionType == ItemOptionTypes.GoldFenrir))
        {
            result |= GoldFenrirFlag;
        }

        return result;
    }

    /// <summary>
    /// Adds the luck option to an item.
    /// </summary>
    /// <param name="persistenceContext">The persistence context.</param>
    /// <param name="item">The item.</param>
    /// <exception cref="ArgumentException">If the luck option is not part of the item's <see cref="ItemDefinition"/>.</exception>
    public static void AddLuckOption(IContext persistenceContext, Item item)
    {
        var luckOption = item.Definition!.PossibleItemOptions
                             .SelectMany(o => o.PossibleOptions.Where(i => i.OptionType == ItemOptionTypes.Luck))
                             .FirstOrDefault()
                         ?? throw new ArgumentException($"The luck flag was set, but luck option is not defined as possible option in the item definition ({item.Definition.Number}, {item.Definition.Group}).");
        var optionLink = persistenceContext.CreateNew<ItemOptionLink>();
        optionLink.ItemOption = luckOption;
        item.ItemOptions.Add(optionLink);
    }

    /// <summary>
    /// Reads the wing option bits of an item.
    /// </summary>
    /// <param name="wingBits">The wing bits.</param>
    /// <param name="persistenceContext">The persistence context.</param>
    /// <param name="item">The item.</param>
    public static void ReadWingOptionBits(int wingBits, IContext persistenceContext, Item item)
    {
        var wingOptionDefinition = item.Definition!.PossibleItemOptions.First(o =>
            o.PossibleOptions.Any(i => i.OptionType == ItemOptionTypes.Wing));
        foreach (var wingOption in wingOptionDefinition.PossibleOptions)
        {
            var optionMask = 1 << (wingOption.Number - 1);
            if ((wingBits & optionMask) == optionMask)
            {
                var optionLink = persistenceContext.CreateNew<ItemOptionLink>();
                optionLink.ItemOption = wingOption;
                item.ItemOptions.Add(optionLink);
            }
        }
    }

    /// <summary>
    /// Reads the excellent option bits of an item.
    /// </summary>
    /// <param name="excellentBits">The excellent bits.</param>
    /// <param name="persistenceContext">The persistence context.</param>
    /// <param name="item">The item.</param>
    public static void ReadExcellentOptionBits(int excellentBits, IContext persistenceContext, Item item)
    {
        var excellentOptionDefinition = item.Definition!.PossibleItemOptions.First(o =>
            o.PossibleOptions.Any(i => i.OptionType == ItemOptionTypes.Excellent));
        foreach (var excellentOption in excellentOptionDefinition.PossibleOptions)
        {
            var optionMask = 1 << (excellentOption.Number - 1);
            if ((excellentBits & optionMask) == optionMask)
            {
                var optionLink = persistenceContext.CreateNew<ItemOptionLink>();
                optionLink.ItemOption = excellentOption;
                item.ItemOptions.Add(optionLink);
            }
        }
    }

    /// <summary>
    /// Adds a "normal" option to an item.
    /// </summary>
    /// <param name="optionNumber">The option number.</param>
    /// <param name="optionLevel">The option level.</param>
    /// <param name="persistenceContext">The persistence context.</param>
    /// <param name="item">The item.</param>
    /// <exception cref="ArgumentException">If the "normal" option is not part of the item's <see cref="ItemDefinition"/>.</exception>
    public static void AddNormalOption(int optionNumber, int optionLevel, IContext persistenceContext, Item item)
    {
        if (optionLevel == 0)
        {
            return;
        }

        var option = item.Definition?.PossibleItemOptions.SelectMany(o => o.PossibleOptions.Where(i => i.OptionType == ItemOptionTypes.Option && i.Number == optionNumber))
                         .FirstOrDefault()
                     ?? throw new ArgumentException($"The option with level {optionLevel} and number {optionNumber} is not defined as possible option in the item definition ({item.Definition?.Number}, {item.Definition?.Group}).");
        var optionLink = persistenceContext.CreateNew<ItemOptionLink>();
        optionLink.ItemOption = option;
        optionLink.Level = optionLevel;
        item.ItemOptions.Add(optionLink);
    }

    /// <summary>
    /// Adds an ancient option to an item.
    /// </summary>
    /// <param name="setDiscriminator">The set discriminator number.</param>
    /// <param name="bonusLevel">The ancient bonus level.</param>
    /// <param name="persistenceContext">The persistence context.</param>
    /// <param name="item">The item.</param>
    /// <exception cref="ArgumentException">If the set discriminator number is ambiguous with regards to <see cref="ItemDefinition.PossibleItemOptions"/>.</exception>
    public static void AddAncientOption(int setDiscriminator, int bonusLevel, IContext persistenceContext, Item item)
    {
        var ancientSets = item.Definition!.PossibleItemSetGroups
            .Where(set => set.Options?.PossibleOptions.Any(o => o.OptionType == ItemOptionTypes.AncientOption) ?? false)
            .SelectMany(i => i.Items).Where(i => i.ItemDefinition == item.Definition)
            .Where(set => set.AncientSetDiscriminator == setDiscriminator).ToList();
        if (ancientSets.Count > 1)
        {
            throw new ArgumentException($"Ambiguous ancient set discriminator: {ancientSets.Count} sets with discriminator {setDiscriminator} found for item definition ({item.Definition.Number}, {item.Definition.Group}).");
        }

        var itemOfSet = ancientSets.FirstOrDefault()
                        ?? throw new ArgumentException($"Couldn't find ancient set (discriminator {setDiscriminator}) for item ({item.Definition.Number}, {item.Definition.Group}).");
        item.ItemSetGroups.Add(itemOfSet);
        if (bonusLevel > 0)
        {
            var optionLink = persistenceContext.CreateNew<ItemOptionLink>();
            optionLink.ItemOption = itemOfSet.BonusOption;
            optionLink.Level = bonusLevel;
            item.ItemOptions.Add(optionLink);
        }
    }

    private static void AddFenrirOptionIfFlagSet(byte fenrirByte, byte fenrirFlag, ItemOptionType fenrirOptionType, IContext persistenceContext, Item item)
    {
        var isFlagSet = (fenrirByte & fenrirFlag) == fenrirFlag;
        if (!isFlagSet)
        {
            return;
        }

        var blackOption = item.Definition!.PossibleItemOptions.FirstOrDefault(o => o.PossibleOptions.Any(p => p.OptionType == fenrirOptionType))
                          ?? throw new ArgumentException($"The fenrir flag {fenrirFlag} in {fenrirByte} was set, but the option is not defined as possible option in the item definition ({item.Definition.Number}, {item.Definition.Group}).");
        var optionLink = persistenceContext.CreateNew<ItemOptionLink>();
        optionLink.ItemOption = blackOption.PossibleOptions.First();
        item.ItemOptions.Add(optionLink);
    }
}