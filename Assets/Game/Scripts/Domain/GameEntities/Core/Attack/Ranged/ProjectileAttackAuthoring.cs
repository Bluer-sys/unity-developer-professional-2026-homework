using Unity.Entities;
using UnityEngine;

namespace Game
{
	[RequireComponent(typeof(AmmoAuthoring))]
	public sealed class ProjectileAttackAuthoring : AttackAuthoring
	{
		[SerializeField] private float _projectileReleaseDelay = 0.65f;
		[SerializeField] private GameObject _projectilePrefab;
		[SerializeField] private Vector3 _attackOffset = new(0f, 1f, 0.5f);

		private sealed class Baker : Baker<ProjectileAttackAuthoring>
		{
			public override void Bake(ProjectileAttackAuthoring authoring)
			{
				Entity entity = GetEntity(TransformUsageFlags.Dynamic);
				AddComponent<ProjectileAttack>(entity);
				AddComponent(entity, new AttackWindup { delay = authoring._projectileReleaseDelay });
				SetComponentEnabled<AttackWindup>(entity, false);
				AddComponent(entity, new AttackOffset { value = authoring._attackOffset });
				AddComponent(entity, new ProjectilePrefab
				{
					value = GetEntity(authoring._projectilePrefab, TransformUsageFlags.Dynamic)
				});
			}
		}
	}
}
