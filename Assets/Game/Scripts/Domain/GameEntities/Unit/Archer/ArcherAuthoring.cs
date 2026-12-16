using Unity.Entities;
using UnityEngine;

namespace Game
{
	[RequireComponent(typeof(AmmoAuthoring))]
	public sealed class ArcherAuthoring : AttackAuthoring
	{
		[SerializeField] private float _projectileReleaseDelay = 0.65f;
		[SerializeField] private GameObject _projectilePrefab;
		[SerializeField] private Vector3 _attackOffset = new(0f, 1f, 0.5f);

		private sealed class Baker : Baker<ArcherAuthoring>
		{
			public override void Bake(ArcherAuthoring authoring)
			{
				Entity entity = GetEntity(TransformUsageFlags.Dynamic);
				AddComponent<Archer>(entity);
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
