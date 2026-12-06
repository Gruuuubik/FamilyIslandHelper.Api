using FamilyIslandHelper.Api.Helpers;
using FamilyIslandHelper.Api.Models.Abstract;
using Xunit;

namespace FamilyIslandHelper.Api.UnitTests
{
	public class ProducibleItemTests
	{
		private static readonly ItemHelper ItemHelper = new ItemHelper(ApiVersion.v2);

		private static ProducibleItem GetItem(string itemName) => ItemHelper.CreateProducibleItem(itemName);

		public static IEnumerable<object[]> ComponentsInfo_TestData()
		{
			yield return new object[] { GetItem("Rope"), 1, new List<string>
			{
				"\tТрава: 14 шт. · 28 энергии",
				"\tКамень: 8 шт. · 80 энергии"
			} };
			yield return new object[] { GetItem("Rope"), 3, new List<string>
			{
				"\tТрава: 42 шт. · 84 энергии",
				"\tКамень: 24 шт. · 240 энергии"
			} };
			yield return new object[] { GetItem("BuildingTimber"), 1, new List<string>
			{
				"\tДерево: 15 шт. · 60 энергии",
				"\tПалка: 15 шт. · 165 энергии",
				"\tНож: 4 шт. · 416 энергии",
				"\t\tЖелезо: 8 шт. · 192 энергии",
				"\t\tТрава: 24 шт. · 48 энергии",
				"\t\tПалка: 16 шт. · 176 энергии"
			} };
			yield return new object[] { GetItem("BuildingTimber"), 2, new List<string>
			{
				"\tДерево: 30 шт. · 120 энергии",
				"\tПалка: 30 шт. · 330 энергии",
				"\tНож: 8 шт. · 832 энергии",
				"\t\tЖелезо: 16 шт. · 384 энергии",
				"\t\tТрава: 48 шт. · 96 энергии",
				"\t\tПалка: 32 шт. · 352 энергии"
			} };
		}

		[Theory]
		[MemberData(nameof(ComponentsInfo_TestData))]
		public void Given_ProducibleItem_When_GetComponentsInfo_Then_ReturnCorrectValue(ProducibleItem producibleItem, int itemsCount, List<string> expectedComponentsInfo)
		{
			var actualTotalProduceTime = producibleItem.ComponentsInfo(0, itemsCount);

			Assert.Equal(expectedComponentsInfo, actualTotalProduceTime);
		}

		public static IEnumerable<object[]> ToString_TestData()
		{
			yield return new object[] { GetItem("Rope"), 1, "Верёвка(108 энергии)" };
			yield return new object[] { GetItem("Rope"), 3, "Верёвка(324 энергии)" };
		}

		[Theory]
		[MemberData(nameof(ToString_TestData))]
		public void Given_ProducibleItem_When_ToString_Then_ReturnCorrectValue(ProducibleItem producibleItem, int itemsCount, string expectedStringResult)
		{
			var actualStringResult = producibleItem.ToString(itemsCount);

			Assert.Equal(expectedStringResult, actualStringResult);
		}

		public static IEnumerable<object[]> GetProperties_TestData()
		{
			foreach (var buildingName in new BuildingHelper(ApiVersion.v2).GetBuildingsNames())
			{
				yield return new object[] { buildingName };
			}
		}

		[Theory]
		[MemberData(nameof(GetProperties_TestData))]
		public void Given_ProducibleItem_When_GetProperties_Then_ReturnNotNullValues(string buildingName)
		{
			var producibleItems = new BuildingHelper(ApiVersion.v2).CreateBuilding(buildingName).Items;

			Assert.NotEmpty(producibleItems);
			Assert.All(producibleItems, (item) => Assert.NotNull(item.Name));
			Assert.All(producibleItems, (item) => Assert.NotEmpty(item.Components));
			Assert.All(producibleItems, (item) => Assert.Equal(buildingName, item.BuildingToCreate.Id));
		}

		[Fact]
		public void Given_ProducibleItem_When_ChangeReturnedComponents_Then_ItemIsNotChanged()
		{
			var item = GetItem("Rope");
			var expectedCount = item.Components.Count;

			item.Components.Clear();

			Assert.Equal(expectedCount, item.Components.Count);
		}
	}
}
