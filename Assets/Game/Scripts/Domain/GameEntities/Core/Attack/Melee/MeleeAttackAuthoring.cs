using Unity.Entities;
using UnityEngine;

namespace Game
{
	public sealed class MeleeAttackAuthoring : AttackAuthoring
	{
		[SerializeField] private float _meleeHitDelay = 0.4f;

		private sealed class Baker : Baker<MeleeAttackAuthoring>
		{
			public override void Bake(MeleeAttackAuthoring authoring)
			{
				Entity entity = GetEntity(TransformUsageFlags.Dynamic);
				AddComponent<MeleeAttack>(entity);
				AddComponent(entity, new AttackWindup { delay = authoring._meleeHitDelay });
				SetComponentEnabled<AttackWindup>(entity, false);
			}
		}
	}
}
