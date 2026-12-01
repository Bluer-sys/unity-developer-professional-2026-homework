using System;
using Unity.Entities;
using Unity.Mathematics;

namespace Game
{
	[Serializable]
	public struct AttackOffset : IComponentData
	{
		public float3 value;
	}
}
