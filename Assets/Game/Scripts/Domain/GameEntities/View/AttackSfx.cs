using System;
using Modules.AudioEvents;
using Unity.Entities;

namespace Game
{
	[Serializable]
	public struct AttackSfx : IComponentData
	{
		public AudioEventKey value;
	}
}
