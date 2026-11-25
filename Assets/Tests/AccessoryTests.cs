using EchoGame.Core.Save;
using EchoGame.Gameplay.Wardrobe;
using EchoGame.UI.Menu;
using NUnit.Framework;
using UnityEngine;

namespace EchoGame.Tests
{
    /// <summary>Head detection, anchors and wearing accessories (task 4.4d).</summary>
    public class AccessoryTests
    {
        private static readonly Color32 Hair = new Color32(197, 26, 234, 255);
        private static readonly Color32 Visor = new Color32(50, 55, 81, 255);
        private static readonly Color32 Clear = new Color32(0, 0, 0, 0);

        [Test]
        public void Rotate_FourQuarterTurns_ComeBack()
        {
            var cell = new Vector2Int(3, 1);
            Vector2Int turned = cell;
            for (int i = 0; i < 4; i++)
            {
                turned = HeadFinder.Rotate(turned, 1);
            }

            Assert.AreEqual(cell, turned);
            Assert.AreEqual(HeadFinder.Rotate(cell, 2), HeadFinder.Rotate(HeadFinder.Rotate(cell, 1), 1));
        }

        [Test]
        public void Rotate_TurnsCellsAroundTheCorner()
        {
            // The cell right of the corner goes above it after a quarter turn, as a Transform turns a sprite.
            Assert.AreEqual(new Vector2Int(-1, 0), HeadFinder.Rotate(new Vector2Int(0, 0), 1));
            Assert.AreEqual(new Vector2Int(-1, -1), HeadFinder.Rotate(new Vector2Int(0, 0), 2));
            Assert.AreEqual(new Vector2Int(-2, 0), HeadFinder.Rotate(new Vector2Int(0, 1), 1));
            Assert.AreEqual(new Vector2Int(0, -2), HeadFinder.Rotate(new Vector2Int(1, 0), 3));
        }

        [Test]
        public void Cut_KeepsOnlyHeadColoursInTheBox()
        {
            Color32[] pixels = Frame(8, 8, out _);
            pixels[2 * 8 + 2] = Hair;
            pixels[2 * 8 + 3] = new Color32(255, 216, 0, 255); // Jacket: not a head colour.
            pixels[7 * 8 + 7] = Hair; // Outside the box.

            HeadCell[] cells = HeadFinder.Cut(pixels, 8, 8, new RectInt(1, 1, 4, 4), new[] { Hair, Visor });

            Assert.AreEqual(1, cells.Length);
            Assert.AreEqual(new Vector2Int(1, 1), cells[0].Cell);
        }

        [Test]
        public void Find_UprightHead_GivesItsCorner()
        {
            HeadCell[] template = Template();
            Color32[] pixels = Frame(20, 20, out _);
            Stamp(pixels, 20, template, new Vector2Int(6, 9), 0);

            HeadPose pose = HeadFinder.Find(pixels, 20, 20, template);

            Assert.AreEqual(new Vector2Int(6, 9), pose.Origin);
            Assert.AreEqual(0, pose.QuarterTurns);
            Assert.AreEqual(template.Length, pose.Score);
        }

        [Test]
        public void Find_UpsideDownHead_GivesTheTurn()
        {
            HeadCell[] template = Template();
            Color32[] pixels = Frame(20, 20, out _);
            Stamp(pixels, 20, template, new Vector2Int(12, 10), 2);

            HeadPose pose = HeadFinder.Find(pixels, 20, 20, template);

            Assert.AreEqual(2, pose.QuarterTurns);
            Assert.AreEqual(new Vector2Int(12, 10), pose.Origin);
            Assert.AreEqual(template.Length, pose.Score);
        }

        [Test]
        public void Anchors_FindEveryColourCopyOfAFrame_AndHideHiddenFrames()
        {
            Sprite original = MakeSprite();
            Sprite painted = MakeSprite();
            Sprite hidden = MakeSprite();
            var anchors = ScriptableObject.CreateInstance<AccessoryAnchorsSO>();
            anchors.EditorSetFrames(16f, 10, new[]
            {
                new AccessoryAnchorsSO.Frame { Sprites = new[] { original, painted }, Socket = new Vector2(-6f, 42f), QuarterTurns = 2 },
                new AccessoryAnchorsSO.Frame { Sprites = new[] { hidden }, Hidden = true },
            });

            Assert.IsTrue(anchors.TryGetPose(painted, out Vector3 position, out Quaternion rotation));
            Assert.AreEqual(-6f / 16f, position.x, 1e-5f);
            Assert.AreEqual(42f / 16f, position.y, 1e-5f);
            Assert.AreEqual(180f, rotation.eulerAngles.z, 1e-3f);
            Assert.IsFalse(anchors.TryGetPose(hidden, out _, out _));
            Assert.IsFalse(anchors.TryGetPose(MakeSprite(), out _, out _));
            Assert.IsFalse(anchors.TryGetPose(null, out _, out _));
        }

        [Test]
        public void ResolveAccessory_WornAndOwned_IsWorn()
        {
            AccessorySO cap = MakeAccessory("wren_head_cap", CosmeticSlot.Head, 3);
            WardrobeCatalogSO catalog = MakeCatalog(cap);
            var save = new SaveData();
            save.Wardrobe.OwnedItemIds.Add(cap.Id);
            save.Wardrobe.Equip("wren", CosmeticSlot.Head, cap.Id);

            Assert.AreSame(cap, catalog.ResolveAccessory(save, CosmeticSlot.Head));
            Assert.IsNull(catalog.ResolveAccessory(save, CosmeticSlot.Neck));
        }

        [Test]
        public void ResolveAccessory_NotOwnedOrUnknown_IsNothing()
        {
            AccessorySO cap = MakeAccessory("wren_head_cap", CosmeticSlot.Head, 3);
            WardrobeCatalogSO catalog = MakeCatalog(cap);
            var save = new SaveData();
            save.Wardrobe.Equip("wren", CosmeticSlot.Head, cap.Id);
            Assert.IsNull(catalog.ResolveAccessory(save, CosmeticSlot.Head), "Equipped but never bought.");

            save.Wardrobe.Equip("wren", CosmeticSlot.Head, "wren_head_removed_later");
            Assert.IsNull(catalog.ResolveAccessory(save, CosmeticSlot.Head));
            Assert.IsNull(catalog.ResolveAccessory(null, CosmeticSlot.Head));
        }

        [Test]
        public void ResolveAccessory_ItemOfAnotherSlot_IsNothing()
        {
            AccessorySO scarf = MakeAccessory("wren_neck_scarf", CosmeticSlot.Neck, 2);
            WardrobeCatalogSO catalog = MakeCatalog(scarf);
            var save = new SaveData();
            save.Wardrobe.OwnedItemIds.Add(scarf.Id);
            // A broken save that puts a scarf on the head.
            save.Wardrobe.Equip("wren", CosmeticSlot.Head, scarf.Id);

            Assert.IsNull(catalog.ResolveAccessory(save, CosmeticSlot.Head));
        }

        [Test]
        public void Accessories_CountAsGroupsOfTheCatalog()
        {
            WardrobeCatalogSO catalog = MakeCatalog(MakeAccessory("a", CosmeticSlot.Head, 2), MakeAccessory("b", CosmeticSlot.Head, 3),
                MakeAccessory("c", CosmeticSlot.Neck, 2));

            Assert.AreEqual(2, catalog.CountIn(CosmeticSlot.Head));
            Assert.AreEqual(1, catalog.CountIn(CosmeticSlot.Neck));
            Assert.AreEqual(0, catalog.CountIn(CosmeticSlot.Colours));
        }

        [Test]
        public void Hint_WornAccessory_CanBeTakenOff()
        {
            Assert.AreEqual("ENTER  TAKE OFF", WardrobeMath.Hint(WardrobeItemState.Worn, 3, 0, true));
            Assert.AreEqual("WEARING NOW", WardrobeMath.Hint(WardrobeItemState.Worn, 3, 0, false));
            Assert.AreEqual("ENTER  BUY", WardrobeMath.Hint(WardrobeItemState.Affordable, 3, 5, true));
        }

        // A 3 × 2 head: two hair cells on top, a visor cell under the right one.
        private static HeadCell[] Template()
        {
            return new[]
            {
                new HeadCell(new Vector2Int(0, 1), Hair),
                new HeadCell(new Vector2Int(1, 1), Hair),
                new HeadCell(new Vector2Int(2, 1), Hair),
                new HeadCell(new Vector2Int(1, 0), Hair),
                new HeadCell(new Vector2Int(2, 0), Visor),
            };
        }

        private static Color32[] Frame(int width, int height, out int size)
        {
            size = width * height;
            var pixels = new Color32[size];
            for (int i = 0; i < size; i++)
            {
                pixels[i] = Clear;
            }

            return pixels;
        }

        private static void Stamp(Color32[] pixels, int width, HeadCell[] template, Vector2Int origin, int quarterTurns)
        {
            foreach (HeadCell cell in template)
            {
                Vector2Int at = origin + HeadFinder.Rotate(cell.Cell, quarterTurns);
                pixels[at.y * width + at.x] = cell.Colour;
            }
        }

        private static Sprite MakeSprite()
        {
            var texture = new Texture2D(4, 4);
            return Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), Vector2.zero, 16f);
        }

        private static AccessorySO MakeAccessory(string id, CosmeticSlot slot, int price)
        {
            var item = ScriptableObject.CreateInstance<AccessorySO>();
            item.EditorSetup(id, id.ToUpperInvariant(), "wren", price, new Color32(255, 255, 255, 255));
            item.EditorSetAccessory(slot, null, Vector2Int.zero, 1);
            return item;
        }

        private static WardrobeCatalogSO MakeCatalog(params CosmeticItemSO[] items)
        {
            var catalog = ScriptableObject.CreateInstance<WardrobeCatalogSO>();
            catalog.EditorSetup("wren", null, items);
            return catalog;
        }
    }
}
