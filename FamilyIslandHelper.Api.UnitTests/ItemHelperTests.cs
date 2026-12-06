using FamilyIslandHelper.Api.Helpers;
using FamilyIslandHelper.Api.Models.Abstract;
using Xunit;

namespace FamilyIslandHelper.Api.UnitTests
{
	public class ItemHelperTests
	{
		private static readonly ItemHelper StaticItemHelper = new ItemHelper(ApiVersion.v2);

		private ItemHelper itemHelper;

		public ItemHelperTests()
		{
			itemHelper = new ItemHelper(ApiVersion.v2);
		}

		[Theory]
		[InlineData(ApiVersion.v2)]
		public void When_GetResourcesNames_Then_AllResourcesHavePictures(ApiVersion apiVersion)
		{
			itemHelper = new ItemHelper(apiVersion);

			var actualResourcesNames = itemHelper.GetResourcesNames();

			foreach (var resourceName in actualResourcesNames)
			{
				using var stream = itemHelper.GetResourceImageStreamByName(resourceName);

				Assert.True(stream.Length > 0, $"The picture of '{resourceName}' is empty.");
			}
		}

		[Theory]
		[InlineData("itemName")]
		public void When_FindItemByNameWithNullParameter_Then_ThrowsException(string expectedParamName)
		{
			var exception = Assert.Throws<ArgumentNullException>(() => itemHelper.FindItemByName(null));

			Assert.Equal(expectedParamName, exception.ParamName);
		}

		[Theory]
		[InlineData(ApiVersion.v2, "Lace", typeof(ProducibleItem))]
		[InlineData(ApiVersion.v2, "Stone", typeof(ResourceItem))]
		public void When_FindItemByName_Then_ReturnCorrectItem(ApiVersion apiVersion, string itemName, Type expectedItemType)
		{
			itemHelper = new ItemHelper(apiVersion);

			var actualItem = itemHelper.FindItemByName(itemName);

			Assert.IsAssignableFrom(expectedItemType, actualItem);
			Assert.Equal(itemName, actualItem.Id);
		}

		[Theory]
		[InlineData("Cone123", null)]
		public void When_FindItemByNameForNotExistedItem_Then_ReturnNull(string itemName, Item? expectedItem)
		{
			var actualItem = itemHelper.FindItemByName(itemName);

			Assert.Equal(expectedItem, actualItem);
		}

		[Theory]
		[InlineData(ApiVersion.v2, "Lace")]
		public void When_TryToCreateProducibleItem_Then_ReturnCorrectProducibleItem(ApiVersion apiVersion, string itemTypeString)
		{
			itemHelper = new ItemHelper(apiVersion);

			var item = itemHelper.CreateProducibleItem(itemTypeString);

			Assert.Equal(itemTypeString, item.Id);
		}

		[Theory]
		[InlineData("Stone")]
		[InlineData("Cone123")]
		public void When_TryToCreateProducibleItemForNotProducibleItem_Then_ThrowsException(string itemTypeString)
		{
			var exception = Assert.Throws<ArgumentException>(() => itemHelper.CreateProducibleItem(itemTypeString));

			Assert.Equal("itemTypeString", exception.ParamName);
		}

		[Theory]
		[InlineData("Stone")]
		public void When_TryToCreateResourceItem_Then_ReturnCorrectResourceItem(string itemTypeString)
		{
			var item = itemHelper.CreateResourceItem(itemTypeString);

			Assert.Equal(itemTypeString, item.Id);
		}

		[Theory]
		[InlineData("Lace")]
		[InlineData("Cone123")]
		public void When_TryToCreateResourceItemForNotResource_Then_ThrowsException(string itemTypeString)
		{
			var exception = Assert.Throws<ArgumentException>(() => itemHelper.CreateResourceItem(itemTypeString));

			Assert.Equal("itemTypeString", exception.ParamName);
		}

		[Fact]
		public void When_FindSameItemTwice_Then_ReturnSameInstance()
		{
			Assert.Same(itemHelper.FindItemByName("Rope"), itemHelper.FindItemByName("Rope"));
		}

		private static Item GetItem(string itemName) => StaticItemHelper.FindItemByName(itemName)!;

		public static IEnumerable<object[]> CompareItemsWithDifferentCount_TestData()
		{
			yield return new object[] { GetItem("Lace"), 2, GetItem("Lace"), 2,
				"2 'Шнурок' и 2 'Шнурок' равны по энергии." };

			yield return new object[] { GetItem("Rope"), 5, GetItem("Wattle"), 3,
				"3 'Плетень' выгоднее, чем 5 'Верёвка' по энергии." };

			yield return new object[] { GetItem("Stone"), 5, GetItem("Grass"), 3,
				"3 'Трава' выгоднее, чем 5 'Камень' по энергии." };
		}

		[Theory]
		[MemberData(nameof(CompareItemsWithDifferentCount_TestData))]
		public void When_Compare2ItemsWithDifferentCount_Then_ReturnCorrectValue(Item item1, int count1, Item item2, int count2, string expectedMessage)
		{
			var actualMessage = ItemHelper.CompareItems(item1, count1, item2, count2);

			Assert.Equal(expectedMessage, actualMessage);
		}

		public static IEnumerable<object[]> CompareItems_TestData()
		{
			yield return new object[] { GetItem("Lace"), GetItem("Lace"),
				"1 'Шнурок' и 1 'Шнурок' равны по энергии." };

			yield return new object[] { GetItem("Wattle"), GetItem("Rope"),
				"1 'Плетень' выгоднее, чем 1 'Верёвка' по энергии." };
		}

		[Theory]
		[MemberData(nameof(CompareItems_TestData))]
		public void When_Compare2Items_Then_ReturnCorrectValue(Item item1, Item item2, string expectedMessage)
		{
			var actualMessage = ItemHelper.CompareItems(item1, item2);

			Assert.Equal(expectedMessage, actualMessage);
		}

		public static IEnumerable<object[]> GetInfoAboutItem_TestData()
		{
			yield return new object[] { "Lace", 1, false,
				new List<string>
				{
					"Шнурок(6 энергии)"
				}
			};

			yield return new object[] { "Lace", 1, true,
				new List<string>
				{
					"Шнурок(6 энергии)",
					"",
					"Components:", "\tТрава: 3 шт. · 6 энергии"
				}
			};
		}

		[Theory]
		[MemberData(nameof(GetInfoAboutItem_TestData))]
		public void When_GetInfoAboutItem_Then_ReturnCorrectValue(string itemName, int itemCount, bool showListOfComponents, List<string> expectedInfo)
		{
			var actualInfo = itemHelper.GetInfoAboutItem(itemName, itemCount, showListOfComponents);

			Assert.Equal(expectedInfo, actualInfo);
		}

		[Fact]
		public void When_GetInfoAboutItemForNotExistedItem_Then_ThrowsException()
		{
			var exception = Assert.Throws<ArgumentException>(() => itemHelper.GetInfoAboutItem("Cone123", 1, false));

			Assert.Equal("itemName", exception.ParamName);
		}

		[Fact]
		public void When_GetInfoAboutItemWithNullParameter_Then_ThrowsException()
		{
			var exception = Assert.Throws<ArgumentNullException>(() => itemHelper.GetInfoAboutItem(null, 1, false));

			Assert.Equal("itemName", exception.ParamName);
		}

		[Theory]
		[InlineData(true, "item1")]
		[InlineData(false, "item2")]
		public void When_CompareItemsWithNull_Then_ThrowsException(bool firstIsNull, string expectedParamName)
		{
			var rope = GetItem("Rope");
			Item? item1 = firstIsNull ? null : rope;
			Item? item2 = firstIsNull ? rope : null;

			var exception = Assert.Throws<ArgumentNullException>(() => ItemHelper.CompareItems(item1!, item2!));

			Assert.Equal(expectedParamName, exception.ParamName);
		}

		[Theory]
		[InlineData("Loom", "Lace", new[] { "Pictures_v2", "Items", "Loom", "Lace.png" })]
		public void When_GetBuildingImagePathByName_Then_ReturnCorrectValue(string buildingName, string itemName, string[] expectedPath)
		{
			var actualPath = itemHelper.GetItemImagePathByName(buildingName, itemName);

			Assert.Equal(Path.Combine(expectedPath), actualPath);
		}

		[Theory]
		[InlineData(17)]
		public void When_GetResourcesNames_Then_ReturnCorrectValue(int expectedNamesCount)
		{
			var actualNames = itemHelper.GetResourcesNames();

			Assert.Equal(expectedNamesCount, actualNames.Count);
		}

		[Fact]
		public void Given_ItemAndCount_When_GetComponentInfo_Then_ReturnNameCountAndTotalEnergy()
		{
			var item = itemHelper.FindItemByName(itemHelper.GetResourcesNames()[0]);

			var actual = item.GetComponentInfo(3);

			Assert.Equal($"{item.Name}: 3 шт. · {Item.GetEnergyCost(item) * 3} энергии", actual);
		}
	}
}
