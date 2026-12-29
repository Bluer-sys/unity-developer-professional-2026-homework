using System;
using Unity.Entities;

namespace Game
{
	[Serializable]
	public struct UnitOwner : IComponentData
	{
		public Entity value;
	}
}
