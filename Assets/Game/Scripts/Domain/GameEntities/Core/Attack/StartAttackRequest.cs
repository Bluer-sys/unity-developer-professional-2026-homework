using System;
using Unity.Entities;

namespace Game
{
	[Serializable]
	public struct StartAttackRequest : IComponentData, IEnableableComponent
	{
		public Entity target;
	}
}
