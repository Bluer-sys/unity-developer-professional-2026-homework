using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Game
{
	[BurstCompile, UpdateAfter(typeof(DetectTargetSystem))]
	public partial struct AttackTargetSystem : ISystem
	{
		private ComponentLookup<LocalTransform> _transformLookup;
		private ComponentLookup<Health> _healthLookup;

		public void OnCreate(ref SystemState state)
		{
			state.RequireForUpdate<GameState>();

			_transformLookup = SystemAPI.GetComponentLookup<LocalTransform>(true);
			_healthLookup = SystemAPI.GetComponentLookup<Health>(true);
		}

		[BurstCompile]
		public void OnUpdate(ref SystemState state)
		{
			if (!SystemAPI.GetSingleton<GameState>().IsRunning)
				return;

			_transformLookup.Update(ref state);
			_healthLookup.Update(ref state);

			foreach ((
						 RefRO<TargetEntity> targetRef,
						 RefRO<AttackDistance> attackDistance,
						 RefRW<MoveRequest> moveRequestValue,
						 RefRW<StartAttackRequest> startAttackRequestValue,
						 EnabledRefRW<MoveRequest> moveRequestEnabled,
						 EnabledRefRW<StartAttackRequest> startAttackRequestEnabled,
						 Entity entity
					 )
					 in SystemAPI.Query<
							 RefRO<TargetEntity>,
							 RefRO<AttackDistance>,
							 RefRW<MoveRequest>,
							 RefRW<StartAttackRequest>,
							 EnabledRefRW<MoveRequest>,
							 EnabledRefRW<StartAttackRequest>>()
						 .WithPresent<MoveRequest>()
						 .WithPresent<StartAttackRequest>()
						 .WithPresent<Unit>()
						 .WithEntityAccess())
			{
				moveRequestEnabled.ValueRW = false;
				startAttackRequestEnabled.ValueRW = false;

				Entity target = targetRef.ValueRO.value;

				if (target == Entity.Null || !_transformLookup.TryGetComponent(target, out LocalTransform targetTransform) || !_healthLookup.TryGetComponent(target, out Health targetHealth) || !targetHealth.IsAlive())
					continue;

				float3 currentPosition = _transformLookup.GetRefRO(entity).ValueRO.Position;
				float3 delta = targetTransform.Position - currentPosition;

				float attackRange = attackDistance.ValueRO.value;
				float distanceSq = math.lengthsq(delta);

				if (!AttackUseCase.IsInRange(distanceSq, attackRange))
				{
					float distance = math.sqrt(distanceSq);
					moveRequestValue.ValueRW.direction = delta / distance;
					moveRequestValue.ValueRW.maxDistance = distance - attackRange;
					moveRequestEnabled.ValueRW = true;
				}
				else
				{
					startAttackRequestValue.ValueRW.target = target;
					startAttackRequestEnabled.ValueRW = true;
				}
			}
		}
	}
}
