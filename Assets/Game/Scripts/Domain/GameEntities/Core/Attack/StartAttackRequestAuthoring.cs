using Unity.Entities;
using UnityEngine;

namespace Game
{
	public sealed class StartAttackRequestAuthoring : MonoBehaviour
	{
		private sealed class Baker : Baker<StartAttackRequestAuthoring>
		{
			public override void Bake(StartAttackRequestAuthoring authoring)
			{
				Entity entity = GetEntity(TransformUsageFlags.None);
				AddComponent<StartAttackRequest>(entity);
				SetComponentEnabled<StartAttackRequest>(entity, false);
			}
		}
	}
}
