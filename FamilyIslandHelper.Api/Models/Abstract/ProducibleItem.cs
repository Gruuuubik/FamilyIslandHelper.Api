using System.Collections.Generic;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("FamilyIslandHelper.Api.UnitTests")]

namespace FamilyIslandHelper.Api.Models.Abstract
{
	/// <summary>
	/// An item that is produced in a building from components (resources and other produced items).
	/// </summary>
	public abstract class ProducibleItem : Item
	{
		/// <summary>
		/// Gets the recipe: the components and how many of each one are needed to produce one item.
		/// </summary>
		public abstract List<(Item item, int count)> Components { get; }

		/// <summary>
		/// Gets the building that produces the item.
		/// </summary>
		public abstract Building BuildingToCreate { get; }

		/// <summary>
		/// Gets the total energy cost of one item: the sum of the energy costs of all components,
		/// including the components of the components.
		/// </summary>
		public int ProduceEnergyCost
		{
			get
			{
				var totalEnergyCost = 0;

				foreach (var (item, count) in Components)
				{
					totalEnergyCost += GetEnergyCost(item) * count;
				}

				return totalEnergyCost;
			}
		}

		/// <summary>
		/// Gets the text tree of components needed to produce several items.
		/// </summary>
		/// <param name="tabsCount">The nesting level of the first lines. Every line is indented by <c>tabsCount + 1</c> tab characters.</param>
		/// <param name="itemCount">The number of items to produce.</param>
		/// <returns>
		/// The lines of the tree: a line for every component followed by the lines of its own components.
		/// A line is <c>name: total number of pieces · total energy</c>, for example <c>Нож: 4 шт. · 416 энергии</c>.
		/// </returns>
		public List<string> ComponentsInfo(int tabsCount, int itemCount)
		{
			var componentsInfo = new List<string>();
			var tabs = new string('\t', tabsCount + 1);

			foreach (var (item, count) in Components)
			{
				var totalCount = count * itemCount;

				componentsInfo.Add($"{tabs}{item.Name}: {totalCount} шт. · {GetEnergyCost(item) * totalCount} энергии");

				if (item is ProducibleItem producibleItem)
				{
					componentsInfo.AddRange(producibleItem.ComponentsInfo(tabsCount + 1, totalCount));
				}
			}

			return componentsInfo;
		}

		/// <inheritdoc />
		public override string ToString(int itemCount)
		{
			return $"{Name}({ProduceEnergyCost * itemCount} энергии)";
		}

		/// <inheritdoc />
		public override string ToString()
		{
			return $"{Name}({ProduceEnergyCost} энергии)";
		}

		private static int GetEnergyCost(Item item)
		{
			switch (item)
			{
				case ProducibleItem producibleItem:
					return producibleItem.ProduceEnergyCost;
				case ResourceItem resourceItem:
					return resourceItem.EnergyCost;
				default:
					return 0;
			}
		}
	}
}
