using Unity.Entities;
using UnityEngine;

namespace Game
{
	public sealed class AttackExecutedEventAuthoring : MonoBehaviour
	{
		private sealed class Baker : Baker<AttackExecutedEventAuthoring>
		{
			public override void Bake(AttackExecutedEventAuthoring authoring)
			{
				Entity entity = GetEntity(TransformUsageFlags.None);
				AddComponent<AttackExecutedEvent>(entity);
				SetComponentEnabled<AttackExecutedEvent>(entity, false);
			}
		}
	}
}
