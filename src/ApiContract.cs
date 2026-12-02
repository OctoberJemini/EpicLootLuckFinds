using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace LocalEpicLootLuckyFinds { internal static class ApiContract { internal static readonly string[] Entries = {
   "E|EpicLoot.Adventure.BountyState|Abandoned|4",
   "E|EpicLoot.Adventure.BountyState|Available|0",
   "E|EpicLoot.Adventure.BountyState|Claimed|3",
   "E|EpicLoot.Adventure.BountyState|Complete|2",
   "E|EpicLoot.Adventure.BountyState|InProgress|1",
   "E|EpicLoot.GatedItemType.GatedItemTypeMode|BossKillUnlocksCurrentBiomeItems|1",
   "E|EpicLoot.GatedItemType.GatedItemTypeMode|BossKillUnlocksNextBiomeItems|2",
   "E|EpicLoot.GatedItemType.GatedItemTypeMode|PlayerMustHaveCraftedItem|4",
   "E|EpicLoot.GatedItemType.GatedItemTypeMode|PlayerMustKnowRecipe|3",
   "E|EpicLoot.GatedItemType.GatedItemTypeMode|Unlimited|0",
   "F|EpicLoot.Adventure.AdventureDataManager|Gamble|True|True|EpicLoot.Adventure.Feature.GambleAdventureFeature",
   "F|EpicLoot.Adventure.AdventureSaveData|WorldID|False|True|System.Int64",
   "F|EpicLoot.Adventure.BountyInfo|Biome|False|True|Heightmap/Biome",
   "F|EpicLoot.Adventure.BountyInfo|PlayerID|False|True|System.Int64",
   "F|EpicLoot.Adventure.BountyInfo|RewardCoins|False|True|System.Int32",
   "F|EpicLoot.Adventure.BountyInfo|State|False|True|EpicLoot.Adventure.BountyState",
   "F|EpicLoot.Adventure.BountyListElement|NameText|False|True|UnityEngine.UI.Text",
   "F|EpicLoot.Adventure.BountyListElement|Tooltip|False|True|UITooltip",
   "F|EpicLoot.Adventure.Feature.SecretStashItemInfo|Cost|False|True|EpicLoot.Adventure.Currencies",
   "F|EpicLoot.Adventure.Feature.SecretStashItemInfo|GuaranteedRarity|False|True|System.Boolean",
   "F|EpicLoot.Adventure.Feature.SecretStashItemInfo|IsGamble|False|True|System.Boolean",
   "F|EpicLoot.Adventure.Feature.SecretStashItemInfo|Item|False|True|ItemDrop/ItemData",
   "F|EpicLoot.Adventure.Feature.SecretStashItemInfo|ItemID|False|True|System.String",
   "F|EpicLoot.Adventure.Feature.SecretStashItemInfo|Rarity|False|True|EpicLoot.ItemRarity",
   "F|EpicLoot.CreatureDecision|Biome|False|True|System.String",
   "F|EpicLoot.CreatureDecision|Name|False|True|System.String",
   "F|EpicLoot.CreatureSorterRunner|LastDecisions|True|False|System.Collections.Generic.List`1<EpicLoot.CreatureDecision>",
   "F|EpicLoot.GatedItemType.GatedItemTypeHelper|AllItemsWithDetails|True|True|System.Collections.Generic.Dictionary`2<System.String,EpicLoot.GatedItemType.GatedItemDetails>",
   "F|EpicLoot.GatedItemType.GatedItemTypeHelper|BiomesInOrder|True|True|System.Collections.Generic.List`1<Heightmap/Biome>",
   "F|EpicLoot.GatedItemType.GatedItemTypeHelper|BiomesToBossKeys|True|True|System.Collections.Generic.Dictionary`2<Heightmap/Biome,System.Collections.Generic.List`1<System.String>>",
   "F|EpicLoot.LootDrop|Item|False|True|System.String",
   "M|EpicLoot.Adventure.AdventureSaveData|GetBountyInfoByID|False|True|EpicLoot.Adventure.BountyInfo|System.String",
   "M|EpicLoot.Adventure.BountyInfo|get_ID|False|True|System.String|",
   "M|EpicLoot.Adventure.BountyListElement|SetItem|False|True|System.Void|EpicLoot.Adventure.BountyInfo",
   "M|EpicLoot.Adventure.Currencies|Clone|False|True|EpicLoot.Adventure.Currencies|",
   "M|EpicLoot.Adventure.Feature.AdventureFeature|GetCurrentInterval|False|True|System.Int32|",
   "M|EpicLoot.Adventure.Feature.BountiesAdventureFeature|GetAvailableBounties|False|True|System.Collections.Generic.List`1<EpicLoot.Adventure.BountyInfo>|System.Int32,System.Boolean,System.Collections.Generic.List`1<EpicLoot.Adventure.Feature.BountiesAdventureFeature/BountyFilterNote>",
   "M|EpicLoot.Adventure.Feature.GambleAdventureFeature|GetGambleID|True|True|System.String|EpicLoot.Adventure.Feature.SecretStashItemInfo",
   "M|EpicLoot.Adventure.Feature.GambleAdventureFeature|GetGambleItems|False|True|System.Collections.Generic.List`1<EpicLoot.Adventure.Feature.SecretStashItemInfo>|",
   "M|EpicLoot.Adventure.Feature.SecretStashItemInfo|.ctor|False|True|System.Void|System.String,ItemDrop/ItemData,EpicLoot.Adventure.Currencies,System.Boolean",
   "M|EpicLoot.Adventure.MerchantPanel|OnEnable|False|True|System.Void|",
   "M|EpicLoot.Adventure.PlayerExtensions_Adventure|GetAdventureSaveData|True|True|EpicLoot.Adventure.AdventureSaveData|Player",
   "M|EpicLoot.EpicLoot|CanBeMagicItem|True|True|System.Boolean|ItemDrop/ItemData",
   "M|EpicLoot.EpicLoot|GetGatedItemTypeMode|True|True|EpicLoot.GatedItemType.GatedItemTypeMode|",
   "M|EpicLoot.GatedItemType.GatedItemDetails|get_RequiredBosses|False|True|System.Collections.Generic.List`1<System.String>|",
   "M|EpicLoot.GatedItemType.GatedItemDetails|get_Type|False|True|System.String|",
   "M|EpicLoot.GatedItemType.GatedItemTypeHelper|GetGatedItemNameFromItemOrType|True|True|System.String|System.String,EpicLoot.GatedItemType.GatedItemTypeMode",
   "M|EpicLoot.LootDenyList|IsDenied|True|True|System.Boolean|System.String",
   "M|EpicLoot.LootRoller|AnyItemSpawnCheatsActive|True|True|System.Boolean|",
   "M|EpicLoot.LootRoller|SpawnNormalItem|True|False|System.Void|EpicLoot.LootDrop,System.String,UnityEngine.Vector3,System.Single,EpicLoot.LootRoller/LootOutput",
   "M|EpicLoot.LootRoller|TrySpawnUnidentified|True|False|System.Boolean|EpicLoot.LootDrop,UnityEngine.Vector3&,System.Single,EpicLoot.LootRoller/LootOutput",
   "P|EpicLoot.Adventure.BountyListElement|SetItem|info",
   "P|EpicLoot.Adventure.Feature.BountiesAdventureFeature|GetAvailableBounties|interval,removeAcceptedBounties,diagnostics",
   "P|EpicLoot.Adventure.Feature.GambleAdventureFeature|GetGambleID|itemInfo",
   "P|EpicLoot.Adventure.Feature.GambleAdventureFeature|GetGambleItems|",
   "P|EpicLoot.Adventure.MerchantPanel|OnEnable|",
   "P|EpicLoot.EpicLoot|GetGatedItemTypeMode|",
   "P|EpicLoot.LootRoller|SpawnNormalItem|lootDrop,objectName,dropPoint,luckFactor,output",
   "P|EpicLoot.LootRoller|TrySpawnUnidentified|lootDrop,dropPoint,luckFactor,output",
   "T|EpicLoot.Adventure.AdventureDataManager",
   "T|EpicLoot.Adventure.AdventureSaveData",
   "T|EpicLoot.Adventure.BountyInfo",
   "T|EpicLoot.Adventure.BountyListElement",
   "T|EpicLoot.Adventure.BountyState",
   "T|EpicLoot.Adventure.Currencies",
   "T|EpicLoot.Adventure.Feature.AdventureFeature",
   "T|EpicLoot.Adventure.Feature.BountiesAdventureFeature",
   "T|EpicLoot.Adventure.Feature.GambleAdventureFeature",
   "T|EpicLoot.Adventure.Feature.SecretStashItemInfo",
   "T|EpicLoot.Adventure.MerchantPanel",
   "T|EpicLoot.Adventure.PlayerExtensions_Adventure",
   "T|EpicLoot.CreatureDecision",
   "T|EpicLoot.CreatureSorterRunner",
   "T|EpicLoot.EpicLoot",
   "T|EpicLoot.GatedItemType.GatedItemDetails",
   "T|EpicLoot.GatedItemType.GatedItemTypeHelper",
   "T|EpicLoot.GatedItemType.GatedItemTypeMode",
   "T|EpicLoot.ItemRarity",
   "T|EpicLoot.LootDenyList",
   "T|EpicLoot.LootDrop",
   "T|EpicLoot.LootRoller",
   "T|EpicLoot.LootTable",
};

  internal static List<string> Check(Assembly assembly) {
   var failures=Compatibility.Check(assembly,Entries);
   if(FindRollTarget(assembly)==null)
    failures.Add("API changed: EpicLoot.LootRoller.RollLootTableInternal (per-table roll)");
   return failures;
  }

  // The prefix only consumes objectName. Epic Loot 0.16.1 added an options argument.
  internal static MethodInfo FindRollTarget(Assembly assembly) {
   var roller=assembly.GetType("EpicLoot.LootRoller");
   if(roller==null)return null;
   const string signature="M|EpicLoot.LootRoller|RollLootTableInternal|True|False|System.Void|EpicLoot.LootTable,System.Int32,System.String,UnityEngine.Vector3,EpicLoot.LootRoller/LootOutput";
   const string parameters="lootTable,level,objectName,dropPoint,output";
   var matches=roller.GetMethods(BindingFlags.NonPublic|BindingFlags.Static|BindingFlags.DeclaredOnly)
    .Where(method=>method.Name=="RollLootTableInternal")
    .Where(method=>{
     string key=Compatibility.MethodKey(method);
     string names=string.Join(",",method.GetParameters().Select(parameter=>parameter.Name));
     return (key==signature && names==parameters) ||
      (key==signature+",EpicLoot.LootRollOptions" && names==parameters+",options");
    }).ToArray();
   return matches.Length==1?matches[0]:null;
  }
 }
}
