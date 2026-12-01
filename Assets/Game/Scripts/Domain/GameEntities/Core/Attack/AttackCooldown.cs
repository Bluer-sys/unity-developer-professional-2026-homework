using System;
using Unity.Entities;

namespace Game
{
	[Serializable]
	public struct AttackCooldown : IComponentData
	{
		public float time;
		public float duration;
	}
}
