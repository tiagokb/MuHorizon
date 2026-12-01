// <copyright file="PlayerLosesExperienceAfterDeathPlugInConfiguration.cs" company="MUnique">
// Licensed under the MIT License. See LICENSE file in the project root for full license information.
// </copyright>

namespace MUnique.OpenMU.GameLogic.PlugIns;

using System.ComponentModel.DataAnnotations;
using MUnique.OpenMU.DataModel.Composition;

/// <summary>
/// Configuration for the <see cref="QuestMonsterKillCountPlugInConfiguration"/>.
/// </summary>
public class PlayerLosesExperienceAfterDeathPlugInConfiguration
{
    /// <summary>
    /// Gets or sets the losses per level.
    /// </summary>
    /// <value>
    /// The losses per level.
    /// </value>
    [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.PlayerLosesExperienceAfterDeathPlugInConfiguration_LossesPerLevel_Name))]
    [MemberOfAggregate]
    [ScaffoldColumn(true)]
    public ICollection<LossOfLevel> LossesPerLevel { get; set; } = new List<LossOfLevel>();

    /// <summary>
    /// Defines the losses for a specific level range.
    /// </summary>
    public class LossOfLevel
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="LossOfLevel"/> class.
        /// </summary>
        public LossOfLevel()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="LossOfLevel"/> class.
        /// </summary>
        /// <param name="minimumLevel">The minimum level.</param>
        /// <param name="isMaster">If set to <c>true</c>, this entry only applies to master characters.</param>
        /// <param name="experienceLossPercentage">The experience loss percentage.</param>
        public LossOfLevel(int minimumLevel, bool isMaster, double experienceLossPercentage)
        {
            this.MinimumLevel = minimumLevel;
            this.IsMaster = isMaster;
            this.ExperienceLossPercentage = experienceLossPercentage;
        }

        /// <summary>
        /// Gets or sets the minimum level.
        /// </summary>
        /// <value>
        /// The minimum level.
        /// </value>
        [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.PlayerLosesExperienceAfterDeathPlugInConfiguration_MinimumLevel_Name))]
        public int MinimumLevel { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance applies only to master characters.
        /// </summary>
        [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.PlayerLosesExperienceAfterDeathPlugInConfiguration_IsMaster_Name))]
        public bool IsMaster { get; set; }

        /// <summary>
        /// Gets or sets the experience loss percentage.
        /// </summary>
        [Display(ResourceType = typeof(PlugInResources), Name = nameof(PlugInResources.PlayerLosesExperienceAfterDeathPlugInConfiguration_ExperienceLossPercentage_Name))]
        public double ExperienceLossPercentage { get; set; }
    }
}