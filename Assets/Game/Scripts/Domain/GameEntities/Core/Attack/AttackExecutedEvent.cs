using System;
using Unity.Entities;

namespace Game
{
	[Serializable]
	public struct AttackExecutedEvent : IComponentData, IEnableableComponent {}
}
