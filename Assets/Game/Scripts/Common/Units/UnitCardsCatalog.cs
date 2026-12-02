using System.Collections.Generic;
using UnityEngine;

namespace Game
{
	[CreateAssetMenu(menuName = "Unit Cards Catalog")]
	public sealed class UnitCardsCatalog : ScriptableObject
	{
		[SerializeField] private UnitCardConfig[] _cards = System.Array.Empty<UnitCardConfig>();

		public IReadOnlyCollection<UnitCardConfig> Cards => _cards;
	}
}
