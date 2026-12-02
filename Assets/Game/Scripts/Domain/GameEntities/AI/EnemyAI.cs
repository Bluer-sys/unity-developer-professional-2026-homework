using System;
using Unity.Entities;

namespace Game
{
	[Serializable]
	public struct EnemyAI : IComponentData
	{
		public UnitType selectedUnit;
		public bool isWaitingForPurchase;
	}
}
