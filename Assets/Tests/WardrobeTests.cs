using System.IO;
using EchoGame.Core.Save;
using EchoGame.Gameplay.Wardrobe;
using EchoGame.UI.Menu;
using NUnit.Framework;
using UnityEngine;

namespace EchoGame.Tests
{
    /// <summary>Token wallet, buying and wearing (task 4.4c).</summary>
    public class WardrobeTests
    {
        private string _folder;

        [SetUp]
        public void SetUp()
        {
            _folder = Path.Combine(Path.GetTempPath(), "EchoGameWardrobeTests_" + System.Guid.NewGuid().ToString("N"));
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_folder))
            {
                Directory.Delete(_folder, true);
            }
        }

        [Test]
        public void Tokens_AreBestStarsMinusSpent()
        {
            var data = new SaveData();
            data.RecordCompletion("1-01", 1, 30f, 3);
            data.RecordCompletion("1-02", 2, 90f, 1);

            Assert.AreEqual(4, data.Tokens);
        }

        [Test]
        public void Tokens_ReplayWithSameOrFewerStars_GivesNothing()
        {
            var data = new SaveData();
            data.RecordCompletion("1-01", 1, 60f, 2);
            data.RecordCompletion("1-01", 1, 55f, 2);
            data.RecordCompletion("1-01", 3, 99f, 1);

            Assert.AreEqual(2, data.Tokens);
        }

        [Test]
        public void Tokens_NewBestStars_PayOnlyTheDifference()
        {
            var data = new SaveData();
            data.RecordCompletion("1-01", 1, 90f, 1);
            data.RecordCompletion("1-01", 1, 30f, 3);

            Assert.AreEqual(3, data.Tokens);
        }

        [Test]
        public void TryBuy_SpendsTokens_KeepsLevelStars()
        {
            var data = new SaveData();
            data.RecordCompletion("1-01", 1, 30f, 3);
            data.RecordCompletion("1-02", 1, 30f, 3);

            Assert.IsTrue(data.TryBuy("wren_colours_ember", 4));

            Assert.AreEqual(2, data.Tokens);
            Assert.AreEqual(6, data.TotalStars);
            Assert.AreEqual(3, data.GetBestStars("1-01"));
            Assert.IsTrue(data.Wardrobe.Owns("wren_colours_ember"));
        }

        [Test]
        public void TryBuy_NotEnoughTokens_ChangesNothing()
        {
            var data = new SaveData();
            data.RecordCompletion("1-01", 1, 30f, 3);

            Assert.IsFalse(data.TryBuy("wren_colours_shadow", 10));

            Assert.AreEqual(3, data.Tokens);
            Assert.IsFalse(data.Wardrobe.Owns("wren_colours_shadow"));
        }

        [Test]
        public void TryBuy_Twice_PaysOnce()
        {
            var data = new SaveData();
            data.RecordCompletion("1-01", 1, 30f, 3);
            data.RecordCompletion("1-02", 1, 30f, 3);

            Assert.IsTrue(data.TryBuy("wren_colours_ember", 3));
            Assert.IsFalse(data.TryBuy("wren_colours_ember", 3));
            Assert.IsFalse(data.TryBuy("", 0));

            Assert.AreEqual(3, data.Tokens);
        }

        [Test]
        public void TryBuy_FreeItem_CostsNothing()
        {
            var data = new SaveData();

            Assert.IsTrue(data.TryBuy("wren_colours_courier", 0));

            Assert.AreEqual(0, data.Tokens);
            Assert.AreEqual(0, data.Wardrobe.SpentTokens);
        }

        [Test]
        public void Equip_OneItemPerSlotPerCharacter()
        {
            var wardrobe = new WardrobeData();

            Assert.IsTrue(wardrobe.Equip("wren", CosmeticSlot.Colours, "wren_colours_ember"));
            Assert.IsTrue(wardrobe.Equip("wren", CosmeticSlot.Colours, "wren_colours_mint"));
            Assert.IsFalse(wardrobe.Equip("wren", CosmeticSlot.Colours, "wren_colours_mint"));
            Assert.IsTrue(wardrobe.Equip("kai", CosmeticSlot.Colours, "kai_colours_red"));
            Assert.IsTrue(wardrobe.Equip("wren", CosmeticSlot.Head, "wren_head_cap"));

            Assert.AreEqual("wren_colours_mint", wardrobe.GetEquipped("wren", CosmeticSlot.Colours));
            Assert.AreEqual("kai_colours_red", wardrobe.GetEquipped("kai", CosmeticSlot.Colours));
            Assert.AreEqual("wren_head_cap", wardrobe.GetEquipped("wren", CosmeticSlot.Head));
            Assert.AreEqual(string.Empty, wardrobe.GetEquipped("wren", CosmeticSlot.Neck));
            Assert.AreEqual(3, wardrobe.Equipped.Count);
        }

        [Test]
        public void Equip_EmptyId_TakesTheSlotOff()
        {
            var wardrobe = new WardrobeData();
            wardrobe.Equip("wren", CosmeticSlot.Head, "wren_head_cap");

            Assert.IsTrue(wardrobe.Equip("wren", CosmeticSlot.Head, ""));
            Assert.IsFalse(wardrobe.Equip("wren", CosmeticSlot.Head, ""));

            Assert.AreEqual(string.Empty, wardrobe.GetEquipped("wren", CosmeticSlot.Head));
            Assert.AreEqual(0, wardrobe.Equipped.Count);
        }

        [Test]
        public void SaveThenLoad_KeepsWardrobe()
        {
            var save = new JsonSaveService(_folder);
            save.Data.RecordCompletion("1-01", 1, 30f, 3);
            save.Data.TryBuy("wren_colours_ember", 3);
            save.Data.Wardrobe.Equip("wren", CosmeticSlot.Colours, "wren_colours_ember");
            Assert.IsTrue(save.Save());

            var loaded = new JsonSaveService(_folder);

            Assert.AreEqual(0, loaded.Data.Tokens);
            Assert.AreEqual(3, loaded.Data.Wardrobe.SpentTokens);
            Assert.IsTrue(loaded.Data.Wardrobe.Owns("wren_colours_ember"));
            Assert.AreEqual("wren_colours_ember", loaded.Data.Wardrobe.GetEquipped("wren", CosmeticSlot.Colours));
        }

        [Test]
        public void Load_Version3Save_GetsTokensForStarsAlreadyEarned()
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(Path.Combine(_folder, JsonSaveService.DefaultFileName),
                "{\"Version\":3,\"LevelRecords\":[{\"LevelId\":\"1-01\",\"BestEchoes\":1,\"BestTime\":30.0,\"BestStars\":3}]}");

            var loaded = new JsonSaveService(_folder);

            Assert.AreEqual(SaveData.CurrentVersion, loaded.Data.Version);
            Assert.IsNotNull(loaded.Data.Wardrobe);
            Assert.AreEqual(3, loaded.Data.Tokens);
        }

        [Test]
        public void Load_BrokenWardrobe_IsCleanedUp()
        {
            Directory.CreateDirectory(_folder);
            File.WriteAllText(Path.Combine(_folder, JsonSaveService.DefaultFileName),
                "{\"Version\":4,\"Wardrobe\":{\"SpentTokens\":-5,\"OwnedItemIds\":[\"a\",\"\",\"a\"],"
                + "\"Equipped\":[{\"CharacterId\":\"wren\",\"Slot\":0,\"ItemId\":\"a\"},{\"CharacterId\":\"wren\",\"Slot\":0,\"ItemId\":\"b\"},"
                + "{\"CharacterId\":\"\",\"Slot\":1,\"ItemId\":\"c\"}]}}");

            var loaded = new JsonSaveService(_folder);
            WardrobeData wardrobe = loaded.Data.Wardrobe;

            Assert.AreEqual(0, wardrobe.SpentTokens);
            Assert.AreEqual(1, wardrobe.OwnedItemIds.Count);
            Assert.AreEqual(1, wardrobe.Equipped.Count);
            Assert.AreEqual("a", wardrobe.GetEquipped("wren", CosmeticSlot.Colours));
        }

        [Test]
        public void Catalog_ResolveColours_FallsBackToDefault()
        {
            var basic = MakeSet("wren_colours_courier", 0);
            var ember = MakeSet("wren_colours_ember", 3);
            var catalog = ScriptableObject.CreateInstance<WardrobeCatalogSO>();
            catalog.EditorSetup("wren", basic, new CosmeticItemSO[] { basic, ember });
            var data = new SaveData();

            Assert.AreSame(basic, catalog.ResolveColours(null), "no save");
            data.Wardrobe.Equip("wren", CosmeticSlot.Colours, "wren_colours_ember");
            Assert.AreSame(basic, catalog.ResolveColours(data), "worn but not owned");
            data.Wardrobe.OwnedItemIds.Add("wren_colours_ember");
            Assert.AreSame(ember, catalog.ResolveColours(data), "owned and worn");
            data.Wardrobe.Equip("wren", CosmeticSlot.Colours, "wren_colours_removed");
            Assert.AreSame(basic, catalog.ResolveColours(data), "item not in the catalog");
            Assert.AreEqual(2, catalog.CountIn(CosmeticSlot.Colours));
            Assert.AreEqual(0, catalog.CountIn(CosmeticSlot.Head));

            Object.DestroyImmediate(catalog);
            Object.DestroyImmediate(ember);
            Object.DestroyImmediate(basic);
        }

        [Test]
        public void Math_StateOfItem()
        {
            Assert.AreEqual(WardrobeItemState.Worn, WardrobeMath.StateOf(true, true, 3, 0));
            Assert.AreEqual(WardrobeItemState.Owned, WardrobeMath.StateOf(false, true, 3, 0));
            Assert.AreEqual(WardrobeItemState.Affordable, WardrobeMath.StateOf(false, false, 3, 3));
            Assert.AreEqual(WardrobeItemState.TooExpensive, WardrobeMath.StateOf(false, false, 4, 3));
        }

        [Test]
        public void Math_Texts()
        {
            Assert.AreEqual("FREE", WardrobeMath.FormatPrice(0));
            Assert.AreEqual("1 TOKEN", WardrobeMath.FormatPrice(1));
            Assert.AreEqual("10 TOKENS", WardrobeMath.FormatPrice(10));
            Assert.AreEqual("WORN", WardrobeMath.RowStatus(WardrobeItemState.Worn, 3));
            Assert.AreEqual("4 TOKENS", WardrobeMath.RowStatus(WardrobeItemState.TooExpensive, 4));
            Assert.AreEqual("NEED 1 MORE TOKEN", WardrobeMath.Hint(WardrobeItemState.TooExpensive, 4, 3));
            Assert.AreEqual("NEED 7 MORE TOKENS", WardrobeMath.Hint(WardrobeItemState.TooExpensive, 10, 3));
            Assert.AreEqual("TOKENS 12", WardrobeMath.FormatTokens(12));
        }

        [Test]
        public void Math_PreviewFrameLoops()
        {
            Assert.AreEqual(0, WardrobeMath.PreviewFrame(0f, 10f, 8));
            Assert.AreEqual(3, WardrobeMath.PreviewFrame(0.35f, 10f, 8));
            Assert.AreEqual(1, WardrobeMath.PreviewFrame(0.95f, 10f, 8));
            Assert.AreEqual(0, WardrobeMath.PreviewFrame(1f, 10f, 0));
        }

        private static ColourSetSO MakeSet(string id, int price)
        {
            var set = ScriptableObject.CreateInstance<ColourSetSO>();
            set.EditorSetup(id, id, "wren", price, new Color32(255, 255, 255, 255));
            return set;
        }
    }
}
