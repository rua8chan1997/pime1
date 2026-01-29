using System.Collections.Generic;
using System.Linq;
using System.Text;
using Game.Scripts.Level;
using MapTool.Data;

namespace MapTool.Core
{
    public static class MapDataValidator
    {
        public static bool Validate(LevelData data, ItemDatabaseSO itemDatabase, out string report)
        {
            var errors = new List<string>();
            var warnings = new List<string>();

            if (data == null)
            {
                report = "No level data to validate.";
                return false;
            }
            
            // Level 1: Critical Errors
            CheckEmptyRowsOrColumns(data, errors);
            CheckUnassignedGrills(data, errors);
            CheckShowedSlots(data, errors);
            CheckUncraftableItems(data, itemDatabase, errors);
            CheckInvalidItemIds(data, itemDatabase, errors);
            CheckMatch3Requirements(data, itemDatabase, errors);

            // Level 3: Warnings
            CheckLevelSettings(data, warnings);

            // Generate Report
            return BuildReport(errors, warnings, out report);
        }

        private static void CheckEmptyRowsOrColumns(LevelData data, List<string> errors)
        {
            var allRowsAndColumns = data.grillRows.Concat(data.grillColumns);
            foreach (var rc in allRowsAndColumns)
            {
                if (rc.listGrill.Count == 0)
                {
                    errors.Add($"Row/Column ID {rc.rcId} is empty and contains no grills.");
                }
            }
        }

        private static void CheckUnassignedGrills(LevelData data, List<string> errors)
        {
            var allRowsAndColumns = data.grillRows.Concat(data.grillColumns);
            foreach (var rc in allRowsAndColumns)
            {
                for(int i = 0; i < rc.listGrill.Count; i++)
                {
                    if (rc.listGrill[i].grillId == -1)
                    {
                        errors.Add($"Row/Column ID {rc.rcId} has an unassigned grill at slot {i}.");
                    }
                }
            }
        }
        
        private static void CheckShowedSlots(LevelData data, List<string> errors)
        {
            if (data.waitingList.showedSlots > data.waitingList.listSlots.Count)
                errors.Add("Waiting List: 'Showed Slots' is greater than the total number of slots.");

            if (data.requirementList.showedSlots > data.requirementList.listSlots.Count)
                errors.Add("Requirement List: 'Showed Slots' is greater than the total number of slots.");
            
            if (data.requirementList.listSlots.Count > 0 && data.requirementList.showedSlots <= 0)
                errors.Add("Requirement List has items, but 'Showed Slots' is not a positive number.");
        }

        private static void CheckUncraftableItems(LevelData data, ItemDatabaseSO itemDatabase, List<string> errors)
        {
             // This is a complex validation and requires knowledge of the game's crafting logic.
             // For now, we will assume a simple check: are required items present initially?
             // A more advanced implementation would recursively check recipes.
            var availableItems = new HashSet<int>();
            var allGrills = data.grillRows.SelectMany(r => r.listGrill).Concat(data.grillColumns.SelectMany(c => c.listGrill));
            foreach (var grill in allGrills)
            {
                foreach (var item in grill.listItems)
                {
                    if(item.itemId != -1)
                        availableItems.Add(item.itemId);
                }
            }

            foreach (var reqSlot in data.requirementList.listSlots)
            {
                if (reqSlot.matchItemId != -1 && !availableItems.Contains(reqSlot.matchItemId))
                {
                    var itemDef = itemDatabase.allItems.FirstOrDefault(i => i.id == reqSlot.matchItemId);
                    var itemName = itemDef != null ? itemDef.sprite.name : "Unknown Item";
                    errors.Add($"Required item '{itemName}' (ID: {reqSlot.matchItemId}) is not available on any grill.");
                }
            }
        }
        
        private static void CheckInvalidItemIds(LevelData data, ItemDatabaseSO itemDatabase, List<string> errors)
        {
            var allItemIds = new HashSet<int>(itemDatabase.allItems.Select(i => i.id));

            var itemsToCheck = data.grillRows.SelectMany(r => r.listGrill)
                .Concat(data.grillColumns.SelectMany(c => c.listGrill))
                .SelectMany(g => g.listItems)
                .Select(i => i.itemId)
                .Concat(data.requirementList.listSlots.Select(s => s.matchItemId));

            foreach (var itemId in itemsToCheck)
            {
                if (itemId != -1 && !allItemIds.Contains(itemId))
                {
                    errors.Add($"Invalid Item ID: {itemId} is used in the map but not found in the Item Database.");
                }
            }
        }

        private static void CheckMatch3Requirements(LevelData data, ItemDatabaseSO itemDatabase, List<string> errors)
        {
            if (data.requirementList?.listSlots == null) return;

            var requiredItems = data.requirementList.listSlots
                .Where(slot => slot.matchItemId != -1)
                .GroupBy(slot => slot.matchItemId);

            var initialItemsOnBoard = data.grillRows.SelectMany(r => r.listGrill)
                .Concat(data.grillColumns.SelectMany(c => c.listGrill))
                .SelectMany(g => g.listItems)
                .Where(item => item.itemId != -1)
                .GroupBy(item => item.itemId);

            foreach (var group in requiredItems)
            {
                int requiredItemId = group.Key;
                int requiredSlotCount = group.Count();

                var initialItemGroup = initialItemsOnBoard.FirstOrDefault(g => g.Key == requiredItemId);
                int initialItemCount = initialItemGroup?.Count() ?? 0;

                if (initialItemCount % 3 != 0)
                {
                    var itemDef = itemDatabase.allItems.FirstOrDefault(i => i.id == requiredItemId);
                    var itemName = itemDef != null ? itemDef.sprite.name : "Unknown Item";
                    errors.Add($"Item '{itemName}' (ID: {requiredItemId}): Has {initialItemCount} units on the board, which is not a multiple of 3.");
                }
                else if (requiredSlotCount != initialItemCount / 3)
                {
                    var itemDef = itemDatabase.allItems.FirstOrDefault(i => i.id == requiredItemId);
                    var itemName = itemDef != null ? itemDef.sprite.name : "Unknown Item";
                    errors.Add($"Item '{itemName}' (ID: {requiredItemId}): Requires {requiredSlotCount} slots, but with {initialItemCount} items on board, it should be {initialItemCount / 3} slots.");
                }
            }
        }
        
        private static void CheckLevelSettings(LevelData data, List<string> warnings)
        {
            if (data.levelIndex <= 0)
                warnings.Add("Level Index should be a positive number.");
            if (data.cooldown <= 0)
                warnings.Add("Cooldown should be a positive number.");
        }

        private static bool BuildReport(List<string> errors, List<string> warnings, out string report)
        {
            var sb = new StringBuilder();
            bool success = errors.Count == 0;

            if (success && warnings.Count == 0)
            {
                report = "Validation successful! No issues found.";
                return true;
            }

            if (!success)
            {
                sb.AppendLine("Validation FAILED with critical errors:");
                errors.ForEach(e => sb.AppendLine($"- {e}"));
                if (warnings.Count > 0) sb.AppendLine();
            }

            if (warnings.Count > 0)
            {
                sb.AppendLine("Validation PASSED with warnings:");
                warnings.ForEach(w => sb.AppendLine($"- {w}"));
            }

            report = sb.ToString();
            return success;
        }
    }
}
