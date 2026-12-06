namespace FamilyIslandHelper.Api.Models.Abstract
{
	/// <summary>
	/// Base class of everything that can be a component of a recipe: resources and items produced in buildings.
	/// </summary>
	public abstract class Item
	{
		/// <summary>
		/// Gets the identifier of the item. It is used to find the item (see <c>ItemHelper.FindItemByName</c>)
		/// and it is a part of the name of the picture of the item.
		/// </summary>
		public abstract string Id { get; }

		/// <summary>
		/// Gets the display name of the item (in Russian).
		/// </summary>
		public abstract string Name { get; }

		/// <summary>
		/// Gets the text description of one item.
		/// </summary>
		/// <returns>The name of the item and, when the item has an energy cost, the cost.</returns>
		public abstract override string ToString();

		/// <summary>
		/// Gets the text description of several items.
		/// </summary>
		/// <param name="itemCount">The number of items.</param>
		/// <returns>The name of the item and, when the item has an energy cost, the total cost of <paramref name="itemCount"/> items.</returns>
		public abstract string ToString(int itemCount);

		/// <summary>
		/// Gets the energy cost of one unit of the item: the cost of a resource or the total cost of the components
		/// of an item produced in a building.
		/// </summary>
		/// <param name="item">The item.</param>
		/// <returns>The energy cost of one unit of the item.</returns>
		internal static int GetEnergyCost(Item item)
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
