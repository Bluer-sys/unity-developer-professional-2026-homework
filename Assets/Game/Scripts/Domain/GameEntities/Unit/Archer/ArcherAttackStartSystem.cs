using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;

namespace Game
{
	[BurstCompile]
	[UpdateAfter(typeof(UnitMoveSystem))]
	[UpdateAfter(typeof(AmmoRecoverySystem))]
	[UpdateBefore(typeof(AttackWindupSystem))]
	public partial struct ArcherAttackStartSystem : ISystem
	{
		public void OnCreate(ref SystemState state)
		{
			state.RequireForUpdate<GameRunningTag>();
		}

		[BurstCompile]
		public void OnUpdate(ref SystemState state)
		{
			var teams = SystemAPI.GetComponentLookup<Team>(true);
			var healths = SystemAPI.GetComponentLookup<Health>(true);
			var transforms = SystemAPI.GetComponentLookup<LocalTransform>(true);
			double now = SystemAPI.Time.ElapsedTime;

			foreach (var (request, cooldown, health, team, range, transform, ammo, entity) in
					 SystemAPI.Query<RefRO<StartAttackRequest>, RefRW<AttackCooldown>,
						 RefRO<Health>, RefRO<Team>, RefRO<AttackDistance>, RefRW<LocalTransform>, RefRO<Ammo>>()
						 .WithAll<Archer>()
						 .WithDisabled<AttackWindup>()
						 .WithEntityAccess())
			{
				Entity target = request.ValueRO.target;
				SystemAPI.SetComponentEnabled<StartAttackRequest>(entity, false);

				if (ammo.ValueRO.value <= 0 || !AttackUseCase.CanStartAttack(health.ValueRO, cooldown.ValueRO))
					continue;

				if (!AttackUseCase.TryAimAtTarget(entity, target, team.ValueRO, range.ValueRO, ref transform.ValueRW,
						teams, healths, transforms))
					continue;

				ref AttackWindup windup = ref SystemAPI.GetComponentRW<AttackWindup>(entity).ValueRW;
				AttackUseCase.StartWindup(target, now, ref windup, ref cooldown.ValueRW);
				SystemAPI.SetComponentEnabled<AttackWindup>(entity, true);
				SystemAPI.SetComponentEnabled<AttackStartedEvent>(entity, true);
			}
		}
	}
}
