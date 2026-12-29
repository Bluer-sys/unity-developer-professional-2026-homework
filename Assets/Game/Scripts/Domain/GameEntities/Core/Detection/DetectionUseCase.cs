using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Game
{
	public static class DetectionUseCase
	{
		public static bool CanKeepTarget(Entity target, Entity enemyBase, float3 position, in DetectionRadius radius,
			in IsEnemyPredicate isEnemy, in ComponentLookup<LocalTransform> transforms, in ComponentLookup<Base> bases)
		{
			if (!isEnemy.Invoke(target) || !transforms.TryGetComponent(target, out LocalTransform transform))
				return false;

			if (target == enemyBase)
				return true;

			return math.distancesq(position, transform.Position) <= radius.value * radius.value &&
				!bases.HasComponent(target);
		}

		public static Entity GetEnemyBase(Entity enemyBase, in IsEnemyPredicate isEnemy,
			in ComponentLookup<LocalTransform> transforms)
		{
			return isEnemy.Invoke(enemyBase) && transforms.HasComponent(enemyBase) ? enemyBase : Entity.Null;
		}
	}
}
