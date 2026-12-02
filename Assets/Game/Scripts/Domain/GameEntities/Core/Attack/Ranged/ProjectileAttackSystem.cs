using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Game
{
	[BurstCompile, UpdateAfter(typeof(AttackWindupSystem)), UpdateBefore(typeof(TakeDamageSystem))]
	public partial struct ProjectileAttackSystem : ISystem
	{
		private ComponentLookup<LocalTransform> _transformLookup;

		public void OnCreate(ref SystemState state)
		{
			state.RequireForUpdate<GameState>();
			state.RequireForUpdate<EndSimulationEntityCommandBufferSystem.Singleton>();
			_transformLookup = SystemAPI.GetComponentLookup<LocalTransform>(true);
		}

		[BurstCompile]
		public void OnUpdate(ref SystemState state)
		{
			if (!SystemAPI.GetSingleton<GameState>().IsRunning)
				return;

			_transformLookup.Update(ref state);
			EntityCommandBuffer ecb = SystemAPI.GetSingleton<EndSimulationEntityCommandBufferSystem.Singleton>()
				.CreateCommandBuffer(state.WorldUnmanaged);

			foreach (var (request, ammo, team, transform, offset, prefab, damage, entity) in
					 SystemAPI.Query<RefRO<AttackReadyRequest>, RefRW<Ammo>, RefRO<Team>,
						 RefRO<LocalTransform>, RefRO<AttackOffset>, RefRO<ProjectilePrefab>, RefRO<Damage>>()
						 .WithAll<ProjectileAttack>()
						 .WithEntityAccess())
			{
				Entity target = request.ValueRO.target;
				SystemAPI.SetComponentEnabled<AttackReadyRequest>(entity, false);

				if (ammo.ValueRO.value <= 0 || !_transformLookup.TryGetComponent(target, out LocalTransform targetTransform))
					continue;

				float3 attackPoint = AttackUseCase.GetAttackPoint(transform.ValueRO, offset.ValueRO);
				TargetOffset aim = SystemAPI.GetComponent<TargetOffset>(prefab.ValueRO.value);
				float3 direction = math.normalizesafe(targetTransform.TransformPoint(aim.value) - attackPoint, transform.ValueRO.Forward());
				LocalTransform projectileTransform = _transformLookup[prefab.ValueRO.value];

				projectileTransform.Position = attackPoint;
				projectileTransform.Rotation = ProjectileUseCase.GetRotation(direction);

				Entity projectile = ecb.Instantiate(prefab.ValueRO.value);
				ecb.SetComponent(projectile, projectileTransform);
				ecb.SetComponent(projectile, team.ValueRO);
				ecb.SetComponent(projectile, damage.ValueRO);
				ecb.SetComponent(projectile, new TargetEntity { value = target });
				ecb.SetComponent(projectile, new Instigator { value = entity });
				ammo.ValueRW.value--;
				SystemAPI.SetComponentEnabled<AttackExecutedEvent>(entity, true);
			}
		}
	}
}
