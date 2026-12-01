using Unity.Entities;
using UnityEngine;

namespace Game
{
	public sealed class AttackCooldownAuthoring : MonoBehaviour
	{
		[SerializeField]
		private AttackCooldown _cooldown;

		private sealed class Baker : Baker<AttackCooldownAuthoring>
		{
			public override void Bake(AttackCooldownAuthoring authoring)
			{
				Entity entity = GetEntity(TransformUsageFlags.None);
				AddComponent(entity, authoring._cooldown);
			}
		}
	}
}
