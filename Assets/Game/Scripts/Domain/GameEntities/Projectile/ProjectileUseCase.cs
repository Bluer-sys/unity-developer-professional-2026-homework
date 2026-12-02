using Unity.Mathematics;
using Unity.Transforms;

namespace Game
{
	public static class ProjectileUseCase
	{
		public static quaternion GetRotation(float3 direction)
		{
			float3 up = math.abs(direction.y) < 0.999f ? math.up() : math.forward();
			return quaternion.LookRotationSafe(direction, up);
		}

		public static bool AdvanceToTarget(ref LocalTransform transform, in MoveSpeed speed,
			float3 targetPosition, float stoppingDistance, float deltaTime)
		{
			float3 delta = targetPosition - transform.Position;
			float distanceSq = math.lengthsq(delta);
			if (distanceSq <= stoppingDistance * stoppingDistance)
				return true;

			float distance = math.sqrt(distanceSq);
			float3 direction = delta / distance;
			float remaining = distance - stoppingDistance;
			transform.Rotation = GetRotation(direction);
			return MoveUseCase.MoveStep(ref transform, direction, speed, deltaTime, remaining) >= remaining;
		}
	}
}
