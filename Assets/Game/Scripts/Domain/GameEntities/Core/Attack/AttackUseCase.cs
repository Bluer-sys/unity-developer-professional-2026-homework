using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Game
{
	public static class AttackUseCase
	{
		private const float AttackRangeTolerance = 0.0001f;

		public static bool IsInRange(float distanceSq, float attackRange)
		{
			float rangeWithTolerance = attackRange + AttackRangeTolerance;
			return distanceSq <= rangeWithTolerance * rangeWithTolerance;
		}

		public static bool IsExpired(in this AttackCooldown cooldown)
		{
			return cooldown.time <= 0;
		}

		public static bool IsPlaying(in this AttackCooldown cooldown)
		{
			return cooldown.time > 0;
		}

		public static void ResetTime(ref this AttackCooldown cooldown)
		{
			cooldown.time = cooldown.duration;
		}

		public static bool CanStartAttack(in Health health, in AttackCooldown cooldown)
		{
			return health.IsAlive() && cooldown.IsExpired();
		}

		public static void StartWindup(Entity target, double now, ref AttackWindup windup, ref AttackCooldown cooldown)
		{
			windup.target = target;
			windup.readyTime = now + windup.delay;
			cooldown.ResetTime();
		}

		public static float3 GetAttackPoint(in LocalTransform transform, in AttackOffset attackOffset)
		{
			return transform.TransformPoint(attackOffset.value);
		}

		public static bool TryAimAtTarget(
				Entity attacker,
				Entity target,
				in Team team,
				in AttackDistance range,
				ref LocalTransform transform,
				in ComponentLookup<Team> teams,
				in ComponentLookup<Health> healths,
				in ComponentLookup<LocalTransform> transforms
			)
		{
			var isEnemy = new IsEnemyPredicate(attacker, team.value, teams, healths);
			if (!isEnemy.Invoke(target) || !transforms.TryGetComponent(target, out LocalTransform targetTransform))
				return false;

			float3 delta = targetTransform.Position - transform.Position;
			if (!IsInRange(math.lengthsq(delta), range.value))
				return false;

			delta.y = 0f;

			if (math.lengthsq(delta) > 0f)
				transform.Rotation = quaternion.LookRotationSafe(math.normalize(delta), math.up());

			return true;
		}
	}
}
